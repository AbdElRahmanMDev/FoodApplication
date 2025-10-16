namespace Domain.Entities
{
    public class DeliveryDriver : BaseEntity
    {
        public Guid UserId { get; set; }     // The user with role = "Delivery"
        public User User { get; set; }

        public string VehicleType { get; set; }     // Bike, Car, etc.
        public string LicenseNumber { get; set; }   // Optional
        public bool IsAvailable { get; set; } = true;

        // Navigation
        public ICollection<Delivery> Deliveries { get; set; }
    }
}
