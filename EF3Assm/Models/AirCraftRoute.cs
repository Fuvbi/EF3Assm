using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF3Assm.Models
{

    internal class AirCraftRoute
    {

        [ForeignKey(nameof(AirCraft))]
        public int AirCraftId { get; set; }

        [InverseProperty(nameof(AirCraft.AirCraftRoute))]       
        public AirCraft AirCraft { get; set; }

        [ForeignKey(nameof(Route))]
        public int RouteId { get; set; }
        [InverseProperty(nameof(Route.AirCraftRoute))]
        public Route Route { get; set; }

        public decimal Price { get; set; }
        public int Num_of_Passengers { get; set; }

        public DateTime Departure { get; set; }
        public DateTime Arrival { get; set; }
        public TimeSpan Duration { get; set; }
    }
}
