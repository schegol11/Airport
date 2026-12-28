using AirportApi.Models;
using AirportApi.Models.Data;
using AirportApi.Models.Dto;
using AirportApi.Models.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirportApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly UsersdbContext db;
        private readonly TicketService service;

        public TicketsController(UsersdbContext _db, TicketService _service)
        {
            db = _db;
            service = _service;
        }

        [HttpGet]
        public async Task<ActionResult> Get(string? flightNumber) => Ok(await db.Tickets
            .Where(t => flightNumber == null || t.FlightNumber == flightNumber)
            .Select(t => new { t.FlightNumber, t.Passport, t.PassportNavigation.Fio })
            .ToListAsync());

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> Sell([FromBody] TicketDto dto)
        {
            string? error = await service.CheckFlight(dto.FlightNumber);
            if (error != null) return BadRequest(new { message = error });
            if (!await db.Passengers.AnyAsync(p => p.Passport == dto.Passport))
                return NotFound(new { message = "Пассажир не найден" });
            if (await db.Tickets.FindAsync(dto.FlightNumber, dto.Passport) != null)
                return Conflict(new { message = "Билет уже куплен" });
            db.Tickets.Add(new Ticket { FlightNumber = dto.FlightNumber, Passport = dto.Passport });
            await db.SaveChangesAsync();
            return Ok(dto);
        }

        [Authorize]
        [HttpDelete]
        public async Task<ActionResult> Return(string flightNumber, string passport)
        {
            Ticket? ticket = await db.Tickets.FindAsync(flightNumber, passport);
            if (ticket == null) return NotFound();
            if (await db.Tickets.CountAsync(t => t.Passport == passport) == 1)
                return BadRequest(new { message = "Это единственный билет пассажира. Удалите пассажира" });
            db.Tickets.Remove(ticket);
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}
