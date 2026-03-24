using FluentValidation;

namespace Application.Features.Attendances.GetByEmployeeId
{
    public class GetAttendanceByEmployeeIdQueryValidator : AbstractValidator<GetAttendanceByEmployeeIdQuery>
    {
        public GetAttendanceByEmployeeIdQueryValidator()
        {
            RuleFor(x => x.EmployeeId).NotEmpty().WithMessage("EmployeeId Required");
        }
    }
}
