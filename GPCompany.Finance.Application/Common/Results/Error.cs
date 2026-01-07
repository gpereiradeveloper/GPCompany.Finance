using System;
using System.Collections.Generic;
using System.Text;

namespace GPCompany.Finance.Application.Common.Results
{
    public sealed class Error
    {
        public string Code { get; }
        public string Message { get; }
        public ErrorType Type { get; }

        public Error(string code, string message, ErrorType type)
        {
            Code = code;
            Message = message;
            Type = type;
        }
    }
}
