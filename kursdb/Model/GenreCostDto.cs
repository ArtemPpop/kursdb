using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kursdb.Model
{
    public class GenreCostDto
    {
        public string Genre { get; set; } = null!;
        public decimal TotalCost { get; set; }
    }
}
