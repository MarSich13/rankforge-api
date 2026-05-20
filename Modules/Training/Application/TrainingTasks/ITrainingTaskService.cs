using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.TrainingTasks;

internal interface ITrainingTaskService
{
    Task<IReadOnlyList<TrainingTaskDto>> GetAllAsync(TrainingUserContext user, string culture);
    Task<TrainingResult<TrainingTaskDto>> GetAsync(Guid id, TrainingUserContext user, string culture);
    Task<TrainingResult<TrainingTaskDto>> CreateAsync(TrainingTaskCreateDto dto, TrainingUserContext user, string culture);
    Task<TrainingResult<TrainingTaskDto>> UpdateAsync(Guid id, TrainingTaskUpdateDto dto, TrainingUserContext user, string culture);
    Task<TrainingResult<Unit>> DeleteAsync(Guid id, TrainingUserContext user);
    Task<TrainingResult<TaskSubmissionDto>> SubmitAsync(Guid id, TaskSubmissionCreateDto dto, TrainingUserContext user);
}
