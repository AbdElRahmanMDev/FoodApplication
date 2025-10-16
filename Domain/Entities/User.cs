using Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class User : BaseEntity
{
    [Required, MaxLength(50)]
    public string Username { get; set; }

    [Required, MaxLength(100), EmailAddress]
    public string Email { get; set; }

    public string Country { get; set; }


    public string PhoneNumber { get; set; }

    public UserStatus Status { get; set; } = UserStatus.Pending;

    [Required]
    public string Password { get; set; }

    public Guid RoleId { get; set; }
    public Role Role { get; set; }

    public ICollection<Recipe> Recipes { get; set; }
}
