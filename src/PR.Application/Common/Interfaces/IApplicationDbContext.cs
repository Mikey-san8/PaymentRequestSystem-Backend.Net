using Microsoft.EntityFrameworkCore;
using PR.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace PR.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<PaymentRequest> PaymentRequests { get; }
        DbSet<Vendor> Vendors { get; }
        DbSet<ApprovalStep> ApprovalSteps { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
