using Application.Features.Attendances.ClockOut;
using Application.Features.Attendances.Create;
using Application.Features.Attendances.GetByEmployeeId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Web.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController(IMediator mediator) : BaseController
    {
        private readonly IMediator _mediator = mediator;
        [HttpPost("ClockIn")]
        public async Task<IActionResult> Create([FromBody] CreateAttendanceCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return ToResponse(result);
        }
        [HttpPut("ClockOut")]
        public async Task<IActionResult> ClockOut([FromBody] ClockOutAttendanceCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return ToResponse(result);
        }
        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetByEmployeeId([FromRoute]Guid employeeId, CancellationToken cancellationToken)
        {
            var query = new GetAttendanceByEmployeeIdQuery(employeeId);
            var result = await _mediator.Send(query, cancellationToken);
            return ToResponse(result);
        }
    }
}
