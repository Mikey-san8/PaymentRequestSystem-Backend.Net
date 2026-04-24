using System;
using System.Collections.Generic;
using System.Text;

namespace PR.Domain.Enums
{
    public enum RequestStatus
    {
        Draft = 0,
        PendingManager = 1,
        PendingPresident = 2,
        FinanceReview = 3,
        ReleasedForPayment = 4,
        Paid = 5,
        Rejected = 6
    }
}
