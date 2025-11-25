using EF3Assm.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace EF3Assm.ModelConfigrations
{
    internal class TransactionConfigrations : IEntityTypeConfiguration<Transactions>
    {
        public void Configure(EntityTypeBuilder<Transactions> builder)
        {
            builder.ToTable("Transactions");

            // المفتاح الأساسي
            builder.HasKey(t => t.TransactionId);

            // الخصائص
            builder.Property(t => t.Description)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(t => t.Date)
                   .HasColumnType("date")   // يخزن التاريخ فقط بدون الوقت
                   .IsRequired();

            builder.Property(t => t.Amount)
                   .HasColumnType("decimal(18,2)") // دقة عالية للمبالغ المالية
                   .IsRequired();





        }
    }
}
