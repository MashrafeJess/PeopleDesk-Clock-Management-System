using Application.Common;
using Application.Interface;
using MediatR;

namespace Application.Features.Attendances.ClockOut
{
    internal class ClockOutAttendanceCommandHandler(IAttendanceRepository repository, IUnitOfWork unitOfWork) : IRequestHandler<ClockOutAttendanceCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IAttendanceRepository _repository = repository;
        public async Task<Result<Guid>> Handle(ClockOutAttendanceCommand request, CancellationToken cancellationToken)
        {
            var existingAttendance = await _repository.GetActiveAttendanceByEmployeeId(request.EmployeeId, cancellationToken);
            if (existingAttendance == null)
            {
                return await Task.FromResult(Result<Guid>.Fail("No active attendance record found for the employee.", "NOT_FOUND"));
            }
            existingAttendance.Update(request.ClockOutTime);
            await _repository.UpdateAsync(existingAttendance, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Result<Guid>.Ok(existingAttendance.AttendanceId, "Clock-out successful.");
        }
    }
}
