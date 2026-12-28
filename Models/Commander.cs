using System;
using System.Collections.Generic;

namespace AirportApi.Models;

public partial class Commander
{
    public string Id { get; set; } = null!;

    public string Fio { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public int Hours { get; set; }

    public virtual Plane? Plane { get; set; }
}
