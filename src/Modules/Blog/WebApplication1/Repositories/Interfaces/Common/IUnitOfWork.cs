namespace Blog.Api.Repositories.Interfaces.Common
{
    public interface IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}