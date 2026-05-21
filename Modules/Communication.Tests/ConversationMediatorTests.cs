using App.Domain;
using App.DTO.v1;
using App.Modules.Communication.Application;
using App.Modules.Communication.Application.Conversations;
using Xunit;

namespace App.Modules.Communication.Tests;

public class ConversationMediatorTests
{
    [Fact]
    public async Task CreateConversationCommand_AllowsParticipantAndMessagesStayScoped()
    {
        await using var fixture = await CommunicationModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);

        var created = await fixture.Mediator.Send(new CreateConversationCommand(
            new ConversationCreateDto(student.Id, coach.Id),
            new CommunicationUserContext(student.Id, IsAdmin: false, IsCoach: false)));
        var message = await fixture.Mediator.Send(new SendConversationMessageCommand(
            created.Value!.Id,
            new MessageCreateDto("Hello coach."),
            new CommunicationUserContext(student.Id, IsAdmin: false, IsCoach: false)));
        var messages = await fixture.Mediator.Send(new ListConversationMessagesQuery(
            created.Value.Id,
            new CommunicationUserContext(coach.Id, IsAdmin: false, IsCoach: true)));

        Assert.Equal(CommunicationResultStatus.Success, created.Status);
        Assert.Equal(CommunicationResultStatus.Success, message.Status);
        Assert.Equal(CommunicationResultStatus.Success, messages.Status);
        Assert.Single(messages.Value!);
        Assert.Equal("Hello coach.", messages.Value![0].Body);
    }

    [Fact]
    public async Task GetConversationQuery_ForbidsNonParticipant()
    {
        await using var fixture = await CommunicationModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var otherStudent = await fixture.CreateUserAsync(AppRoles.Student);
        var created = await fixture.Mediator.Send(new CreateConversationCommand(
            new ConversationCreateDto(student.Id, coach.Id),
            new CommunicationUserContext(student.Id, IsAdmin: false, IsCoach: false)));

        var result = await fixture.Mediator.Send(new GetConversationQuery(
            created.Value!.Id,
            new CommunicationUserContext(otherStudent.Id, IsAdmin: false, IsCoach: false)));

        Assert.Equal(CommunicationResultStatus.Forbidden, result.Status);
    }
}
