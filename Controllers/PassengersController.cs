using AirportApi.Models;
using AirportApi.Models.Abstractions;
using AirportApi.Models.Data;
using AirportApi.Models.Dto;
using AirportApi.Models.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace AirportApi.Controllers
{
    public class PassengersController : BaseController<Passenger, PassengerDto, string>
    {
        private readonly UsersdbContext db;
        private readonly TicketService tickets;

        public PassengersController(ICommonService<Passenger, string> s, IMemoryCache c,
            UsersdbContext _db, TicketService _tickets) : base(s, c)
        {
            db = _db;
            tickets = _tickets;
        }

        protected override string GetKey(PassengerDto d) => d.Passport;

        protected override PassengerDto ToDto(Passenger p) => new()
        {
            Passport = p.Passport, Fio = p.Fio, Address = p.Address, Phone = p.Phone
        };

        protected override Passenger ToModel(PassengerDto d) => new()
        {
            Passport = d.Passport, Fio = d.Fio, Address = d.Address, Phone = d.Phone
        };

        protected override Task<string?> Validate(PassengerDto d, bool isNew) =>
            isNew ? tickets.CheckFlight(d.FlightNumber) : Task.FromResult<string?>(null);

        [Authorize]
        [HttpPost]
        public override async Task<ActionResult<PassengerDto>> Create([FromBody] PassengerDto dto)
        {
            if (await db.Passengers.AnyAsync(p => p.Passport == dto.Passport))
                return Conflict(new { message = "Пассажир уже есть" });
            string? error = await Validate(dto, true);
            if (error != null) return BadRequest(new { message = error });
            Passenger passenger = ToModel(dto);
            passenger.Tickets.Add(new Ticket { FlightNumber = dto.FlightNumber!, Passport = dto.Passport });
            await service.Create(passenger);
            return CreatedAtAction(nameof(GetById), new { id = dto.Passport }, dto);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public override async Task<ActionResult> Delete(string id)
        {
            db.Tickets.RemoveRange(db.Tickets.Where(t => t.Passport == id));
            return await base.Delete(id);
        }
    }
}
