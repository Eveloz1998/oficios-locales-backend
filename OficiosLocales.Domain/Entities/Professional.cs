using OficiosLocales.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OficiosLocales.Domain.Entities
{
    public class Professional : BaseEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Specialty { get; set; }
        public int ExperienceYears { get; set; }
        public bool IsAvailable { get; set; }
        public bool Active { get; set; } = true;

        // Relación con City (Muchos a Uno)
        public int CityId { get; set; }
        public virtual City City { get; set; }

        // Relación Muchos a Muchos con Trades
        public virtual ICollection<Trade> Trades { get; set; } = new List<Trade>();
    }
}
