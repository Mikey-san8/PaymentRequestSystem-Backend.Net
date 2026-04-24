using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Application.DTOs
{
    public class PaymentRequestDto
    {
        public Guid Id { get; set; }
        public string RequesterUserId { get; set; } = string.Empty;
        public Guid VendorId { get; set; }
        public decimal TotalAmount { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<LineItemDto> LineItems { get; set; } = new();
    }

    public class LineItemDto
    {
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string BudgetCode { get; set; } = string.Empty;
    }
}
