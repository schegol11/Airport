using AirportApi.Models.Abstractions;
using AirportApi.Models.Dto;
using Microsoft.Extensions.Caching.Memory;
using Route = AirportApi.Models.Route;

namespace AirportApi.Controllers
{
    public class RoutesController : BaseController<Route, RouteDto, int>
    {
        public RoutesController(ICommonService<Route, int> s, IMemoryCache c) : base(s, c) { }

        protected override int GetKey(RouteDto d) => d.Number;

        protected override RouteDto ToDto(Route r) => new()
        {
            Number = r.Number, DeparturePort = r.DeparturePort, ArrivalPort = r.ArrivalPort,
            Price = r.Price, Duration = r.Duration
        };

        protected override Route ToModel(RouteDto d) => new()
        {
            Number = d.Number, DeparturePort = d.DeparturePort, ArrivalPort = d.ArrivalPort,
            Price = d.Price, Duration = d.Duration
        };
    }
}
