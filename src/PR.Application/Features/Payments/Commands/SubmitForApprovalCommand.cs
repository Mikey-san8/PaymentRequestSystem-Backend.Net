using MediatR;
using Microsoft.EntityFrameworkCore;
using PR.Application.Common.Exceptions;
using PR.Application.Common.Interfaces;
using PR.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Application.Features.Payments.Commands
{
    public record SubmitForApprovalCommand(Guid PaymentRequestId, decimal ManagerLimit, decimal PresidentLimit) : IRequest;

    public class SubmitForApprovalCommandHandler(IApplicationDbContext context) : IRequestHandler<SubmitForApprovalCommand>
    {
        public async Task Handle(SubmitForApprovalCommand request, CancellationToken cancellationToken)
        {
            var paymentRequest = await context.PaymentRequests
                .Include(r => r.LineItems)
                .FirstOrDefaultAsync(r => r.Id == request.PaymentRequestId, cancellationToken) ?? throw new NotFoundException(nameof(PaymentRequest), request.PaymentRequestId);
            paymentRequest.Submit(request.ManagerLimit, request.PresidentLimit);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
