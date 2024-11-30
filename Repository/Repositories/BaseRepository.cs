using Domain.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using System.Linq.Expressions;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        public BaseRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public async Task CreateAsync(T entity)
        {
            await _dbSet.AddAsync(entity);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id)
                                          ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            _dbSet.Remove(entity);

            await _context.SaveChangesAsync();

        }

        public async Task EditAsync(T entity)
        {
            _dbSet.Update(entity);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            if (typeof(T) == typeof(Country))
            {
                return(IEnumerable<T>) await _context.Countries.Include(x => x.Region).Include(x=>x.Cities).ToListAsync();
            }
            if (typeof(T) == typeof(City))
            {
                return (IEnumerable<T>)await _context.Cities.Include(x => x.Country).ToListAsync();
            }
            if(typeof(T) == typeof(Region))
            {
                return (IEnumerable<T>) await _context.Regions.Include(x => x.Countries).ToListAsync();
            }
            return await _dbSet.ToListAsync();
        }




        public async Task<IEnumerable<T>> GetAllWithExpression(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }



        public async Task<T> GetByIdAsync(int id)
        {
            if (typeof(T) == typeof(Country))
            {
                var country = await _context.Countries.Include(x => x.Region).FirstOrDefaultAsync(x => x.Id == id);
                return country as T ?? throw new InvalidCastException("Country cannot be cast to T.");
            }
            if (typeof(T) == typeof(City))
            {
                var city = await _context.Cities.Include(x => x.Country).FirstOrDefaultAsync(x => x.Id == id);
                return city as T ?? throw new InvalidCastException("Country cannot be cast to T.");
            }

            var entity = await _dbSet.FindAsync(id);
            return entity ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);
        }


        public async Task<T> GetWithExpression(Expression<Func<T, bool>> predicate)
        {
            var entity = await _dbSet.FirstOrDefaultAsync(predicate);
            return entity ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);
        }

    }
}
