using System;
using System.Collections.Generic;

namespace AirportApi.Models;

public partial class Route
{
    public int Number { get; set; }

    public string DeparturePort { get; set; } = null!;

    public string ArrivalPort { get; set; } = null!;

    public decimal Price { get; set; }

    public int Duration { get; set; }

    public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();
}
