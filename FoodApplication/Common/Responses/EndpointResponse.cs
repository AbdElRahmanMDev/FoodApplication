using Application.Common.Enums;

namespace FoodApplication.Common.Responses
{
    public record EndpointResponse<T>(T Data, bool IsSuccess, string message, ErrorCode ErrorCode)
    {
        public static EndpointResponse<T> Success(T data, string message = "")
        {
            return new EndpointResponse<T>(data, true, message, ErrorCode.None);
        }
        public static EndpointResponse<T> Failure(string message, ErrorCode errorCode = ErrorCode.None)
        {
            return new EndpointResponse<T>(default!, false, message, errorCode);
        }
        public static EndpointResponse<T> Failure(ErrorCode errorCode)
        {
            return new EndpointResponse<T>(default!, false, string.Empty, errorCode);
        }
    }
}
