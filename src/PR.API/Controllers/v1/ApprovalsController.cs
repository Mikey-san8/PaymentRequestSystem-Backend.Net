using MediatR;
using Microsoft.AspNetCore.Mvc;
using PR.Application.Features.Payments.Commands;
using PR.Application.Features.Payments.Queries;
using PR.Domain.Enums;

namespace PR.API.Controllers.v1
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ApprovalsController(IMediator mediator) : ControllerBase
    {
        [HttpGet("pending")]
        public async Task<IActionResult> GetPending([FromQuery] string role)
        {
            var result = await mediator.Send(new GetPendingApprovalsQuery(role));
            return Ok(result);
        }

        [HttpPost("{id:guid}/approve")]
        public async Task<IActionResult> Approve(Guid id, [FromBody] ApproveRequest request)
        {
            var command = new ApproveCommand(id, request.UserId, request.UserRole, ApprovalAction.Approve, request.Comments);
            await mediator.Send(command);
            return Ok();
        }

        [HttpPost("{id:guid}/reject")]
        public async Task<IActionResult> Reject(Guid id, [FromBody] RejectRequest request)
        {
            var command = new ApproveCommand(id, request.UserId, request.UserRole, ApprovalAction.Reject, request.Comments);
            await mediator.Send(command);
            return Ok();
        }
    }

    public record ApproveRequest(string UserId, string UserRole, string? Comments);
    public record RejectRequest(string UserId, string UserRole, string? Comments);
}
