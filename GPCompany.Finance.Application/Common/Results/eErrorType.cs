using System;
using System.Collections.Generic;
using System.Text;

namespace GPCompany.Finance.Application.Common.Results
{
    public enum ErrorType
    {
        Validation,
        Business,
        NotFound,
        Unauthorized,
        Forbidden,
        Conflict,
        Unexpected
    }
}
