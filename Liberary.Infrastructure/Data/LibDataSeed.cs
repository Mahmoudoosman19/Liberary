using Liberary.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Liberary.Infrastructure.Data
{
    public static class LibDataSeed
    {
       
        public static async Task SeedAsync(AppDbContext _dbContext)
        {
            if(_dbContext.books.Count() == 0)
            {
                var path = Path.Combine(AppContext.BaseDirectory, "DataSeeding", "Books.json");
                var booksData = File.ReadAllText(path);
                var books = JsonSerializer.Deserialize<List<Book>>(booksData);
                if (books?.Count() > 0)
                {
                    foreach (var item in books)
                    {
                        _dbContext.Set<Book>().Add(item);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }
           
        }
    }
}
