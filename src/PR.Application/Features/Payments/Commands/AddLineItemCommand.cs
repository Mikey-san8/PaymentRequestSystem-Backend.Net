using MediatR;
using Microsoft.EntityFrameworkCore;
using PR.Application.Common.Interfaces;
using PR.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Application.Features.Payments.Commands
{
    public record AddLineItemCommand(Guid PaymentRequestId, string Description, decimal Amount, string CurrencyCode, string BudgetCode, string? AttachmentUrl) : IRequest;

    public class AddLineItemCommandHandler(IApplicationDbContext context) : IRequestHandler<AddLineItemCommand>
    {
        public async Task Handle(AddLineItemCommand request, CancellationToken cancellationToken)
        {
            var requestEntity = await context.PaymentRequests
                .Include(r => r.LineItems)
                .FirstOrDefaultAsync(r => r.Id == request.PaymentRequestId, cancellationToken) ?? throw new Exception("Payment request not found");
            var money = new Money(request.Amount, request.CurrencyCode);
            requestEntity.AddLineItem(request.Description, money, request.BudgetCode, request.AttachmentUrl);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
