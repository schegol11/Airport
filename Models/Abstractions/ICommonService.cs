namespace AirportApi.Models.Abstractions
{
    public interface ICommonService<T, K>
    {
        Task<bool> Create(T model);
        Task<bool> Update(K id, T model);
        Task<bool> Delete(K id);
        Task<T?> Get(K id);
        Task<IEnumerable<T>> GetPage(int? page);
    }
}
