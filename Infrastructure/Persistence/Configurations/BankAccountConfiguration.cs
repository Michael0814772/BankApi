using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class BankAccountConfiguration
    : IEntityTypeConfiguration<BankAccount>
{
    public void Configure(EntityTypeBuilder<BankAccount> entity)
    {
        entity.ToTable("bank_accounts");

        entity.HasKey(e => e.Id);

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Owner).HasColumnName("owner");
        entity.Property(e => e.Balance)
              .HasColumnName("balance")
              .HasColumnType("numeric(15,2)");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");

        entity.Property(b => b.CreatedAt)
               .HasColumnName("created_at")
               .HasColumnType("timestamptz")
               .HasDefaultValueSql("NOW()")
               .ValueGeneratedOnAdd();
    }
}
