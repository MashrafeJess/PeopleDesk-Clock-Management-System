using FluentValidation;

namespace Application.Features.Attendances.ClockOut
{
    internal class ClockOutAttendanceCommandValidator : AbstractValidator<ClockOutAttendanceCommand>
    {
        public ClockOutAttendanceCommandValidator()
        {
            RuleFor(c => c.EmployeeId).NotEmpty().WithMessage("EmployeeId is required.");
            RuleFor(c => c.ClockOutTime).GreaterThan(DateTime.UtcNow.AddMinutes(-10))
            .WithMessage("ClockIn time cannot be in the past.");
        }
    }
}
