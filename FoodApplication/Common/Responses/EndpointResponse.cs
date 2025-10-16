using Application.Common.Errors;

namespace FoodApplication.Common.Responses
{
    public record EndpointResponse<T>(T Data, bool IsSuccess, string message, Error ErrorCode)
    {
        public static EndpointResponse<T> Success(T data, string message = "")
        {
            return new EndpointResponse<T>(data, true, message, Error.None);
        }
        public static EndpointResponse<T> Failure(string message, Error errorCode)
        {
            return new EndpointResponse<T>(default!, false, message, errorCode);
        }

    }
}
