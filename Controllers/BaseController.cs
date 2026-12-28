using AirportApi.Models.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace AirportApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseController<T, TDto, K> : ControllerBase
        where T : class, new() where TDto : class where K : notnull
    {
        protected readonly ICommonService<T, K> service;
        private readonly IMemoryCache cache;

        protected BaseController(ICommonService<T, K> _service, IMemoryCache _cache)
        {
            service = _service;
            cache = _cache;
        }

        protected abstract TDto ToDto(T entity);
        protected abstract T ToModel(TDto dto);
        protected abstract K GetKey(TDto dto);

        protected virtual Task<string?> Validate(TDto dto, bool isNew) => Task.FromResult<string?>(null);

        private static string CacheKey(K id) => $"{typeof(T).Name}:{id}";

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TDto>>> GetPage(int? page) =>
            Ok((await service.GetPage(page)).Select(ToDto));

        [HttpGet("{id}")]
        public async Task<ActionResult<TDto>> GetById(K id)
        {
            if (!cache.TryGetValue(CacheKey(id), out TDto? dto))
            {
                T? entity = await service.Get(id);
                if (entity == null) return NotFound(new { message = "Не найдено" });
                dto = ToDto(entity);
                cache.Set(CacheKey(id), dto, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(5),
                    Size = 1
                });
            }
            return Ok(dto);
        }

        [Authorize]
        [HttpPost]
        public virtual async Task<ActionResult<TDto>> Create([FromBody] TDto dto)
        {
            if (await service.Get(GetKey(dto)) != null)
                return Conflict(new { message = "Запись с таким ключом уже есть" });
            string? error = await Validate(dto, true);
            if (error != null) return BadRequest(new { message = error });
            await service.Create(ToModel(dto));
            return CreatedAtAction(nameof(GetById), new { id = GetKey(dto) }, dto);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<TDto>> Update(K id, [FromBody] TDto dto)
        {
            if (!EqualityComparer<K>.Default.Equals(GetKey(dto), id))
                return BadRequest(new { message = "Ключ в адресе и в теле не совпадает" });
            string? error = await Validate(dto, false);
            if (error != null) return BadRequest(new { message = error });
            if (!await service.Update(id, ToModel(dto))) return NotFound();
            cache.Remove(CacheKey(id));
            return Ok(dto);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public virtual async Task<ActionResult> Delete(K id)
        {
            if (!await service.Delete(id)) return NotFound();
            cache.Remove(CacheKey(id));
            return NoContent();
        }
    }
}
