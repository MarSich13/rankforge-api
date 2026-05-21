using App.DTO.v1;
using MediatR;

namespace App.Modules.Communication.Application.Conversations;

public record ListConversationsQuery(CommunicationUserContext User) : IRequest<IReadOnlyList<ConversationDto>>;
public record GetConversationQuery(Guid Id, CommunicationUserContext User) : IRequest<CommunicationResult<ConversationDto>>;
public record CreateConversationCommand(ConversationCreateDto Dto, CommunicationUserContext User) : IRequest<CommunicationResult<ConversationDto>>;
public record UpdateConversationCommand(Guid Id, ConversationUpdateDto Dto, CommunicationUserContext User) : IRequest<CommunicationResult<ConversationDto>>;
public record DeleteConversationCommand(Guid Id, CommunicationUserContext User) : IRequest<CommunicationResult<Unit>>;
public record ListConversationMessagesQuery(Guid ConversationId, CommunicationUserContext User) : IRequest<CommunicationResult<IReadOnlyList<MessageDto>>>;
public record SendConversationMessageCommand(Guid ConversationId, MessageCreateDto Dto, CommunicationUserContext User) : IRequest<CommunicationResult<MessageDto>>;
public record UpdateMessageCommand(Guid MessageId, MessageUpdateDto Dto, CommunicationUserContext User) : IRequest<CommunicationResult<MessageDto>>;
public record DeleteMessageCommand(Guid MessageId, CommunicationUserContext User) : IRequest<CommunicationResult<Unit>>;
