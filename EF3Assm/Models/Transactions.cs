using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF3Assm.Models
{
    internal class Transactions
    {
        public int TransactionId { get; set; }               // Primary Key

        public string? Description { get; set; }  // وصف العمليs

        public DateTime Date { get; set; }        // تاريخ العملية

        public decimal Amount { get; set; }       // المبلغ

        [InverseProperty(nameof(Airline.Transactions))]
        public Airline? TAirline { get; set; }

        [ForeignKey(nameof(TAirline))]
        public int? AirlineId { get; set; }
    }

}
