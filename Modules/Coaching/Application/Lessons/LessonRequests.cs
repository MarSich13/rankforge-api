using App.DTO.v1;
using App.Modules.Coaching.Application;
using MediatR;

namespace App.Modules.Coaching.Application.Lessons;

public record GetLessonQuery(Guid Id) : IRequest<LessonEditDto?>;

public record ListLessonsQuery(string Culture, Guid? CoachingProgramId = null) : IRequest<IReadOnlyList<LessonDto>>;

public record CreateLessonCommand(LessonCreateDto Dto) : IRequest<LessonEditDto>;

public record UpdateLessonCommand(Guid Id, LessonUpdateDto Dto, string Culture) : IRequest<LessonDto?>;

public record DeleteLessonCommand(Guid Id) : IRequest<DeleteCommandResult>;
