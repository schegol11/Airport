using System;
using System.Collections.Generic;

namespace AirportApi.Models;

public partial class Plane
{
    public string Number { get; set; } = null!;

    public string Model { get; set; } = null!;

    public DateOnly MadeDate { get; set; }

    public int ServiceLife { get; set; }

    public bool Ready { get; set; }

    public string CommanderId { get; set; } = null!;

    public virtual Commander Commander { get; set; } = null!;

    public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();
}
