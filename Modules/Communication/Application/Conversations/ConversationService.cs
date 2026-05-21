using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Communication.Application.Conversations;

internal sealed class ConversationService(AppDbContext db) : IConversationService
{
    public async Task<IReadOnlyList<ConversationDto>> GetAllAsync(CommunicationUserContext user)
    {
        var query = ScopedConversations(user);
        var rows = await query.OrderByDescending(x => x.CreatedAtUtc).ToListAsync();
        return rows.Select(ToDto).ToList();
    }

    public async Task<CommunicationResult<ConversationDto>> GetAsync(Guid id, CommunicationUserContext user)
    {
        var conversation = await BaseConversations().FirstOrDefaultAsync(x => x.Id == id);
        if (conversation is null) return CommunicationResult<ConversationDto>.NotFound();
        if (!CanRead(conversation, user)) return CommunicationResult<ConversationDto>.Forbidden();
        return CommunicationResult<ConversationDto>.Success(ToDto(conversation));
    }

    public async Task<CommunicationResult<ConversationDto>> CreateAsync(ConversationCreateDto dto, CommunicationUserContext user)
    {
        if (!CanCreateOrUpdate(dto.StudentId, dto.CoachId, user)) return CommunicationResult<ConversationDto>.Forbidden();
        if (!await db.AppUsers.AnyAsync(x => x.Id == dto.StudentId && x.Role == AppRoles.Student) ||
            !await db.AppUsers.AnyAsync(x => x.Id == dto.CoachId && x.Role == AppRoles.Coach))
        {
            return CommunicationResult<ConversationDto>.NotFound("Student or coach not found.");
        }
        if (await db.Conversations.AnyAsync(x => x.StudentId == dto.StudentId && x.CoachId == dto.CoachId))
        {
            return CommunicationResult<ConversationDto>.Conflict("Conversation already exists.");
        }

        var conversation = new Conversation { StudentId = dto.StudentId, CoachId = dto.CoachId };
        db.Conversations.Add(conversation);
        await db.SaveChangesAsync();

        var created = await BaseConversations().FirstAsync(x => x.Id == conversation.Id);
        return CommunicationResult<ConversationDto>.Success(ToDto(created));
    }

    public async Task<CommunicationResult<ConversationDto>> UpdateAsync(Guid id, ConversationUpdateDto dto, CommunicationUserContext user)
    {
        var conversation = await db.Conversations.FirstOrDefaultAsync(x => x.Id == id);
        if (conversation is null) return CommunicationResult<ConversationDto>.NotFound();
        if (!CanCreateOrUpdate(dto.StudentId, dto.CoachId, user)) return CommunicationResult<ConversationDto>.Forbidden();

        conversation.StudentId = dto.StudentId;
        conversation.CoachId = dto.CoachId;
        conversation.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        var updated = await BaseConversations().FirstAsync(x => x.Id == id);
        return CommunicationResult<ConversationDto>.Success(ToDto(updated));
    }

    public async Task<CommunicationResult<Unit>> DeleteAsync(Guid id, CommunicationUserContext user)
    {
        var conversation = await db.Conversations.Include(x => x.Messages).FirstOrDefaultAsync(x => x.Id == id);
        if (conversation is null) return CommunicationResult<Unit>.NotFound();
        if (!user.IsAdmin) return CommunicationResult<Unit>.Forbidden();

        db.Messages.RemoveRange(conversation.Messages);
        db.Conversations.Remove(conversation);
        await db.SaveChangesAsync();
        return CommunicationResult<Unit>.Success(Unit.Value);
    }

