using App.Domain;
using App.DTO.v1;
using App.Modules.Coaching.Application;
using App.Modules.Coaching.Application.Enrollments;
using Xunit;

namespace App.Modules.Coaching.Tests;

public class EnrollmentMediatorTests
{
    [Fact]
    public async Task ListEnrollmentsQuery_ScopesStudentToOwnEnrollments()
    {
        await using var fixture = await CoachingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateCoachAsync();
        var student = await fixture.CreateStudentAsync();
        var otherStudent = await fixture.CreateStudentAsync();
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        await fixture.Mediator.Send(new CreateEnrollmentCommand(new EnrollmentCreateDto(student.Id, program.Id, App.Domain.EnrollmentStatus.Active.ToString()), "en-US"));
        await fixture.Mediator.Send(new CreateEnrollmentCommand(new EnrollmentCreateDto(otherStudent.Id, program.Id, App.Domain.EnrollmentStatus.Active.ToString()), "en-US"));

        var enrollments = await fixture.Mediator.Send(new ListEnrollmentsQuery(
            new CoachingUserContext(student.Id, IsAdmin: false, IsCoach: false),
            "en-US"));

        Assert.Single(enrollments);
        Assert.Equal(student.Id, enrollments[0].StudentId);
    }

    [Fact]
    public async Task GetEnrollmentQuery_AllowsAssignedCoachAndForbidsOtherCoachByReturningNull()
    {
        await using var fixture = await CoachingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateCoachAsync();
        var otherCoach = await fixture.CreateCoachAsync();
        var student = await fixture.CreateStudentAsync();
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        var created = await fixture.Mediator.Send(new CreateEnrollmentCommand(new EnrollmentCreateDto(student.Id, program.Id, EnrollmentStatus.Active.ToString()), "en-US"));

        var allowed = await fixture.Mediator.Send(new GetEnrollmentQuery(
            created!.Id,
            new CoachingUserContext(coach.Id, IsAdmin: false, IsCoach: true),
            "en-US"));
        var forbidden = await fixture.Mediator.Send(new GetEnrollmentQuery(
            created.Id,
            new CoachingUserContext(otherCoach.Id, IsAdmin: false, IsCoach: true),
            "en-US"));

        Assert.NotNull(allowed);
        Assert.Null(forbidden);
    }
}
