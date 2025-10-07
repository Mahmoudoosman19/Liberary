using Liberary.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Liberary.Domain.Specifications
{
    public class BooksAfterYearSpecification :BaseSpecifications<Book>
    {
        public BooksAfterYearSpecification(int year)
            : base(b => b.Year > year)
        {
           
        }
    }
}
