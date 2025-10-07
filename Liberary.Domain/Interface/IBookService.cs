using Liberary.Domain.Entites;

namespace Liberary.Domain.Interface
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book> GetBookByIdAsync(int id);
        //Task<IEnumerable<Book>> GetBooksAfterYear(int year);
        Task AddBookAsync(Book book);
        Task UpdateBookAsync(Book book);
        Task DeleteBookAsync(int id);
    }
}
