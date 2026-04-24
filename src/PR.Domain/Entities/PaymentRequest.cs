using PR.Domain.Enums;
using PR.Domain.Events;
using PR.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Domain.Entities
{
    public class PaymentRequest
    {
        private readonly List<PaymentRequestLineItem> _lineItems = [];
        private readonly List<ApprovalStep> _approvalSteps = [];
        private readonly List<DomainEvent> _events = [];

        public Guid Id { get; private set; }
        public string RequesterUserId { get; private set; } = string.Empty;
        public Guid VendorId { get; private set; }
        public Vendor Vendor { get; private set; } = null!;
        public Money TotalAmount => _lineItems.Aggregate(Money.Zero(), (sum, item) => sum.Add(item.Amount));
        public RequestStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? SubmittedAt { get; private set; }
        public IReadOnlyList<PaymentRequestLineItem> LineItems => _lineItems.AsReadOnly();
        public IReadOnlyList<ApprovalStep> ApprovalSteps => _approvalSteps.AsReadOnly();
        public IReadOnlyList<DomainEvent> Events => _events.AsReadOnly();

        // For EF Core
        private PaymentRequest() { }

        public static PaymentRequest CreateDraft(string requesterUserId, Guid vendorId)
        {
            return new PaymentRequest
            {
                Id = Guid.NewGuid(),
                RequesterUserId = requesterUserId,
                VendorId = vendorId,
                Status = RequestStatus.Draft,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void AddLineItem(string description, Money amount, string budgetCode, string? attachmentUrl = null)
        {
            if (Status != RequestStatus.Draft)
                throw new InvalidOperationException("Can only add line items to draft requests.");

            _lineItems.Add(new PaymentRequestLineItem
            {
                Description = description,
                Amount = amount,
                BudgetCode = budgetCode,
                AttachmentUrl = attachmentUrl
            });
        }

        public void Submit(decimal managerApprovalLimit, decimal presidentApprovalLimit)
        {
            if (Status != RequestStatus.Draft)
                throw new InvalidOperationException("Only draft requests can be submitted.");

            Status = RequestStatus.PendingManager;
            SubmittedAt = DateTime.UtcNow;

            // Build approval steps based on amount
            var amount = TotalAmount.Amount;
            if (amount > presidentApprovalLimit)
                throw new InvalidOperationException($"Amount exceeds president limit of {presidentApprovalLimit}");

            // Step 1: Manager
            _approvalSteps.Add(ApprovalStep.Create(this.Id, "Manager", 1));

            // Step 2: President (if amount > manager limit)
            if (amount > managerApprovalLimit)
                _approvalSteps.Add(ApprovalStep.Create(this.Id, "President", 2));

            // Step 3: Finance always
            _approvalSteps.Add(ApprovalStep.Create(this.Id, "Finance", _approvalSteps.Count + 1));

            _events.Add(new PaymentRequestSubmittedEvent(this.Id, this.RequesterUserId, this.TotalAmount));
        }

        public void Approve(string userId, string role, ApprovalAction action, string? comments = null)
        {
            var currentStep = _approvalSteps.FirstOrDefault(s => s.Status == ApprovalStepStatus.Pending) ?? throw new InvalidOperationException("No pending approval step.");
            if (currentStep.RequiredRole != role)
                throw new UnauthorizedAccessException($"User with role {role} cannot approve this step.");

            currentStep.Complete(userId, action, comments);

            if (action == ApprovalAction.Reject)
            {
                Status = RequestStatus.Rejected;
                _events.Add(new PaymentRequestRejectedEvent(this.Id, userId, comments));
                return;
            }

            // Move to next step or mark as fully approved
            var nextStep = _approvalSteps.FirstOrDefault(s => s.Status == ApprovalStepStatus.Pending);
            if (nextStep == null)
            {
                Status = RequestStatus.FinanceReview; // last step done, now finance can release
                _events.Add(new PaymentRequestFullyApprovedEvent(this.Id));
            }
        }

        public void ReleaseForPayment()
        {
            if (Status != RequestStatus.FinanceReview)
                throw new InvalidOperationException("Only requests in finance review can be released.");

            Status = RequestStatus.ReleasedForPayment;
            _events.Add(new PaymentRequestReleasedEvent(this.Id));
        }

        public void MarkAsPaid() => Status = RequestStatus.Paid;
        public void MarkAsFailed() => Status = RequestStatus.Rejected;
    }
}
