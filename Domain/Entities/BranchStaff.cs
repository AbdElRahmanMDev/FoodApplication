namespace Domain.Entities
{
    public class BranchStaff : BaseEntity
    {
        public Guid BranchId { get; set; }
        public Branch Branch { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }

        public string Position { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
