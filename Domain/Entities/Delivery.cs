using Domain.Entities.Common;

namespace Domain.Entities
{
    public class Delivery : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; }

        public Guid DriverId { get; set; }
        public DeliveryDriver Driver { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public DeliveryStatus Status { get; set; }

        public string Notes { get; set; }  // Optional field (e.g., “Customer not available”)
    }
}
