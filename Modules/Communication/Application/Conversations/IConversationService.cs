using App.DTO.v1;
using MediatR;

namespace App.Modules.Communication.Application.Conversations;

public interface IConversationService
{
    Task<IReadOnlyList<ConversationDto>> GetAllAsync(CommunicationUserContext user);
    Task<CommunicationResult<ConversationDto>> GetAsync(Guid id, CommunicationUserContext user);
    Task<CommunicationResult<ConversationDto>> CreateAsync(ConversationCreateDto dto, CommunicationUserContext user);
    Task<CommunicationResult<ConversationDto>> UpdateAsync(Guid id, ConversationUpdateDto dto, CommunicationUserContext user);
    Task<CommunicationResult<Unit>> DeleteAsync(Guid id, CommunicationUserContext user);
    Task<CommunicationResult<IReadOnlyList<MessageDto>>> GetMessagesAsync(Guid conversationId, CommunicationUserContext user);
    Task<CommunicationResult<MessageDto>> SendMessageAsync(Guid conversationId, MessageCreateDto dto, CommunicationUserContext user);
    Task<CommunicationResult<MessageDto>> UpdateMessageAsync(Guid messageId, MessageUpdateDto dto, CommunicationUserContext user);
    Task<CommunicationResult<Unit>> DeleteMessageAsync(Guid messageId, CommunicationUserContext user);
}
