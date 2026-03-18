using System;
using System.Collections.Generic;

namespace demo17032026.Models;

public partial class Pickpoint
{
    public int Id { get; set; }

    public int? Index { get; set; }

    public string? City { get; set; }

    public string? Street { get; set; }

    public int? Home { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
