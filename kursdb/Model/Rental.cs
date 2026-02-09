using System;
using System.Collections.Generic;

namespace kursdb.Model;

public partial class Rental
{
    public int Id { get; set; }

    public int? ClientId { get; set; } = null!;

    public int? MovieId { get; set; } = null!;

    public DateOnly RentalDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public bool? IsReturned { get; set; }

    public virtual Client? Client { get; set; }

    public virtual Movie? Movie { get; set; }
}
