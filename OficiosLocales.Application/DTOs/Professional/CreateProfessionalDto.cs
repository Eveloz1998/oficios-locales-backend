using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OficiosLocales.Application.DTOs.Professional
{
    public class CreateProfessionalDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Specialty { get; set; }
        public int ExperienceYears { get; set; }
        public bool IsAvailable { get; set; }

        public int CityId { get; set; }
        public List<int> TradeIds { get; set; } = new List<int>();
    }
}
