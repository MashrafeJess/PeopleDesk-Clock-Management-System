using Domain.Model;

namespace Application.Dto
{
    public class AttendanceDto
    {
        public Guid AttendanceId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime ClockInTime { get; set; }
        public DateTime? ClockOutTime { get; set; }
        public String Status { get; set; } = string.Empty;
        public bool IsAnomalousShift { get; set; }
    }
}
