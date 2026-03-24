using Application.Common;
using MediatR;

namespace Application.Features.Attendances.ClockOut
{
    public sealed record ClockOutAttendanceCommand(Guid EmployeeId, DateTime ClockOutTime) : IRequest<Result<Guid>>;
}