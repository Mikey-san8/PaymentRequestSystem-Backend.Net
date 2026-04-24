using MediatR;
using Microsoft.EntityFrameworkCore;
using PR.Application.Common.Interfaces;
using PR.Domain.Entities;
using PR.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Application.Features.Payments.Commands
{
    public record ApproveCommand(
        Guid PaymentRequestId,
        string UserId,
        string UserRole,
        ApprovalAction Action,
        string? Comments = null) : IRequest;

    public class ApproveCommandHandler(IApplicationDbContext context) : IRequestHandler<ApproveCommand>
    {
        public async Task Handle(ApproveCommand request, CancellationToken cancellationToken)
        {
            var paymentRequest = await context.PaymentRequests
                .Include(r => r.ApprovalSteps)
                .FirstOrDefaultAsync(r => r.Id == request.PaymentRequestId, cancellationToken) ?? throw new Common.Exceptions.NotFoundException(nameof(PaymentRequest), request.PaymentRequestId);
            paymentRequest.Approve(request.UserId, request.UserRole, request.Action, request.Comments);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
