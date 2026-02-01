using OficiosLocales.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OficiosLocales.Domain.Entities
{
    public class Trade : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<Professional> Professionals { get; set; } = new List<Professional>();
    }
}
