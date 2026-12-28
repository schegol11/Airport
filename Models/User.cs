using System;
using System.Collections.Generic;

namespace AirportApi.Models;

public partial class User
{
    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;
}
