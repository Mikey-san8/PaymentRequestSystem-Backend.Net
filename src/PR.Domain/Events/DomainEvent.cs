using PR.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Domain.Events
{
    public abstract class DomainEvent
    {
        public DateTime OccurredOn { get; protected set; } = DateTime.UtcNow;
    }

    public class PaymentRequestSubmittedEvent(Guid requestId, string requesterUserId, Money amount) : DomainEvent
    {
        public Guid RequestId { get; } = requestId;
        public string RequesterUserId { get; } = requesterUserId;
        public Money Amount { get; } = amount;
    }

    public class PaymentRequestRejectedEvent(Guid requestId, string rejectedByUserId, string? reason) : DomainEvent
    {
        public Guid RequestId { get; } = requestId;
        public string RejectedByUserId { get; } = rejectedByUserId;
        public string? Reason { get; } = reason;
    }

    public class PaymentRequestFullyApprovedEvent(Guid requestId) : DomainEvent
    {
        public Guid RequestId { get; } = requestId;
    }

    public class PaymentRequestReleasedEvent(Guid requestId) : DomainEvent
    {
        public Guid RequestId { get; } = requestId;
    }
}
