using System;
using System.Collections.Generic;

namespace AlienZooManager.Models;

public partial class Species
{
    public int SpeciesId { get; set; }

    public string Name { get; set; } = null!;

    public string? OriginPlanet { get; set; }

    public int? DangerLevel { get; set; }

    public virtual ICollection<Animal> Animals { get; set; } = new List<Animal>();

    public override string ToString()
    {
        return Name; // Vagy amilyen néven a mező van az adatbázisban
    }
}


