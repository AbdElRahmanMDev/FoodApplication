namespace Domain.Entities
{
    public class Restaurant : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Previously on Branch
        public string PhoneNumber { get; set; } = string.Empty;
        public string WorkingHours { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public Guid AddressId { get; set; }
        public Address Address { get; set; } = default!;

        // Relationships you already had through Branch
        public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();

    }
}
