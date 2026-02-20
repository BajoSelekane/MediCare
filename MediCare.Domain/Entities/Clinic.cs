using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediCare.Domain.Entities
{
    public class Clinic :BaseEntity
    {
        public String? ClinicName { get; set; }
        public int RegionId { get; set; }
    }
}
