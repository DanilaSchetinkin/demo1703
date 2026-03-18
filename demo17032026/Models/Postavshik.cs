using System;
using System.Collections.Generic;

namespace demo17032026.Models;

public partial class Postavshik
{
    public int Id { get; set; }

    public string? PostavshikName { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
