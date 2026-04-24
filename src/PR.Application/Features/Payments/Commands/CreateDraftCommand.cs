using MediatR;
using PR.Application.Common.Interfaces;
using PR.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Application.Features.Payments.Commands
{
    public record CreateDraftCommand(string RequesterUserId, Guid VendorId) : IRequest<Guid>;

    public class CreateDraftCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateDraftCommand, Guid>
    {
        public async Task<Guid> Handle(CreateDraftCommand request, CancellationToken cancellationToken)
        {
            var draft = PaymentRequest.CreateDraft(request.RequesterUserId, request.VendorId);
            context.PaymentRequests.Add(draft);
            await context.SaveChangesAsync(cancellationToken);
            return draft.Id;
        }
    }
}
