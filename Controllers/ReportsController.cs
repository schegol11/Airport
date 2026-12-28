using AirportApi.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirportApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly UsersdbContext db;

        public ReportsController(UsersdbContext _db)
        {
            db = _db;
        }

        [HttpGet("routes")]
        public async Task<ActionResult> Routes()
        {
            var now = DateTime.Now;
            var data = await db.Routes.Include(r => r.Flights).ThenInclude(f => f.Tickets)
                .OrderBy(r => r.Number).ToListAsync();
            return Ok(data.Select(r =>
            {
                int passengers = r.Flights.Where(f => !f.Cancelled).Sum(f => f.Tickets.Count);
                return new
                {
                    r.Number, r.DeparturePort, r.ArrivalPort, r.Price, r.Duration,
                    Done = r.Flights.Count(f => !f.Cancelled && f.Departure < now),
                    Passengers = passengers,
                    Revenue = passengers * r.Price
                };
            }));
        }

        [HttpGet("flights")]
        public async Task<ActionResult> Flights()
        {
            var now = DateTime.Now;
            return Ok(await db.Flights.OrderBy(f => f.Departure).Select(f => new
            {
                f.Number,
                Route = f.RouteNumberNavigation.DeparturePort + " - " + f.RouteNumberNavigation.ArrivalPort,
                f.Departure,
                f.PlaneNumber,
                f.PlaneNumberNavigation.Model,
                Commander = f.PlaneNumberNavigation.Commander.Fio,
                Status = f.Cancelled ? "отменён" : f.Departure < now ? "выполнен" : "запланирован",
                Passengers = f.Tickets.Count
            }).ToListAsync());
        }

        [HttpGet("planes")]
        public async Task<ActionResult> Planes()
        {
            var now = DateTime.Now;
            var data = await db.Planes.Include(p => p.Flights).ThenInclude(f => f.RouteNumberNavigation)
                .OrderBy(p => p.Number).ToListAsync();
            return Ok(data.Select(p =>
            {
                var done = p.Flights.Where(f => !f.Cancelled && f.Departure < now).ToList();
                return new
                {
                    p.Number, p.Model, p.MadeDate, p.ServiceLife, p.Ready,
                    Done = done.Count,
                    Minutes = done.Sum(f => f.RouteNumberNavigation.Duration),
                    Repair = p.MadeDate.AddYears(p.ServiceLife - 1) <= DateOnly.FromDateTime(now)
                };
            }));
        }

        [HttpGet("commanders")]
        public async Task<ActionResult> Commanders()
        {
            var now = DateTime.Now;
            return Ok(await db.Commanders.OrderBy(c => c.Id).Select(c => new
            {
                c.Fio,
                c.Hours,
                Plane = c.Plane == null ? null : c.Plane.Number,
                Done = c.Plane == null ? 0
                    : c.Plane.Flights.Count(f => !f.Cancelled && f.Departure < now)
            }).ToListAsync());
        }

        [HttpGet("cancelled")]
        public async Task<ActionResult> Cancelled() => Ok(await db.Flights
            .Where(f => f.Cancelled)
            .Select(f => new
            {
                f.Number,
                f.Departure,
                f.CancelReason,
                Loss = f.Tickets.Count * f.RouteNumberNavigation.Price
            }).ToListAsync());
    }
}
