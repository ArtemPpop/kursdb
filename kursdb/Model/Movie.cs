using System;
using System.Collections.Generic;

namespace kursdb.Model;

public partial class Movie
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int ReleaseYear { get; set; }

    public int? DirectorId { get; set; }

    public decimal PricePerDay { get; set; }

    public virtual Director? Director { get; set; }

    public virtual ICollection<Rental> Rentals { get; set; } = new List<Rental>();

    public virtual ICollection<Actor> Actors { get; set; } = new List<Actor>();
}
