using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kursdb.Model
{
    public class MovieDirectorDto
    {
        public string Title { get; set; } = null!;
        public int ReleaseYear { get; set; }
        public string Director { get; set; } = null!;
    }
}
