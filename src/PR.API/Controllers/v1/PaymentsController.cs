using MediatR;
using Microsoft.AspNetCore.Mvc;
using PR.Application.Features.Payments.Commands;

namespace PR.API.Controllers.v1
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PaymentsController(IMediator mediator) : ControllerBase
    {
        [HttpPost("draft")]
        public async Task<ActionResult<Guid>> CreateDraft([FromBody] CreateDraftCommand command)
        {
            var id = await mediator.Send(command);
            return Ok(id);
        }

        [HttpPost("{id:guid}/line-items")]
        public async Task<IActionResult> AddLineItem(Guid id, [FromBody] AddLineItemCommand command)
        {
            if (id != command.PaymentRequestId) return BadRequest("Id mismatch");
            await mediator.Send(command);
            return NoContent();
        }

        [HttpPost("{id:guid}/submit")]
        public async Task<IActionResult> Submit(Guid id, [FromBody] SubmitForApprovalCommand command)
        {
            if (id != command.PaymentRequestId) return BadRequest("Id mismatch");
            await mediator.Send(command);
            return Ok();
        }
    }
}
