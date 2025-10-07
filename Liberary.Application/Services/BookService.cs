using Liberary.Domain.Entites;
using Liberary.Domain.Interface;
using Liberary.Domain.Specifications;
using Liberary.Infrastructure.Repository;

namespace Liberary.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepo;

        public BookService(IBookRepository bookRepo)
        {
            _bookRepo = bookRepo;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
           return await _bookRepo.GetAllAsync();
        }

        public async Task<Book> GetBookByIdAsync(int id)
        {
            return await _bookRepo.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Book>> GetBooksAfterYear(int year)
        {
            var spec = new BooksAfterYearSpecification(year);
            return await _bookRepo.GetBySpecification(spec);
        }

        public async Task AddBookAsync(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Name))
                throw new ArgumentException("Book title is required.");

            if (book.Year < 1900)
                throw new ArgumentException("Year must be greater than or equal to 1900.");
            var existingBooks = await _bookRepo.GetAllAsync();
            if (existingBooks.Any(b => b.Name.ToLower() == book.Name.ToLower()))
                throw new InvalidOperationException("A book with this title already exists.");
            await _bookRepo.AddAsync(book);
        }

        public async Task DeleteBookAsync(int id)
        {
           await _bookRepo.DeleteAsync(id);
        }

       

        public async Task UpdateBookAsync(Book book)
        {
            await _bookRepo.UpdateAsync(book);
        }
    }
}
