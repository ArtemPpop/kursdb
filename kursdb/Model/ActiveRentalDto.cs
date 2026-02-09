using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kursdb.Model
{
    public class ActiveRentalDto
    {
        public int RentalId { get; set; }
        public string ClientName { get; set; } = null!;
        public string MovieTitle { get; set; } = null!;
        public DateOnly RentalDate { get; set; }
    }
}
