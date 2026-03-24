using Application.Common;
using Application.Interface;
using Domain.Model;
using MediatR;

namespace Application.Features.Attendances.Create
{
    public class CreateAttendanceCommandHandler(IAttendanceRepository repo, IUnitOfWork unitOfWork) : IRequestHandler<CreateAttendanceCommand, Result<Guid>>
    {
        private readonly IAttendanceRepository _repo = repo;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<Result<Guid>> Handle(CreateAttendanceCommand command, CancellationToken cancellationToken)
        {
            var existingAttendance = await _repo.GetActiveAttendanceByEmployeeId(command.EmployeeId, cancellationToken);
            if (existingAttendance != null)
            {
                return Result<Guid>.Fail("Employee has an active attendance record. Please clock out before clocking in again.", "ALREADY_CLOCKED_IN");
            }
            Attendance attendance = Attendance.Create(command.EmployeeId, command.ClockIn);
            await _repo.Create(attendance, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Result<Guid>.Ok(attendance.AttendanceId, "Attendance Created Successfully");
        }
    }
}
