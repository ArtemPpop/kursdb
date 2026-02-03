using System;
using System.Collections.Generic;

namespace kursdb.Model;

public partial class Director
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
