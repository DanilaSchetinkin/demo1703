using System;
using System.Collections.Generic;

namespace demo17032026.Models;

public partial class Status
{
    public int Id { get; set; }

    public string? Statusname { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
