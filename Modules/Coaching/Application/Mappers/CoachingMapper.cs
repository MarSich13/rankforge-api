using App.Domain;
using App.Domain.Common;
using App.DTO.v1;

namespace App.Modules.Coaching.Application.Mappers;

internal static class CoachingMapper
{
    public static LangStrDto ToDto(this LangStr value) => new(value.En, value.Et, value.Ru);

    public static void Apply(this LangStr value, LangStrDto dto)
    {
        value.En = dto.En;
        value.Et = dto.Et;
        value.Ru = dto.Ru;
    }

    public static GameDto ToDto(this Game game, string culture) =>
        new(game.Id, game.Slug, game.Name.Translate(culture));

    public static GameEditDto ToEditDto(this Game game) =>
        new(game.Id, game.Slug, game.Name.ToDto());

    public static CoachingProgramDto ToDto(this CoachingProgram program, string culture) =>
        new(
            program.Id,
            program.Title.Translate(culture),
            program.Description,
            program.Game.Name.Translate(culture),
            program.Coach.DisplayName,
            program.Level.ToString(),
            program.Price);

    public static CoachingProgramEditDto ToEditDto(this CoachingProgram program) =>
        new(
            program.Id,
            program.GameId,
            program.CoachId,
            program.Title.ToDto(),
            program.Description,
            program.Level.ToString(),
            program.Price);

    public static LessonDto ToDto(this Lesson lesson, string culture) =>
        new(
            lesson.Id,
            lesson.CoachingProgramId,
            lesson.CoachingProgram.Title.Translate(culture),
            lesson.Title.Translate(culture),
            lesson.Content,
            lesson.ScheduledAtUtc);

    public static LessonEditDto ToEditDto(this Lesson lesson) =>
        new(lesson.Id, lesson.CoachingProgramId, lesson.Title.ToDto(), lesson.Content, lesson.ScheduledAtUtc);
}
