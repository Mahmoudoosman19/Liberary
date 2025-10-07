using Liberary.Domain.Entites;
using Liberary.Domain.Interface;
using Liberary.Domain.Specifications;
using Liberary.Infrastructure.Data;
using Liberary.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Liberary.Infrastructure.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _dbContext;
        public BookRepository(AppDbContext appDbContext)
        {
            _dbContext = appDbContext;
        }
        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _dbContext.books.ToListAsync();
        }
        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _dbContext.books.FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Book>> GetBySpecification(ISpecifications<Book> spec)
        {
            var query = SpecificationEvaluator<Book>.GetQuery(_dbContext.books.AsQueryable(), spec);
            return await query.ToListAsync();
        }

        public async Task AddAsync(Book book)
        {
            await _dbContext.AddAsync(book);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _dbContext.books.FindAsync(id);
            if (book != null)
            {
                _dbContext.books.Remove(book);
                await _dbContext.SaveChangesAsync();
            }
        }



        public async Task UpdateAsync(Book book)
        {
            _dbContext.Entry(book).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
        }
    }
}
