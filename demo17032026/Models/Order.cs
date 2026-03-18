using System;
using System.Collections.Generic;

namespace demo17032026.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateTime? DateOrder { get; set; }

    public DateTime? DeleviryDate { get; set; }

    public int? Pickpoint { get; set; }

    public int? UserId { get; set; }

    public int? Code { get; set; }

    public int? Status { get; set; }

    public virtual Pickpoint? PickpointNavigation { get; set; }

    public virtual Status? StatusNavigation { get; set; }

    public virtual User? User { get; set; }
}
