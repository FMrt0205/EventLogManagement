namespace EventLogManagement.Services
{
    public enum ServiceResultType
    {
        Success,
        NotFound,
        Forbidden,
        BadRequest
    }

    public class ServiceResult
    {
        public ServiceResultType Type { get; init; }
        public string? Message { get; init; }
        public bool IsSuccess => Type == ServiceResultType.Success;

        public static ServiceResult Ok() => new() { Type = ServiceResultType.Success };
        public static ServiceResult NotFound(string? message = null) => new() { Type = ServiceResultType.NotFound, Message = message };
        public static ServiceResult Forbidden() => new() { Type = ServiceResultType.Forbidden };
        public static ServiceResult BadRequest(string message) => new() { Type = ServiceResultType.BadRequest, Message = message };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; init; }

        public static ServiceResult<T> Ok(T data) => new() { Type = ServiceResultType.Success, Data = data };
        public static new ServiceResult<T> NotFound(string? message = null) => new() { Type = ServiceResultType.NotFound, Message = message };
        public static new ServiceResult<T> Forbidden() => new() { Type = ServiceResultType.Forbidden };
        public static new ServiceResult<T> BadRequest(string message) => new() { Type = ServiceResultType.BadRequest, Message = message };
    }
}
