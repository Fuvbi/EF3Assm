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
    internal class RouteConfigrations : IEntityTypeConfiguration<Route>
    {
        public void Configure(EntityTypeBuilder<Route> builder)
        {

            builder.ToTable("Route");
            builder.HasKey(e=>e.RouteId);
            builder.Property(d => d.Distance).HasPrecision(18, 2);
            builder.Property(e => e.Origin).HasMaxLength(150).HasColumnType("varchar");
            builder.Property(e => e.Classification).IsRequired().HasDefaultValue("Local");
            builder.Property(e=>e.Destination).IsRequired(false);

        }
    }
}