    public async Task<CommunicationResult<IReadOnlyList<MessageDto>>> GetMessagesAsync(Guid conversationId, CommunicationUserContext user)
    {
        var conversation = await BaseConversations().FirstOrDefaultAsync(x => x.Id == conversationId);
        if (conversation is null) return CommunicationResult<IReadOnlyList<MessageDto>>.NotFound();
        if (!CanRead(conversation, user)) return CommunicationResult<IReadOnlyList<MessageDto>>.Forbidden();

        var messages = await db.Messages
            .Include(x => x.Sender)
            .Where(x => x.ConversationId == conversationId)
            .OrderBy(x => x.CreatedAtUtc)
            .ToListAsync();
        return CommunicationResult<IReadOnlyList<MessageDto>>.Success(messages.Select(ToDto).ToList());
    }

    public async Task<CommunicationResult<MessageDto>> SendMessageAsync(Guid conversationId, MessageCreateDto dto, CommunicationUserContext user)
    {
        var conversation = await BaseConversations().FirstOrDefaultAsync(x => x.Id == conversationId);
        if (conversation is null) return CommunicationResult<MessageDto>.NotFound();
        if (!CanRead(conversation, user)) return CommunicationResult<MessageDto>.Forbidden();

        var message = new Message
        {
            ConversationId = conversationId,
            SenderId = user.UserId,
            Body = dto.Body
        };
        db.Messages.Add(message);
        await db.SaveChangesAsync();

        var created = await db.Messages.Include(x => x.Sender).FirstAsync(x => x.Id == message.Id);
        return CommunicationResult<MessageDto>.Success(ToDto(created));
    }

    public async Task<CommunicationResult<MessageDto>> UpdateMessageAsync(Guid messageId, MessageUpdateDto dto, CommunicationUserContext user)
    {
        var message = await db.Messages
            .Include(x => x.Sender)
            .Include(x => x.Conversation)
            .FirstOrDefaultAsync(x => x.Id == messageId);
        if (message is null) return CommunicationResult<MessageDto>.NotFound();
        if (!user.IsAdmin && message.SenderId != user.UserId) return CommunicationResult<MessageDto>.Forbidden();

        message.Body = dto.Body;
        message.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return CommunicationResult<MessageDto>.Success(ToDto(message));
    }

    public async Task<CommunicationResult<Unit>> DeleteMessageAsync(Guid messageId, CommunicationUserContext user)
    {
        var message = await db.Messages.FirstOrDefaultAsync(x => x.Id == messageId);
        if (message is null) return CommunicationResult<Unit>.NotFound();
        if (!user.IsAdmin && message.SenderId != user.UserId) return CommunicationResult<Unit>.Forbidden();

        db.Messages.Remove(message);
        await db.SaveChangesAsync();
        return CommunicationResult<Unit>.Success(Unit.Value);
    }

    private IQueryable<Conversation> ScopedConversations(CommunicationUserContext user)
    {
        var query = BaseConversations();
        if (user.IsCoach)
        {
            query = query.Where(x => x.CoachId == user.UserId);
        }
        else if (!user.IsAdmin)
        {
            query = query.Where(x => x.StudentId == user.UserId);
        }

        return query;
    }

    private IQueryable<Conversation> BaseConversations() => db.Conversations
        .Include(x => x.Student)
        .Include(x => x.Coach)
        .Include(x => x.Messages);

    private static bool CanRead(Conversation conversation, CommunicationUserContext user) =>
        user.IsAdmin || conversation.StudentId == user.UserId || conversation.CoachId == user.UserId;

    private static bool CanCreateOrUpdate(Guid studentId, Guid coachId, CommunicationUserContext user) =>
        user.IsAdmin ||
        (user.IsCoach && coachId == user.UserId) ||
        (!user.IsCoach && studentId == user.UserId);

    private static ConversationDto ToDto(Conversation conversation) =>
        new(
            conversation.Id,
            conversation.StudentId,
            conversation.CoachId,
            conversation.Student.DisplayName,
            conversation.Coach.DisplayName,
            conversation.CreatedAtUtc,
            conversation.Messages.Count);

    private static MessageDto ToDto(Message message) =>
        new(
            message.Id,
            message.SenderId,
            message.Sender.DisplayName,
            message.Body,
            message.CreatedAtUtc);
}
