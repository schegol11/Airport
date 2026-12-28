using System.ComponentModel.DataAnnotations;

namespace AirportApi.Models.Dto;


public class RouteDto
{
    [Range(1, int.MaxValue)] public int Number { get; set; }
    [Required, StringLength(100)] public string DeparturePort { get; set; } = "";
    [Required, StringLength(100)] public string ArrivalPort { get; set; } = "";
    [Range(1, 99999999)] public decimal Price { get; set; }
    [Range(1, 10000)] public int Duration { get; set; }
}

public class PlaneDto
{
    [Required, StringLength(10)] public string Number { get; set; } = "";
    [Required, StringLength(50)] public string Model { get; set; } = "";
    public DateOnly MadeDate { get; set; }
    [Range(0, 100)] public int ServiceLife { get; set; }
    public bool Ready { get; set; }
    [Required, StringLength(10)] public string CommanderId { get; set; } = "";
}

public class CommanderDto
{
    [Required, StringLength(10)] public string Id { get; set; } = "";
    [Required, StringLength(150)] public string Fio { get; set; } = "";
    [Required, StringLength(200)] public string Address { get; set; } = "";
    [Required, StringLength(30)] public string Phone { get; set; } = "";
    [Range(0, 100000)] public int Hours { get; set; }
}

public class FlightDto
{
    [Required, StringLength(10)] public string Number { get; set; } = "";
    public int RouteNumber { get; set; }
    [Required, StringLength(10)] public string PlaneNumber { get; set; } = "";
    public DateTime Departure { get; set; }
    public bool Cancelled { get; set; }
    [StringLength(200)] public string? CancelReason { get; set; }
}

public class PassengerDto
{
    [Required, StringLength(20)] public string Passport { get; set; } = "";
    [Required, StringLength(150)] public string Fio { get; set; } = "";
    [Required, StringLength(200)] public string Address { get; set; } = "";
    [Required, StringLength(30)] public string Phone { get; set; } = "";
    public string? FlightNumber { get; set; }
}

public class TicketDto
{
    [Required] public string FlightNumber { get; set; } = "";
    [Required] public string Passport { get; set; } = "";
}

public class UserDto
{
    [Required, StringLength(50, MinimumLength = 3)] public string Login { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";
}
