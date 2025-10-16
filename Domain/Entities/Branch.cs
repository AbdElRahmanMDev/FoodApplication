namespace Domain.Entities
{
    public class Branch : BaseEntity
    {
        public Restaurant Restaurant { get; set; }

        public Guid RestaurantId { get; set; }

        public string Name { get; set; } = string.Empty;               // "Miami Branch"
        public string PhoneNumber { get; set; } = string.Empty;
        public string WorkingHours { get; set; } = string.Empty;        // "9 AM - 11 PM"
        public bool IsActive { get; set; } = true;


        public Guid AddressId { get; set; }              // ✅ Branch location
        public Address Address { get; set; }


        public ICollection<BranchStaff> StaffMembers { get; set; }

        public ICollection<MenuItem> MenuItems { get; set; }
        public ICollection<Order> Orders { get; set; }

    }
}
