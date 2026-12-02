using Financial.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Financial.Api.Data.Configuration;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").HasColumnOrder(0).IsRequired();
        builder.Property(p => p.UserId).HasColumnName("user_id").HasColumnOrder(1).IsRequired();
        builder.Property(p => p.Name).HasColumnName("name").HasColumnOrder(2).HasMaxLength(120).IsRequired();
        builder.Property(p => p.Type).HasColumnName("type").HasColumnOrder(3).HasMaxLength(40).IsRequired();
        builder.Property(p => p.InitialBalance).HasColumnName("initial_balance").HasColumnOrder(4).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
        builder.Property(p => p.Institution).HasColumnName("institution").HasColumnOrder(5).HasMaxLength(100).IsRequired();
        builder.Property(p => p.IsActive).HasColumnName("is_active").HasColumnOrder(6).HasDefaultValue(true).IsRequired();
        builder.Property(p => p.CreatedAt).HasColumnName("created_at").HasColumnOrder(7).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        
        builder.HasOne(p => p.User).WithMany(u => u.Accounts).HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => new { p.UserId, p.Name });
    }
}