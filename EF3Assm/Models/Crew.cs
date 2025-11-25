using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF3Assm.Models
{
    internal class Crew
    {
        public int CrewId { get; set; }            

        public string? Maj_Pilot { get; set; }    // الطيار الأساسي
        public string? Assis_Pilot { get; set; }  // مساعد الطيار
        public string? Host1 { get; set; }        // المضيف الأول
        public string? Host2 { get; set; }        // المضيف الثاني

        public AirCraft CrewAirCraft { get; set; }
        public int AirCraftId {  get; set; }

    }

}
