using PR.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Domain.Entities
{
    public class PaymentRequestLineItem
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public Money Amount { get; set; } = Money.Zero();
        public string BudgetCode { get; set; } = string.Empty;
        public string? AttachmentUrl { get; set; }
    }
}
