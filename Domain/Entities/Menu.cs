namespace Domain.Entities
{
    //   Include this only if you want multiple menus (e.g., Breakfast, Ramadan Menu):
    public class Menu : BaseEntity
    {
        public string Name { get; set; }             // e.g. "Breakfast Menu"
        public Guid BranchId { get; set; }
        public Branch Branch { get; set; }

        public ICollection<MenuItem> Items { get; set; }
    }
}
