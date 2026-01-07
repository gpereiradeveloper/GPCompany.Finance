using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GPCompany.Finance.Application.Common.Results
{
    public class Result
    {
        public bool IsSuccess => Status is ResultStatus.Success or ResultStatus.Created or ResultStatus.NoContent;

        public ResultStatus Status { get; }
        public IReadOnlyList<Error> Errors => _errors;
        public IReadOnlyList<string> Warnings => _warnings;

        protected readonly List<Error> _errors = new();
        protected readonly List<string> _warnings = new();

        protected Result(ResultStatus status)
        {
            Status = status;
        }

        public static Result Success(ResultStatus status = ResultStatus.Success)
            => new(status);

        public static Result Failure(ResultStatus status, params Error[] errors)
        {
            var result = new Result(status);
            result._errors.AddRange(errors);
            return result;
        }

        public Result AddWarning(string warning)
        {
            _warnings.Add(warning);
            return this;
        }
    }

    public class Result<T> : Result
    {
        public T? Value { get; }

        private Result(ResultStatus status, T? value)
            : base(status)
        {
            Value = value;
        }

        private Result(ResultStatus status, IEnumerable<Error> errors)
            : base(status)
        {
            _errors.AddRange(errors);
        }

        public static Result<T> Success(T value, ResultStatus status = ResultStatus.Success)
            => new(status, value);

        public static Result<T> Failure(ResultStatus status, params Error[] errors)
            => new(status, errors);
    }
}
