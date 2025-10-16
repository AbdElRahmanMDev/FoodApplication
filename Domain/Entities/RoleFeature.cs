namespace Domain.Entities
{
    public class RoleFeature : BaseEntity
    {

        public Guid RoleId { get; set; }
        public Role Role { get; set; }



        public Guid FeatureId { get; set; }
        public Feature Feature { get; set; }
    }
}
