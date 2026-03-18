using System;
using System.Collections.Generic;

namespace demo17032026.Models;

public partial class Orderarticul
{
    public int? Order { get; set; }

    public int? Articul { get; set; }

    public virtual Articul? ArticulNavigation { get; set; }

    public virtual Order? OrderNavigation { get; set; }
}
