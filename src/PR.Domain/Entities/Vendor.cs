using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Domain.Entities
{
    public class Vendor
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? TaxId { get; set; }
    }
}
