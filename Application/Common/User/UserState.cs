namespace Application.Common.User
{
    public class UserState
    {
        public Guid Id { get; set; }

        public bool IsAuthenticated { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public string RoleName { get; set; }

        public string UserStatus { get; set; }


    }
}
