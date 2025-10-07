using Liberary.Domain.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Liberary.Infrastructure.Specifications
{
    public class SpecificationEvaluator<T> where T : class
    {
        //_dbContext.books ==> Input query
        //FirstOrDefaultAsync(b=>b.Id ==id);
        public static IQueryable<T> GetQuery (IQueryable<T> inputQuery, ISpecifications<T> spec)
            {
            var query = inputQuery;
            if(spec.Criteria != null) 
                query = query.Where(spec.Criteria);
            query = spec.Includes.Aggregate(query,(current, includeExp) => current.Include(includeExp));
            return query;
        }
    }
}
