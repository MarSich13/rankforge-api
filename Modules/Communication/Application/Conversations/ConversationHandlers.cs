using App.DTO.v1;
using MediatR;

namespace App.Modules.Communication.Application.Conversations;

internal sealed class ListConversationsHandler(IConversationService service)
    : IRequestHandler<ListConversationsQuery, IReadOnlyList<ConversationDto>>
{
    public Task<IReadOnlyList<ConversationDto>> Handle(ListConversationsQuery request, CancellationToken cancellationToken) =>
        service.GetAllAsync(request.User);
}

internal sealed class GetConversationHandler(IConversationService service)
    : IRequestHandler<GetConversationQuery, CommunicationResult<ConversationDto>>
{
    public Task<CommunicationResult<ConversationDto>> Handle(GetConversationQuery request, CancellationToken cancellationToken) =>
        service.GetAsync(request.Id, request.User);
}

internal sealed class CreateConversationHandler(IConversationService service)
    : IRequestHandler<CreateConversationCommand, CommunicationResult<ConversationDto>>
{
    public Task<CommunicationResult<ConversationDto>> Handle(CreateConversationCommand request, CancellationToken cancellationToken) =>
        service.CreateAsync(request.Dto, request.User);
}

internal sealed class UpdateConversationHandler(IConversationService service)
    : IRequestHandler<UpdateConversationCommand, CommunicationResult<ConversationDto>>
{
    public Task<CommunicationResult<ConversationDto>> Handle(UpdateConversationCommand request, CancellationToken cancellationToken) =>
        service.UpdateAsync(request.Id, request.Dto, request.User);
}

internal sealed class DeleteConversationHandler(IConversationService service)
    : IRequestHandler<DeleteConversationCommand, CommunicationResult<Unit>>
{
    public Task<CommunicationResult<Unit>> Handle(DeleteConversationCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, request.User);
}

internal sealed class ListConversationMessagesHandler(IConversationService service)
    : IRequestHandler<ListConversationMessagesQuery, CommunicationResult<IReadOnlyList<MessageDto>>>
{
    public Task<CommunicationResult<IReadOnlyList<MessageDto>>> Handle(ListConversationMessagesQuery request, CancellationToken cancellationToken) =>
        service.GetMessagesAsync(request.ConversationId, request.User);
}

internal sealed class SendConversationMessageHandler(IConversationService service)
    : IRequestHandler<SendConversationMessageCommand, CommunicationResult<MessageDto>>
{
    public Task<CommunicationResult<MessageDto>> Handle(SendConversationMessageCommand request, CancellationToken cancellationToken) =>
        service.SendMessageAsync(request.ConversationId, request.Dto, request.User);
}

internal sealed class UpdateMessageHandler(IConversationService service)
    : IRequestHandler<UpdateMessageCommand, CommunicationResult<MessageDto>>
{
    public Task<CommunicationResult<MessageDto>> Handle(UpdateMessageCommand request, CancellationToken cancellationToken) =>
        service.UpdateMessageAsync(request.MessageId, request.Dto, request.User);
}

internal sealed class DeleteMessageHandler(IConversationService service)
    : IRequestHandler<DeleteMessageCommand, CommunicationResult<Unit>>
{
    public Task<CommunicationResult<Unit>> Handle(DeleteMessageCommand request, CancellationToken cancellationToken) =>
        service.DeleteMessageAsync(request.MessageId, request.User);
}
