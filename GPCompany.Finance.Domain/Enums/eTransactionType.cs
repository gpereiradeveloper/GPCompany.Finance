using System;
using System.Collections.Generic;
using System.Text;

namespace GPCompany.Finance.Domain.Enums
{
    public enum eTransactionType : short
    {
        Payment = 1,
        Purchase = 2,
        Transfer = 3,
        Refund = 4,
        Withdrawal = 5,
        Deposit = 6,
        Fee = 7,
        Interest = 8,
        Adjustment = 9,
        ReceivedTransfer = 10
    }
}
