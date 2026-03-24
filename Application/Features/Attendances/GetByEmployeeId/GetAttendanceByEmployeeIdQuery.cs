using Application.Common;
using Application.Dto;
using MediatR;

namespace Application.Features.Attendances.GetByEmployeeId
{
    public sealed record GetAttendanceByEmployeeIdQuery(Guid EmployeeId) : IRequest<Result<List<AttendanceDto>>>;
}
