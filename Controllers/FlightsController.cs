using AirportApi.Models;
using AirportApi.Models.Abstractions;
using AirportApi.Models.Data;
using AirportApi.Models.Dto;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace AirportApi.Controllers
{
    public class FlightsController : BaseController<Flight, FlightDto, string>
    {
        private readonly UsersdbContext db;

        public FlightsController(ICommonService<Flight, string> s, IMemoryCache c, UsersdbContext _db) : base(s, c)
        {
            db = _db;
        }

        protected override string GetKey(FlightDto d) => d.Number;

        protected override FlightDto ToDto(Flight f) => new()
        {
            Number = f.Number, RouteNumber = f.RouteNumber, PlaneNumber = f.PlaneNumber,
            Departure = f.Departure, Cancelled = f.Cancelled, CancelReason = f.CancelReason
        };

        protected override Flight ToModel(FlightDto d) => new()
        {
            Number = d.Number, RouteNumber = d.RouteNumber, PlaneNumber = d.PlaneNumber,
            Departure = DateTime.SpecifyKind(d.Departure, DateTimeKind.Unspecified),
            Cancelled = d.Cancelled, CancelReason = d.CancelReason
        };

        protected override async Task<string?> Validate(FlightDto d, bool isNew)
        {
            if (!await db.Routes.AnyAsync(r => r.Number == d.RouteNumber)) return "Маршрут не найден";
            Plane? plane = await db.Planes.AsNoTracking().FirstOrDefaultAsync(p => p.Number == d.PlaneNumber);
            if (plane == null) return "Самолёт не найден";
            if (isNew && d.Departure < DateTime.Now) return "Дата вылета в прошлом";
            bool assigned = isNew || !await db.Flights.AnyAsync(
                f => f.Number == d.Number && f.PlaneNumber == d.PlaneNumber);
            if (assigned && !d.Cancelled && !plane.Ready) return "Самолёт не готов к вылету";
            return null;
        }
    }
}
