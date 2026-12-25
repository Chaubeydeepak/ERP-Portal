namespace WorkERP.Shared.Results
{
    public enum ErrorType
    {
        Validation,     // 400
        Forbidden,      // 403
        NotFound,       // 404
        Conflict        // 409
    }

    public record Error(ErrorType Type, string Message);

    // What a service returns: success, or an error the controller turns into a status code
    public class Result
    {
        protected Result(Error? error) => Error = error;

        public Error? Error { get; }
        public bool IsSuccess => Error is null;

        public static Result Success() => new(null);
        public static Result Failure(ErrorType type, string message) => new(new Error(type, message));
    }

    public class Result<T> : Result
    {
        private Result(T? value, Error? error) : base(error) => Value = value;

        public T? Value { get; }

        public static Result<T> Success(T value) => new(value, null);
        public static new Result<T> Failure(ErrorType type, string message) => new(default, new Error(type, message));

        // Lets a method return an error from a Result without a value
        public static implicit operator Result<T>(Error error) => new(default, error);
    }
}
