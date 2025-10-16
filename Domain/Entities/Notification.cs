using Domain.Entities.Common;

namespace Domain.Entities
{
    public class Notification : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;

        // Optional: context
        public Guid? OrderId { get; set; }
        public Order? Order { get; set; }

        public NotificationType Type { get; set; }


    }
}
