using App.BLL.Contracts;
using App.BLL.Services;
using App.BLL.Tests;
using App.DAL.EF;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace App.BLL.Tests.Services;

public class CoachingProgramServiceTests
{
    [Fact]
    public async Task DeleteAsync_RemovesProgramWithLessonsEnrollmentsAndStudentWork()
    {
        await using var fixture = await BllTestFixture.CreateAsync();
        var coach = await fixture.CreateCoachAsync();
        var student = await fixture.CreateStudentAsync();
        var game = await fixture.CreateGameAsync("overwatch");
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        await fixture.CreateLessonAsync(program.Id);
        var enrollment = await fixture.CreateEnrollmentAsync(student.Id, program.Id);
        await fixture.CreateTrainingTaskWithSubmissionAsync(enrollment.Id);
        await fixture.CreateGameplaySubmissionWithReviewAsync(enrollment.Id, coach.Id);
        var service = new CoachingProgramService(new AppUnitOfWork(fixture.DbContext));

        var result = await service.DeleteAsync(program.Id);

        Assert.Equal(DeleteResult.Deleted, result);
        Assert.Equal(0, await fixture.DbContext.CoachingPrograms.CountAsync());
        Assert.Equal(0, await fixture.DbContext.Lessons.CountAsync());
        Assert.Equal(0, await fixture.DbContext.Enrollments.CountAsync());
        Assert.Equal(0, await fixture.DbContext.TrainingTasks.CountAsync());
        Assert.Equal(0, await fixture.DbContext.TaskSubmissions.CountAsync());
        Assert.Equal(0, await fixture.DbContext.GameplaySubmissions.CountAsync());
        Assert.Equal(0, await fixture.DbContext.GameplayReviews.CountAsync());
    }
}
