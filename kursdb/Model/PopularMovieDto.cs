using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kursdb.Model
{
     public class PopularMovieDto
    {
        public string Title { get; set; } = null!;
        public int RentCount { get; set; }
    }
}
