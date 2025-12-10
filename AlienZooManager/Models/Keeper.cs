using System;
using System.Collections.Generic;

namespace AlienZooManager.Models;

public partial class Keeper
{
    public int KeeperId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly? HireDate { get; set; }

    public string? ExpertiseLevel { get; set; }

    public virtual ICollection<Animal> Animals { get; set; } = new List<Animal>();

    public override string ToString()
    {
        return Name;
    }
}
