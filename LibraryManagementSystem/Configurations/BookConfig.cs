using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Configurations
{
    public class BookConfig : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(b => b.Title)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(b => b.Price)
                   .HasColumnType("decimal(6,2)");

            builder.Property(b => b.PublicationYear)
                   .IsRequired();

            builder.Property(b => b.AvailableCopies)
                   .IsRequired();

            builder.Property(b => b.TotalCopies)
                   .IsRequired();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Book_PublicationYear", "PublicationYear >= 1950");
                t.HasCheckConstraint("CK_Book_Copies", "AvailableCopies <= TotalCopies");
            });
        }
    }
}
