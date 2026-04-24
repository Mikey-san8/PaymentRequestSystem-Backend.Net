using MediatR;
using Microsoft.EntityFrameworkCore;
using PR.Application.Common.Interfaces;
using PR.Application.DTOs;
using PR.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Application.Features.Payments.Queries
{
    public record GetPendingApprovalsQuery(string UserRole) : IRequest<List<PaymentRequestDto>>;

    public class GetPendingApprovalsQueryHandler(IApplicationDbContext context) : IRequestHandler<GetPendingApprovalsQuery, List<PaymentRequestDto>>
    {
        public async Task<List<PaymentRequestDto>> Handle(GetPendingApprovalsQuery request, CancellationToken cancellationToken)
        {
            var pendingRequests = await context.PaymentRequests
                .Include(r => r.LineItems)
                .Include(r => r.ApprovalSteps)
                .Where(r => r.ApprovalSteps.Any(s => s.Status == ApprovalStepStatus.Pending && s.RequiredRole == request.UserRole))
                .ToListAsync(cancellationToken);

            return [.. pendingRequests.Select(MapToDto)];
        }

        private PaymentRequestDto MapToDto(PaymentRequest request) => new()
        {
            Id = request.Id,
            RequesterUserId = request.RequesterUserId,
            VendorId = request.VendorId,
            TotalAmount = request.TotalAmount.Amount,
            CurrencyCode = request.TotalAmount.CurrencyCode,
            Status = request.Status.ToString(),
            LineItems = [.. request.LineItems.Select(i => new LineItemDto
            {
                Description = i.Description,
                Amount = i.Amount.Amount,
                BudgetCode = i.BudgetCode
            })]
        };
    }
}
