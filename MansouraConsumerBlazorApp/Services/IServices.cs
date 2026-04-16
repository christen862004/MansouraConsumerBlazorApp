namespace MansouraConsumerBlazorApp.Services
{
    public interface IServices<T>
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetAsync(int id);
        Task Add(T entity);
        Task Update(int id,T entity);
        Task Delete(int id);
    }
}
