using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; }
        public IReadOnlyList<Error> Errors { get; }
        protected Result(bool isSuccess, IReadOnlyList<Error> errors)
        {
            if (isSuccess && errors.Count > 0)
                throw new InvalidOperationException("A successful result cannot contain errors.");

            if (!isSuccess && errors.Count == 0)
                throw new InvalidOperationException("A failed result must contain at least one error.");
          
            IsSuccess = isSuccess;
            Errors = errors;
        }
        public static Result Ok() => new(true, []);
        public static Result Fail(Error error) => new Result(false, [error] );
        public static Result Fail(IReadOnlyList<Error> errors) => new Result(false, errors);
    }

    public class Result<TValue>:Result
    {
        private readonly TValue _value;
        public TValue Data => IsSuccess ? _value : throw new InvalidOperationException("Cannot access the value of a failed result.");
        private Result(TValue value) : base(true, [])
        {
            _value = value;
        }
        private Result(Error error) : base(false, [error])
        {
            _value = default!;
        }
        private Result(IReadOnlyList<Error> errors) : base(false, errors)
        {
            _value = default!;
        }

        public static Result<TValue> Ok(TValue value) => new(value);
        public static new  Result<TValue> Fail(Error error) => new(error);
        public static new Result<TValue> Fail(IReadOnlyList<Error> errors) => new(errors);
        public static implicit operator Result<TValue>(TValue value) => Ok(value);
        public static implicit operator Result<TValue>(Error error) => Fail(error);

    }

}
