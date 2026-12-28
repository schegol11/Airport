using System;
using System.Collections.Generic;

namespace AirportApi.Models;

public partial class Ticket
{
    public string FlightNumber { get; set; } = null!;

    public string Passport { get; set; } = null!;

    public virtual Flight FlightNumberNavigation { get; set; } = null!;

    public virtual Passenger PassportNavigation { get; set; } = null!;
}
