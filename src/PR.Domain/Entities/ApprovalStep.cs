using PR.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Domain.Entities
{
    public enum ApprovalStepStatus { Pending, Completed, Skipped }

    public class ApprovalStep
    {
        public Guid Id { get; private set; }
        public Guid PaymentRequestId { get; private set; }
        public string RequiredRole { get; private set; } = string.Empty;
        public int Sequence { get; private set; }
        public ApprovalStepStatus Status { get; private set; }
        public string? ApprovedByUserId { get; private set; }
        public DateTime? CompletedAt { get; private set; }
        public ApprovalAction? Action { get; private set; }
        public string? Comments { get; private set; }

        public virtual PaymentRequest PaymentRequest { get; private set; } = null!;

        private ApprovalStep() { }

        internal static ApprovalStep Create(Guid paymentRequestId, string requiredRole, int sequence)
        {
            return new ApprovalStep
            {
                PaymentRequestId = paymentRequestId,
                RequiredRole = requiredRole,
                Sequence = sequence,
                Status = ApprovalStepStatus.Pending
            };
        }

        internal void Complete(string userId, ApprovalAction action, string? comments)
        {
            Status = ApprovalStepStatus.Completed;
            ApprovedByUserId = userId;
            CompletedAt = DateTime.UtcNow;
            Action = action;
            Comments = comments;
        }
    }
}
