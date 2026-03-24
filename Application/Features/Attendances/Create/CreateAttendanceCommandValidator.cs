using FluentValidation;

namespace Application.Features.Attendances.Create
{
    public class CreateAttendanceCommandValidator : AbstractValidator<CreateAttendanceCommand>
    {
        public CreateAttendanceCommandValidator()
        {
            RuleFor(c => c.EmployeeId).NotEmpty().WithMessage("EmployeeId is required.");
            RuleFor(c => c.ClockIn).GreaterThan(DateTime.UtcNow.AddMinutes(-10))
            .WithMessage("ClockIn time cannot be in the past.");
        }
    }
}
