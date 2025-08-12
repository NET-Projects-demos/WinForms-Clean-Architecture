namespace ApplicationBusines.Interfaces
{
    public interface IRepositoryAdditionalData<T, TAdditionalData>
    {
        Task<(T, TAdditionalData)> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T item, TAdditionalData additionalData);
        Task EditAsync(T entity, TAdditionalData additionalData);
        Task DeleteAsync(int id);
    }
}
