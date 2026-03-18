using System;
using System.Collections.Generic;

namespace demo17032026.Models;

public partial class Articul
{
    public int Id { get; set; }

    public string? ArticulName { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
