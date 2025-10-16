namespace Domain.Entities
{
    public class Restaurant : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string LogoUrl { get; set; }
        public string Email { get; set; }

        public Guid AddressId { get; set; }
        public Address Address { get; set; }

        public ICollection<Branch> Branches { get; set; }

    }
}
