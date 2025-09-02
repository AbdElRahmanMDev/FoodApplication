using Application.Common.Enums;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Application.Common.Results;



public record RequestResult<T>(T Data, bool IsSuccess, string message, ErrorCode ErrorCode)
{
    public static RequestResult<T> Success(T data, string message = "")
    {
        return new RequestResult<T>(data, true, message, ErrorCode.None);
    }
    public static RequestResult<T> Failure(ErrorCode errorCode = ErrorCode.None,string? message=null)
    {
        return new RequestResult<T>(default!, false, message ?? string.Empty, errorCode);
    }
  
}
//public class Result
//{

//    public bool _IsSuccess { get; set; }

//    public string? _Message { get; set; }

//    public ErrorCode _Error { get; set; }

//    public Result(bool IsSuccess, ErrorCode errorCode, string? message)
//    {
//        _IsSuccess = IsSuccess;
//        _Error = errorCode;
//        _Message = message;
//    }

//    public static Result Success(string? message) => new Result(true, ErrorCode.None, message);
//    public static Result Failure(ErrorCode error, string? message) => new Result(false, error, message);

//    public static Result<T> Succes<T>(T value, string? message = null) => new(value, true, ErrorCode.None, message);
//    public static Result<T> Failure<T>(ErrorCode error, string? message) => new(default, false, error, message);
//}

//public class Result<T> : Result
//{
//    public readonly T? _value;

//    public Result(T? value, bool success, ErrorCode error, string? message) : base(success, error, message)
//    {
//        _value = value;

//    }

//}



