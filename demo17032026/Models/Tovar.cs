using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace demo17032026.Models;

public partial class Tovar
{
    public int Id { get; set; }

    public int? TovarName { get; set; }

    public int? Postavshik { get; set; }

    public int? ProizvoditelName { get; set; }

    public int? CategoryName { get; set; }

    public int? Articul { get; set; }

    public string? Ed { get; set; }

    public decimal? Cost { get; set; }

    public int? Sale { get; set; }

    public int? Sklad { get; set; }

    public string? Description { get; set; }

    public string? Image { get; set; }

    public bool isVisible => StaticInfo.isAdmin;

    public Bitmap? ImagePath {
        get
        {
            return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/" + Image);
        }
    }

    public virtual Articul? ArticulNavigation { get; set; }

    public virtual Category? CategoryNameNavigation { get; set; }

    public virtual Postavshik? PostavshikNavigation { get; set; }

    public virtual Proizvoditel? ProizvoditelNameNavigation { get; set; }

    public virtual Tovarname? TovarNameNavigation { get; set; }
}
