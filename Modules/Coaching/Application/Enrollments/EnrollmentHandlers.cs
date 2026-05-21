using App.DTO.v1;
using MediatR;

namespace App.Modules.Coaching.Application.Enrollments;

internal sealed class ListEnrollmentsHandler(IEnrollmentService enrollmentService)
    : IRequestHandler<ListEnrollmentsQuery, IReadOnlyList<EnrollmentDto>>
{
    public Task<IReadOnlyList<EnrollmentDto>> Handle(ListEnrollmentsQuery request, CancellationToken cancellationToken) =>
        enrollmentService.GetAllAsync(request.User, request.Culture);
}

internal sealed class GetEnrollmentHandler(IEnrollmentService enrollmentService)
    : IRequestHandler<GetEnrollmentQuery, EnrollmentDto?>
{
    public Task<EnrollmentDto?> Handle(GetEnrollmentQuery request, CancellationToken cancellationToken) =>
        enrollmentService.GetAsync(request.Id, request.User, request.Culture);
}

internal sealed class CreateEnrollmentHandler(IEnrollmentService enrollmentService)
    : IRequestHandler<CreateEnrollmentCommand, EnrollmentDto?>
{
    public Task<EnrollmentDto?> Handle(CreateEnrollmentCommand request, CancellationToken cancellationToken) =>
        enrollmentService.CreateAsync(request.Dto, request.Culture);
}

internal sealed class UpdateEnrollmentHandler(IEnrollmentService enrollmentService)
    : IRequestHandler<UpdateEnrollmentCommand, EnrollmentDto?>
{
    public Task<EnrollmentDto?> Handle(UpdateEnrollmentCommand request, CancellationToken cancellationToken) =>
        enrollmentService.UpdateAsync(request.Id, request.Dto, request.Culture);
}

internal sealed class DeleteEnrollmentHandler(IEnrollmentService enrollmentService)
    : IRequestHandler<DeleteEnrollmentCommand, bool>
{
    public Task<bool> Handle(DeleteEnrollmentCommand request, CancellationToken cancellationToken) =>
        enrollmentService.DeleteAsync(request.Id);
}
