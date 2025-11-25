using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF3Assm.Models
{
    internal class AirCraft
    {
        public int AirCraftId { get; set; }        // Primary Key

        public string? Model { get; set; } // موديل الطائرة

        public int Capacity { get; set; }  // السعة (عدد الركاب)

        [InverseProperty(nameof(Airline.Aircrafts))]
        public Airline CrAirline { get; set; }

        [ForeignKey(nameof(CrAirline))]
        public int AirlineId {  get; set; }


        //==============================

        public Crew Crew { get; set; }

        //==============================
        [InverseProperty("AirCraft")]
        public ICollection<AirCraftRoute> AirCraftRoute {  get; set; }=new HashSet<AirCraftRoute>();

    }

}
