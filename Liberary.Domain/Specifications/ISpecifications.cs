using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Liberary.Domain.Specifications
{
    public interface ISpecifications<T> where T : class
    {
        Expression<Func<T,bool>> Criteria { get; } //Where
        List<Expression<Func<T,Object>>> Includes { get; } 
    }
}
