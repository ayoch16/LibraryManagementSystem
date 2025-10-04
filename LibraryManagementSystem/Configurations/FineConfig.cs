using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Configurations
{
    public class FineConfig : IEntityTypeConfiguration<Fine>
    {
        public void Configure(EntityTypeBuilder<Fine> builder)
        {
            builder.Property(f => f.Amount)
                   .HasColumnType("decimal(6,2)")
                   .IsRequired();

            builder.Property(f => f.IssuedDate)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(f => f.Status)
                   .IsRequired();

            builder.Property(f => f.PaidDate)
                   .IsRequired(false);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Fine_Amount", "Amount >= 0");
            });
        }
    }
}
