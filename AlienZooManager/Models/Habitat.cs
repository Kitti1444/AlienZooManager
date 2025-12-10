using System;
using System.Collections.Generic;

namespace AlienZooManager.Models;

public partial class Habitat
{
    public int HabitatId { get; set; }

    public string Name { get; set; } = null!;

    public string? ClimateType { get; set; }

    public bool? IsDangerous { get; set; }

    public virtual ICollection<Animal> Animals { get; set; } = new List<Animal>();

    public virtual ICollection<FoodStock> FoodStocks { get; set; } = new List<FoodStock>();

    public override string ToString()
    {
        return Name;
    }
}
