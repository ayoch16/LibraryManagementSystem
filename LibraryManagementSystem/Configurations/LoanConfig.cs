using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Configurations
{
    public class LoanConfig : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.Property(l => l.LoanDate)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(l => l.Status)
                   .IsRequired();

            builder.Property(l => l.DueDate)
                   .IsRequired(false);

            builder.Property(l => l.ReturnDate)
                   .IsRequired(false);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Loan_DueDate", "DueDate >= LoanDate");
            });
        }
    }
}
