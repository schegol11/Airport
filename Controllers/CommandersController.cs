using AirportApi.Models;
using AirportApi.Models.Abstractions;
using AirportApi.Models.Dto;
using Microsoft.Extensions.Caching.Memory;

namespace AirportApi.Controllers
{
    public class CommandersController : BaseController<Commander, CommanderDto, string>
    {
        public CommandersController(ICommonService<Commander, string> s, IMemoryCache c) : base(s, c) { }

        protected override string GetKey(CommanderDto d) => d.Id;

        protected override CommanderDto ToDto(Commander x) => new()
        {
            Id = x.Id, Fio = x.Fio, Address = x.Address, Phone = x.Phone, Hours = x.Hours
        };

        protected override Commander ToModel(CommanderDto d) => new()
        {
            Id = d.Id, Fio = d.Fio, Address = d.Address, Phone = d.Phone, Hours = d.Hours
        };
    }
}
