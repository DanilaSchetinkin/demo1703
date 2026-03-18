using System;
using System.Collections.Generic;

namespace demo17032026.Models;

public partial class Proizvoditel
{
    public int Id { get; set; }

    public string? ProizvoditelName { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
