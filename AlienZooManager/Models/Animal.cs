using System;
using System.Collections.Generic;

namespace AlienZooManager.Models;

public partial class Animal
{
    public int AnimalId { get; set; }

    public string? Name { get; set; }

    public int SpeciesId { get; set; }

    public int HabitatId { get; set; }

    public int? KeeperId { get; set; }

    public DateTime? ArrivalDate { get; set; }

    public virtual Habitat Habitat { get; set; } = null!;

    public virtual Keeper? Keeper { get; set; }

    public virtual Species Species { get; set; } = null!;
}
