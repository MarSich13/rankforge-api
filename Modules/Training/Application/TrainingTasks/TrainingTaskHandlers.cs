using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.TrainingTasks;

internal sealed class ListTrainingTasksHandler(ITrainingTaskService trainingTaskService)
    : IRequestHandler<ListTrainingTasksQuery, IReadOnlyList<TrainingTaskDto>>
{
    public Task<IReadOnlyList<TrainingTaskDto>> Handle(ListTrainingTasksQuery request, CancellationToken cancellationToken) =>
        trainingTaskService.GetAllAsync(request.User, request.Culture);
}

internal sealed class GetTrainingTaskHandler(ITrainingTaskService trainingTaskService)
    : IRequestHandler<GetTrainingTaskQuery, TrainingResult<TrainingTaskDto>>
{
    public Task<TrainingResult<TrainingTaskDto>> Handle(GetTrainingTaskQuery request, CancellationToken cancellationToken) =>
        trainingTaskService.GetAsync(request.Id, request.User, request.Culture);
}

internal sealed class CreateTrainingTaskHandler(ITrainingTaskService trainingTaskService)
    : IRequestHandler<CreateTrainingTaskCommand, TrainingResult<TrainingTaskDto>>
{
    public Task<TrainingResult<TrainingTaskDto>> Handle(CreateTrainingTaskCommand request, CancellationToken cancellationToken) =>
        trainingTaskService.CreateAsync(request.Dto, request.User, request.Culture);
}

internal sealed class UpdateTrainingTaskHandler(ITrainingTaskService trainingTaskService)
    : IRequestHandler<UpdateTrainingTaskCommand, TrainingResult<TrainingTaskDto>>
{
    public Task<TrainingResult<TrainingTaskDto>> Handle(UpdateTrainingTaskCommand request, CancellationToken cancellationToken) =>
        trainingTaskService.UpdateAsync(request.Id, request.Dto, request.User, request.Culture);
}

internal sealed class DeleteTrainingTaskHandler(ITrainingTaskService trainingTaskService)
    : IRequestHandler<DeleteTrainingTaskCommand, TrainingResult<Unit>>
{
    public Task<TrainingResult<Unit>> Handle(DeleteTrainingTaskCommand request, CancellationToken cancellationToken) =>
        trainingTaskService.DeleteAsync(request.Id, request.User);
}

internal sealed class SubmitTrainingTaskHandler(ITrainingTaskService trainingTaskService)
    : IRequestHandler<SubmitTrainingTaskCommand, TrainingResult<TaskSubmissionDto>>
{
    public Task<TrainingResult<TaskSubmissionDto>> Handle(SubmitTrainingTaskCommand request, CancellationToken cancellationToken) =>
        trainingTaskService.SubmitAsync(request.Id, request.Dto, request.User);
}
