namespace GloboClimaLambda.FavoriteManager.Domain.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetAsync(object partitionKey, object? sortKey = null);

        Task SaveAsync(T entity);

        Task DeleteAsync(object partitionKey, object? sortKey = null);

    }
}
