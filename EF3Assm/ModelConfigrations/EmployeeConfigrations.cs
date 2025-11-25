using EF3Assm.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF3Assm.ModelConfigrations
{
    internal class EmployeeConfigrations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employee");
            builder.HasKey(e => e.EmployeeId);
            builder.Property(e => e.Name).HasMaxLength(100).IsRequired();
            builder.Property(e=>e.Address).HasMaxLength(150).IsRequired(false);
            builder.Property(e => e.Gender)
                   .HasMaxLength(10);

            builder.Property(e => e.Position)
                   .HasMaxLength(100);

           

            builder.Property(e => e.Qualifications)
                   .HasMaxLength(200);

            builder.Property(e => e.Birthday)
                   .HasColumnType("date");

        }
    }
}
