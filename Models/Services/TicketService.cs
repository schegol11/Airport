using AirportApi.Models.Data;

namespace AirportApi.Models.Services
{
    public class TicketService
    {
        private readonly UsersdbContext db;

        public TicketService(UsersdbContext _db)
        {
            db = _db;
        }

        public async Task<string?> CheckFlight(string? flightNumber)
        {
            Flight? flight = await db.Flights.FindAsync(flightNumber ?? "");
            if (flight == null) return "Рейс не найден";
            if (flight.Cancelled) return "Рейс отменён";
            if (flight.Departure < DateTime.Now) return "Рейс уже вылетел";
            Plane? plane = await db.Planes.FindAsync(flight.PlaneNumber);
            if (plane == null || !plane.Ready) return "Самолёт не готов к вылету";
            return null;
        }
    }
}
