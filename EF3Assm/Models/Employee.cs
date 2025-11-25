using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace EF3Assm.Models
{
    internal class Employee
    {
        public int EmployeeId {  get; set; }

        public string?  Name { get; set; }

        public string? Gender {  get; set; }

        public string? Position { get; set; }


        public string? Address { get; set; }

        public string? Qualifications { get; set; }

        public DateTime? Birthday { get; set; }


        #region R(Airline,Employees)(Works)
        //navigyion
        [InverseProperty(nameof(Airline.Employees))]
        public Airline EmpAirline { get; set; }

        [ForeignKey(nameof(EmpAirline))]
        public int AirlineId { get; set; }

        #endregion

    }
}
