namespace Application.Common.Errors
{
    public record Error(string Code, string Description, int? StatusCode)
    {
        public static readonly Error None = new(string.Empty, string.Empty, null);

        public static readonly Error InValidInput = new("InValidInput", "The input provided is invalid.", 400);
    }

}
