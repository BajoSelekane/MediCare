using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediCare.Domain.Entities
{
    public class Reports : BaseEntity
    {
        public Guid ClinicId { get; set; }
        public Clinic? Clinics { get; set; }
        public string? ClinicName { get; set; }
    }
}
