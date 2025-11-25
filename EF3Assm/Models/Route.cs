using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF3Assm.Models
{
    internal class Route
    {
        public int RouteId { get; set; }               // Primary Key

        public string? Origin { get; set; }       // نقطة الإنطلاق

        public string? Destination { get; set; }  // نقطة الوصول

        public double Distance { get; set; }      // المسافة بالكيلومترات أو الأميال

        public string? Classification { get; set; }

        [InverseProperty("Route")]
        public ICollection<AirCraftRoute> AirCraftRoute { get; set; } = new HashSet<AirCraftRoute>();

    }

}
