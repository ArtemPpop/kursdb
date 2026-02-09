using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kursdb.Model
{
    public class AvailableMovieDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int ReleaseYear { get; set; }
        public decimal PricePerDay { get; set; }
        public string? DirectorName { get; set; }
    }
}
