using Application.Common;
using MediatR;

namespace Application.Features.Attendances.Create
{
    public sealed record CreateAttendanceCommand(Guid EmployeeId, DateTime ClockIn) : IRequest<Result<Guid>>;
}
