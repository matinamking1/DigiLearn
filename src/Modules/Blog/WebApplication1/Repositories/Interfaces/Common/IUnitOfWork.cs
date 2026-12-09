namespace Blog.Api.Repositories.Interfaces.Common
{
    public interface IUnitOfWork
    {
        public Task<int> Save(CancellationToken cancellationToken = default);
    }
}