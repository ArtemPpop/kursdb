using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kursdb.Model
{
    public class MoviePriceDto
    {
        public string Title { get; set; } = null!;
        public decimal PricePerDay { get; set; } 
    }
}
