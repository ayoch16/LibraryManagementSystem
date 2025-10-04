using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Configurations
{
    public class MemberConfig : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(m => m.Name)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(m => m.Email)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(m => m.PhoneNumber)
                   .HasMaxLength(11)
                   .IsRequired();

            builder.Property(m => m.Address)
                   .HasMaxLength(100);

            builder.Property(m => m.MembershipDate)
                   .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {
               
                t.HasCheckConstraint("CK_Member_Email", "Email LIKE '%@%.%'");
                t.HasCheckConstraint("CK_Member_Phone", "LEN(PhoneNumber) = 11");
            });
        }
    }

}
