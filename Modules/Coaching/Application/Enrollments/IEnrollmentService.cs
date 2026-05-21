using App.DTO.v1;
using MediatR;

namespace App.Modules.Coaching.Application.Enrollments;

public interface IEnrollmentService
{
    Task<IReadOnlyList<EnrollmentDto>> GetAllAsync(CoachingUserContext user, string culture);
    Task<EnrollmentDto?> GetAsync(Guid id, CoachingUserContext user, string culture);
    Task<EnrollmentDto?> CreateAsync(EnrollmentCreateDto dto, string culture);
    Task<EnrollmentDto?> UpdateAsync(Guid id, EnrollmentUpdateDto dto, string culture);
    Task<bool> DeleteAsync(Guid id);
}
