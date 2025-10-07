using Liberary.Domain.Entites;
using Liberary.Domain.Specifications;

namespace Liberary.Domain.Interface
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book> GetByIdAsync(int id);
        Task<IEnumerable<Book>> GetBySpecification(ISpecifications<Book> spec);
        Task AddAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(int id);

    }
}
