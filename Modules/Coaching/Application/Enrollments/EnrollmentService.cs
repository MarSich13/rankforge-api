using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Coaching.Application.Enrollments;

internal sealed class EnrollmentService(AppDbContext db) : IEnrollmentService
{
    public async Task<IReadOnlyList<EnrollmentDto>> GetAllAsync(CoachingUserContext user, string culture)
    {
        var query = BaseQuery();
        if (user.IsCoach)
        {
            query = query.Where(x => x.CoachingProgram.CoachId == user.UserId);
        }
        else if (!user.IsAdmin)
        {
            query = query.Where(x => x.StudentId == user.UserId);
        }

        var enrollments = await query
            .OrderBy(x => x.Student.DisplayName)
            .ThenBy(x => x.CoachingProgram.Title.En)
            .ToListAsync();
        return enrollments.Select(x => ToDto(x, culture)).ToList();
    }

    public async Task<EnrollmentDto?> GetAsync(Guid id, CoachingUserContext user, string culture)
    {
        var enrollment = await BaseQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (enrollment is null || !CanRead(enrollment, user)) return null;
        return ToDto(enrollment, culture);
    }

    public async Task<EnrollmentDto?> CreateAsync(EnrollmentCreateDto dto, string culture)
    {
        if (!await db.AppUsers.AnyAsync(x => x.Id == dto.StudentId) ||
            !await db.CoachingPrograms.AnyAsync(x => x.Id == dto.CoachingProgramId))
        {
            return null;
        }

        var enrollment = new Enrollment
        {
            StudentId = dto.StudentId,
            CoachingProgramId = dto.CoachingProgramId,
            Status = ParseStatus(dto.Status)
        };
        db.Enrollments.Add(enrollment);
        await db.SaveChangesAsync();

        return await GetForAdminAsync(enrollment.Id, culture);
    }

    public async Task<EnrollmentDto?> UpdateAsync(Guid id, EnrollmentUpdateDto dto, string culture)
    {
        var enrollment = await db.Enrollments.FirstOrDefaultAsync(x => x.Id == id);
        if (enrollment is null ||
            !await db.AppUsers.AnyAsync(x => x.Id == dto.StudentId) ||
            !await db.CoachingPrograms.AnyAsync(x => x.Id == dto.CoachingProgramId))
        {
            return null;
        }

        enrollment.StudentId = dto.StudentId;
        enrollment.CoachingProgramId = dto.CoachingProgramId;
        enrollment.Status = ParseStatus(dto.Status);
        enrollment.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return await GetForAdminAsync(enrollment.Id, culture);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var enrollment = await db.Enrollments.FirstOrDefaultAsync(x => x.Id == id);
        if (enrollment is null) return false;

        db.Enrollments.Remove(enrollment);
        await db.SaveChangesAsync();
        return true;
    }

    private IQueryable<Enrollment> BaseQuery() => db.Enrollments
        .Include(x => x.Student)
        .Include(x => x.CoachingProgram)
        .AsQueryable();

    private async Task<EnrollmentDto?> GetForAdminAsync(Guid id, string culture)
    {
        var enrollment = await BaseQuery().FirstOrDefaultAsync(x => x.Id == id);
        return enrollment is null ? null : ToDto(enrollment, culture);
    }

    private static bool CanRead(Enrollment enrollment, CoachingUserContext user) =>
        user.IsAdmin ||
        enrollment.StudentId == user.UserId ||
        (user.IsCoach && enrollment.CoachingProgram.CoachId == user.UserId);

    private static EnrollmentStatus ParseStatus(string status) =>
        Enum.TryParse<EnrollmentStatus>(status, ignoreCase: true, out var parsed) ? parsed : EnrollmentStatus.Active;

    private static EnrollmentDto ToDto(Enrollment enrollment, string culture) =>
        new(
            enrollment.Id,
            enrollment.StudentId,
            enrollment.CoachingProgramId,
            enrollment.Student.DisplayName,
            enrollment.CoachingProgram.Title.Translate(culture),
            enrollment.Status.ToString());
}
