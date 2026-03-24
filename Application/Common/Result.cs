namespace Application.Common
{
    public class Result<T>
    {
        public bool Success { get; protected set; }
        public string Message { get; protected set; } = string.Empty;
        public T? Data { get; protected set; }
        public string? ErrorCode { get; protected set; }
        protected Result() { }
        public static Result<T> Ok(T data, string message = "Success")
            => new()
            { Success = true, Message = message, Data = data };
        public static Result<T> Fail(string message, string errorCode = "ERROR")
            => new()
            { Success = false, Message = message, ErrorCode = errorCode };

    }
    // Non-generic for commands that return nothing
    public class Result : Result<object>
    {
        public static Result Ok(string message = "Success")
            => new()
            { Success = true, Message = message };
        public static new Result Fail(string message, string errorCode = "ERROR")
            => new()
            { Success = false, Message = message, ErrorCode = errorCode };
    }
}
