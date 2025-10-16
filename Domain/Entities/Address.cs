namespace Domain.Entities
{
    public class Address
    {
        public Guid Id { get; set; }

        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;

        public double? Latitude { get; set; }     // optional for map/delivery
        public double? Longitude { get; set; }    // optional for map/delivery
    }
}
