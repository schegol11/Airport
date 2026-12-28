using AirportApi.Models.Abstractions;
using AirportApi.Models.Data;
using Microsoft.EntityFrameworkCore;

namespace AirportApi.Models.Services
{
    public class BaseService<T, K> : ICommonService<T, K> where T : class where K : notnull
    {
        private const int PageSize = 10;
        private readonly UsersdbContext db;

        public BaseService(UsersdbContext _db)
        {
            db = _db;
        }

        private string KeyField => db.Model.FindEntityType(typeof(T))!.FindPrimaryKey()!.Properties[0].Name;

        public async Task<T?> Get(K id) => await db.Set<T>().FindAsync(id);

        public async Task<IEnumerable<T>> GetPage(int? page)
        {
            string key = KeyField;
            return await db.Set<T>().AsNoTracking()
                .OrderBy(e => EF.Property<K>(e, key))
                .Skip((Math.Max(page ?? 1, 1) - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<bool> Create(T model)
        {
            db.Set<T>().Add(model);
            return await db.SaveChangesAsync() > 0;
        }

        public async Task<bool> Update(K id, T model)
        {
            T? entity = await Get(id);
            if (entity == null) return false;
            db.Entry(entity).CurrentValues.SetValues(model);
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Delete(K id)
        {
            T? entity = await Get(id);
            if (entity == null) return false;
            db.Set<T>().Remove(entity);
            await db.SaveChangesAsync();
            return true;
        }
    }
}
