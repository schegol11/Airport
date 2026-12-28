using System;
using System.Collections.Generic;

namespace AirportApi.Models;

public partial class Flight
{
    public string Number { get; set; } = null!;

    public int RouteNumber { get; set; }

    public string PlaneNumber { get; set; } = null!;

    public DateTime Departure { get; set; }

    public bool Cancelled { get; set; }

    public string? CancelReason { get; set; }

    public virtual Plane PlaneNumberNavigation { get; set; } = null!;

    public virtual Route RouteNumberNavigation { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
