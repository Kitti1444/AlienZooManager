using System;
using System.Collections.Generic;

namespace AlienZooManager.Models;

public partial class FoodStock
{
    public int StockId { get; set; }

    public int HabitatId { get; set; }

    public string? FoodName { get; set; }

    public double? QuantityKg { get; set; }

    public DateTime? LastRestocked { get; set; }

    public virtual Habitat Habitat { get; set; } = null!;
}
