using System;
using System.Collections.Generic;
using System.Text;

namespace GPCompany.Finance.Domain.Enums
{
    public enum eCardFlag : short
    {
        MasterCard = 1,
        Visa = 2,
        Elo = 3,
        AmericanExpress = 4,
        Hipercard = 5,
        Other = 99
    }
}
