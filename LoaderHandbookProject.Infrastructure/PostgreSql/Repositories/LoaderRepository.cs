using Microsoft.EntityFrameworkCore;
using LoaderHandbookProject.Domain.Entities;
using LoaderHandbookProject.Domain.Interfaces;

namespace LoaderHandbookProject.Infrastructure.PostgreSql.Repositories
{
    public class LoaderRepository : Repository<Loader>, ILoaderRepository
    {
        public LoaderRepository(LoaderHandbookDbContext context) : base(context)
        {
        }

        public async Task<Loader?> GetByNumberAsync(string number)
        {
            return await _dbSet.FirstOrDefaultAsync(l => l.Number == number);
        }
    }
}
