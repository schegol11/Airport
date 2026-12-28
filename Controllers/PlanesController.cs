using AirportApi.Models;
using AirportApi.Models.Abstractions;
using AirportApi.Models.Data;
using AirportApi.Models.Dto;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace AirportApi.Controllers
{
    public class PlanesController : BaseController<Plane, PlaneDto, string>
    {
        private readonly UsersdbContext db;

        public PlanesController(ICommonService<Plane, string> s, IMemoryCache c, UsersdbContext _db) : base(s, c)
        {
            db = _db;
        }

        protected override string GetKey(PlaneDto d) => d.Number;

        protected override PlaneDto ToDto(Plane p) => new()
        {
            Number = p.Number, Model = p.Model, MadeDate = p.MadeDate,
            ServiceLife = p.ServiceLife, Ready = p.Ready, CommanderId = p.CommanderId
        };

        protected override Plane ToModel(PlaneDto d) => new()
        {
            Number = d.Number, Model = d.Model, MadeDate = d.MadeDate,
            ServiceLife = d.ServiceLife, Ready = d.Ready, CommanderId = d.CommanderId
        };

        protected override async Task<string?> Validate(PlaneDto d, bool isNew)
        {
            if (d.MadeDate > DateOnly.FromDateTime(DateTime.Today)) return "Дата изготовления в будущем";
            if (!await db.Commanders.AnyAsync(c => c.Id == d.CommanderId)) return "Командир не найден";
            if (await db.Planes.AnyAsync(p => p.CommanderId == d.CommanderId && p.Number != d.Number))
                return "Командир уже закреплён за другим самолётом";
            return null;
        }
    }
}
