namespace Application.Common.Enums;

public enum ErrorCode
{
    None=0,
    NotFound = 1,
    Validation = 2,
    Unauthorized = 3,
    Conflict = 4,
    InternalError = 5,
    CategoryAlreadyExist=7,


    InvalidInput=15,
   //User Error From 100-200

    EmailIsAlreadyExist=100,
    UserNotFound=101,
    InValidPassword=102


}
