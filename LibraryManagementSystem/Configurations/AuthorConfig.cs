using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Configurations
{
    public class AuthorConfig : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.Property(a => a.FirstName)
                   .HasMaxLength(20)
                   .IsRequired();

            builder.Property(a => a.LastName)
                   .HasMaxLength(20)
                   .IsRequired();

            builder.Property(a => a.DateOfBirth)
                   .IsRequired();
        }
    }
}
