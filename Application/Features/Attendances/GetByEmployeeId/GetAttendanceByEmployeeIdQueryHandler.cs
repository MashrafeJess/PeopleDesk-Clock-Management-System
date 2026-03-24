using Application.Common;
using Application.Dto;
using Application.Interface;
using MediatR;

namespace Application.Features.Attendances.GetByEmployeeId
{
    internal class GetAttendanceByEmployeeIdQueryHandler(IAttendanceRepository repository) : IRequestHandler<GetAttendanceByEmployeeIdQuery, Result<List<AttendanceDto>>>
    {
        private readonly IAttendanceRepository _attendanceRepository = repository;
        public async Task<Result<List<AttendanceDto>>> Handle(GetAttendanceByEmployeeIdQuery request, CancellationToken cancellationToken)
        {
            var list = await _attendanceRepository.GetAttendancesByEmployeeId(request.EmployeeId, cancellationToken);
            if (list.Count == 0)
            {
                return Result<List<AttendanceDto>>.Fail("No attendance records found for the specified employee.", "NOT_FOUND");
            }
            var dtoList = list.Select(a => new AttendanceDto
            {
                AttendanceId = a.AttendanceId,
                EmployeeId = a.EmployeeId,
                ClockInTime = a.ClockIn,
                ClockOutTime = a.ClockOut,
                Status = a.Status.ToString(),
                IsAnomalousShift = a.IsAnomalousShift
            }).ToList();

            return Result<List<AttendanceDto>>.Ok(dtoList, "Attendance records retrieved successfully.");
        }
    }
}
