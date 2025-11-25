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
    internal class AircraftConfigrations : IEntityTypeConfiguration<AirCraft>
    {
        public void Configure(EntityTypeBuilder<AirCraft> builder)
        {

            // اسم الجدول
            builder.ToTable("AirCrafts");

            // المفتاح الأساسي
            builder.HasKey(a => a.AirCraftId);

            // خصائص الطائرة
            builder.Property(a => a.Model)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(a => a.Capacity)
                   .IsRequired();




        }
    }
}
