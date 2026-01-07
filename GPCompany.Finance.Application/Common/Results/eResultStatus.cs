using System;
using System.Collections.Generic;
using System.Text;

namespace GPCompany.Finance.Application.Common.Results
{
    public enum ResultStatus
    {
        Success = 0,
        Created = 1,
        NoContent = 2,

        ValidationError = 10,
        NotFound = 11,
        Conflict = 12,
        Unauthorized = 13,
        Forbidden = 14,

        BusinessError = 20,
        ExternalDependencyError = 21,

        UnexpectedError = 99
    }
}
