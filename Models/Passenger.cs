using System;
using System.Collections.Generic;

namespace AirportApi.Models;

public partial class Passenger
{
    public string Passport { get; set; } = null!;

    public string Fio { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
