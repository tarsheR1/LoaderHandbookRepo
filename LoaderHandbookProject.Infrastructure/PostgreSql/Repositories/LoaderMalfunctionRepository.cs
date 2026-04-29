using LoaderHandbookProject.Domain.Entities;
using LoaderHandbookProject.Domain.Interfaces;

namespace LoaderHandbookProject.Infrastructure.PostgreSql.Repositories
{
    public class LoaderMalfunctionRepository : Repository<LoaderMalfunctionReport>, ILoaderMalfunctionRepository
    {
        public LoaderMalfunctionRepository(LoaderHandbookDbContext context) : base(context)
        {
        }
    }
}
