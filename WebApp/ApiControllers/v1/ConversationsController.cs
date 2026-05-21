using Asp.Versioning;
using App.Domain;
using App.DTO.v1;
using App.Modules.Communication.Application;
using App.Modules.Communication.Application.Conversations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Extensions;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class ConversationsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConversationDto>>> GetAll() =>
        Ok(await mediator.Send(new ListConversationsQuery(CurrentUser())));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ConversationDto>> Get(Guid id) =>
        ToActionResult(await mediator.Send(new GetConversationQuery(id, CurrentUser())));

    [HttpPost]
    public async Task<ActionResult<ConversationDto>> Create(ConversationCreateDto dto)
    {
        var result = await mediator.Send(new CreateConversationCommand(dto, CurrentUser()));
        return ToActionResult(result, value => CreatedAtAction(nameof(Get), new { id = value.Id }, value));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ConversationDto>> Update(Guid id, ConversationUpdateDto dto) =>
        ToActionResult(await mediator.Send(new UpdateConversationCommand(id, dto, CurrentUser())), value => Ok(value));

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id) =>
        ToIActionResult(await mediator.Send(new DeleteConversationCommand(id, CurrentUser())), _ => NoContent());

    [HttpGet("{id:guid}/messages")]
    public async Task<ActionResult<IReadOnlyList<MessageDto>>> GetMessages(Guid id) =>
        ToActionResult(await mediator.Send(new ListConversationMessagesQuery(id, CurrentUser())));

    [HttpPost("{id:guid}/messages")]
    public async Task<ActionResult<MessageDto>> SendMessage(Guid id, MessageCreateDto dto) =>
        ToActionResult(await mediator.Send(new SendConversationMessageCommand(id, dto, CurrentUser())),
            value => CreatedAtAction(nameof(GetMessages), new { id }, value));

    [HttpPut("messages/{messageId:guid}")]
    public async Task<ActionResult<MessageDto>> UpdateMessage(Guid messageId, MessageUpdateDto dto) =>
        ToActionResult(await mediator.Send(new UpdateMessageCommand(messageId, dto, CurrentUser())), value => Ok(value));

    [HttpDelete("messages/{messageId:guid}")]
    public async Task<IActionResult> DeleteMessage(Guid messageId) =>
        ToIActionResult(await mediator.Send(new DeleteMessageCommand(messageId, CurrentUser())), _ => NoContent());

    private CommunicationUserContext CurrentUser() =>
        new(User.UserId(), User.IsInRole(AppRoles.Admin), User.IsInRole(AppRoles.Coach));

    private ActionResult<T> ToActionResult<T>(CommunicationResult<T> result) =>
        result.Status switch
        {
            CommunicationResultStatus.Success => result.Value!,
            CommunicationResultStatus.NotFound => NotFound(result.Message),
            CommunicationResultStatus.Forbidden => Forbid(),
            CommunicationResultStatus.Conflict => Conflict(result.Message),
            _ => Problem()
        };

    private ActionResult<T> ToActionResult<T>(CommunicationResult<T> result, Func<T, ActionResult> onSuccess) =>
        result.Status switch
        {
            CommunicationResultStatus.Success => onSuccess(result.Value!),
            CommunicationResultStatus.NotFound => NotFound(result.Message),
            CommunicationResultStatus.Forbidden => Forbid(),
            CommunicationResultStatus.Conflict => Conflict(result.Message),
            _ => Problem()
        };

    private IActionResult ToIActionResult<T>(CommunicationResult<T> result, Func<T, IActionResult> onSuccess) =>
        result.Status switch
        {
            CommunicationResultStatus.Success => onSuccess(result.Value!),
            CommunicationResultStatus.NotFound => NotFound(result.Message),
            CommunicationResultStatus.Forbidden => Forbid(),
            CommunicationResultStatus.Conflict => Conflict(result.Message),
            _ => Problem()
        };
}
