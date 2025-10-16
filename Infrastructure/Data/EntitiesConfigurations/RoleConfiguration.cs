using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.EntitiesConfigurations
{
    internal class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            // Seed static roles with FIXED GUIDs to prevent re-seeding on every migration
            builder.HasData(
                new Role
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Admin",
                    Description = "Full control over the system",
                    CreatedAt = new DateTime(2025, 01, 01),
                    IsDeleted = false
                },
                new Role
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "RestaurantOwner",
                    Description = "Manages restaurant data",
                    CreatedAt = new DateTime(2025, 01, 01),
                    IsDeleted = false
                },
                new Role
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Customer",
                    Description = "Can order food and leave reviews",
                    CreatedAt = new DateTime(2025, 01, 01),
                    IsDeleted = false
                },
                new Role
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Name = "Driver",
                    Description = "Delivers customer orders",
                    CreatedAt = new DateTime(2025, 01, 01),
                    IsDeleted = false
                },
                new Role
                {
                    Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    Name = "Staff",
                    Description = "Works in restaurant branch",
                    CreatedAt = new DateTime(2025, 01, 01),
                    IsDeleted = false
                }
            );
        }
    }
}
