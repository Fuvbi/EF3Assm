using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF3Assm.Models
{
    internal class Airline
    {
        public int AirlineId { get; set; }

        public string? AirlineName { get; set; }

        public string? ContactPerson { get; set; }

        public string? Phones { get; set; }


        public string? AirlineAddress { get; set; }


        //works
        [InverseProperty(nameof(Employee.EmpAirline))]
        public ICollection<Employee> Employees { get; set; }
        //===================================================
        //Record
        [InverseProperty("TAirline")]
        public ICollection<Transactions> Transactions { get; set; } = new List<Transactions>();
        //====================================================
        //own
        [InverseProperty(nameof(AirCraft.CrAirline))]
        public ICollection<AirCraft> Aircrafts { get; set; }


    }



}
