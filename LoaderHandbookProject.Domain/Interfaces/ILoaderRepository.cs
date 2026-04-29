using LoaderHandbookProject.Domain.Entities;

namespace LoaderHandbookProject.Domain.Interfaces
{
    public interface ILoaderRepository : IRepository<Loader>
    {
        Task<Loader?> GetByNumberAsync(string number);
    }
}
