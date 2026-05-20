using App.DTO.v1;
using App.Modules.Coaching.Application.Services;
using MediatR;

namespace App.Modules.Coaching.Application.Lessons;

internal sealed class GetLessonHandler(ILessonService lessonService) : IRequestHandler<GetLessonQuery, LessonEditDto?>
{
    public Task<LessonEditDto?> Handle(GetLessonQuery request, CancellationToken cancellationToken) =>
        lessonService.GetAsync(request.Id);
}

internal sealed class ListLessonsHandler(ILessonService lessonService) : IRequestHandler<ListLessonsQuery, IReadOnlyList<LessonDto>>
{
    public Task<IReadOnlyList<LessonDto>> Handle(ListLessonsQuery request, CancellationToken cancellationToken) =>
        lessonService.GetAllAsync(request.Culture, request.CoachingProgramId);
}

internal sealed class CreateLessonHandler(ILessonService lessonService) : IRequestHandler<CreateLessonCommand, LessonEditDto>
{
    public Task<LessonEditDto> Handle(CreateLessonCommand request, CancellationToken cancellationToken) =>
        lessonService.CreateAsync(request.Dto);
}

internal sealed class UpdateLessonHandler(ILessonService lessonService) : IRequestHandler<UpdateLessonCommand, LessonDto?>
{
    public Task<LessonDto?> Handle(UpdateLessonCommand request, CancellationToken cancellationToken) =>
        lessonService.UpdateAsync(request.Id, request.Dto, request.Culture);
}

internal sealed class DeleteLessonHandler(ILessonService lessonService) : IRequestHandler<DeleteLessonCommand, DeleteCommandResult>
{
    public Task<DeleteCommandResult> Handle(DeleteLessonCommand request, CancellationToken cancellationToken) =>
        lessonService.DeleteAsync(request.Id);
}
