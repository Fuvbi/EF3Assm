using EF3Assm.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF3Assm.ModelConfigrations
{
    internal class AirlineConfigrations : IEntityTypeConfiguration<Airline>
    {
        public void Configure(EntityTypeBuilder<Airline> builder)
        {
            // اسم الجدول في قاعدة البيانات
            builder.ToTable("Airlines");

            // المفتاح الأساسي
            builder.HasKey(a => a.AirlineId);

            builder.Property(a => a.AirlineName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(a => a.ContactPerson)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(a => a.Phones)
                   .HasMaxLength(50)
                   .IsRequired(false);

            builder.Property(a => a.AirlineAddress)
                   .HasMaxLength(150)
                   .IsRequired(false);
        }
    }
}
