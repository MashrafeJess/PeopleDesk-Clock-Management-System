using System.ComponentModel.DataAnnotations;
using Domain.Exception;

namespace Domain.Model
{
    public class Attendance
    {
        public Guid AttendanceId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime ClockIn { get; set; }
        public DateTime ?ClockOut { get; set; }
        public AttendanceStatus Status{ get; set; }
        public bool IsAnomalousShift { get; set; }
        private Attendance() { }
        public static Attendance Create(Guid employeeId,DateTime ClockIn)
        {
            if(ClockIn.Hour <= 0)
            {
                throw new DomainException("ClockIn time cannot be zero or negative.");
            }
            if(ClockIn.Hour > 24)
            {
                throw new DomainException("ClockIn time cannot exceed 24 hours.");
            }
            if (ClockIn.Hour < 6 || ClockIn.Hour > 22)
            {
                throw new DomainException("ClockIn time must be between 6:00 AM and 10:00 PM.");
            }
            return new Attendance
            {
                AttendanceId = Guid.NewGuid(),
                EmployeeId = employeeId,
                ClockIn = ClockIn,
                ClockOut = null,
                Status = AttendanceStatus.ClockedIn,
                IsAnomalousShift = false
            };
        }
        public void Update(DateTime clockOut)
        {
            if (clockOut.Hour <= 0)
            {
                throw new DomainException("ClockOut time cannot be zero or negative.");
            }
            if (clockOut.Hour > 24)
            {
                throw new DomainException("ClockOut time cannot exceed 24 hours.");
            }
            if (clockOut.Hour < 6 || clockOut.Hour > 22)
            {
                throw new DomainException("ClockOut time must be between 6:00 AM and 10:00 PM.");
            }
            if (Status!=AttendanceStatus.ClockedIn)
            {
                throw new DomainException("Cannot clock out when not clocked in.");
            }
            if (clockOut <= ClockIn)
            {
                throw new DomainException("ClockOut time must be after ClockIn time.");
            }
            if((clockOut - ClockIn).TotalHours > 12)
            {
                IsAnomalousShift = true;
            }
            ClockOut = clockOut;
            Status = AttendanceStatus.ClockedOut;
        }
        
    }

    public enum AttendanceStatus
    {
       ClockedIn, ClockedOut
    }
}
