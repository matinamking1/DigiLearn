namespace Blog.Api.Repositories.Interfaces.Common
{
    public interface IRepository<T> where T : class
    {
        public ValueTask<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        public void Add(T entity);
        public void Update(T entity);
        public void Delete(T entity);
    }
}