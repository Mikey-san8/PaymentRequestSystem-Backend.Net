using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Domain.ValueObjects
{
    public record Money(decimal Amount, string CurrencyCode)
    {
        public static Money Zero(string currencyCode = "USD") => new(0, currencyCode);
        public Money Add(Money other) => new(Amount + other.Amount, CurrencyCode);
    }
}
