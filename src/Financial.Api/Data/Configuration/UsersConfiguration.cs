using Financial.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Financial.Api.Data.Configuration;

public class UsersConfiguration : IEntityTypeConfiguration<Users>
{
    public void Configure(EntityTypeBuilder<Users> builder)
    {
        builder.ToTable("users");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").HasColumnOrder(0).IsRequired();
        builder.Property(p => p.Name).HasColumnName("name").HasColumnOrder(1).HasMaxLength(255).IsRequired();
        builder.Property(p => p.Email).HasColumnName("email").HasColumnOrder(2).HasMaxLength(255).IsRequired();
        builder.Property(p => p.Password).HasColumnName("password").HasColumnOrder(3).HasMaxLength(255).IsRequired();
        builder.Property(p => p.CreatedAt).HasColumnName("created_at").HasColumnOrder(4).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
    }
}