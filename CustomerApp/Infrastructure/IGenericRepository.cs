namespace CustomerApp.Infrastructure
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        Task<TEntity> AddAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);
        Task Remove(Guid id);
        Task RenoveEntity(TEntity entity);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<TEntity>> GetListAsync(CancellationToken cancellationToken = default);
        Task SaveChangesAsync();
    }
}
