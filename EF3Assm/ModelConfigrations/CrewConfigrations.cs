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
    internal class CrewConfigrations : IEntityTypeConfiguration<Crew>
    {
        public void Configure(EntityTypeBuilder<Crew> builder)
        {

            builder.ToTable("Crews");

            builder.HasKey(c => c.CrewId);

            builder.Property(c => c.Maj_Pilot)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(c => c.Assis_Pilot)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(c => c.Host1)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(c => c.Host2)
                   .HasMaxLength(100)
                   .IsRequired(false);





        }
    }
}
