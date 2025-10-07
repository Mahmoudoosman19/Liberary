using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Liberary.Domain.Specifications
{
    public class BaseSpecifications<T> : ISpecifications<T> where T : class
    {

        public Expression<Func<T, bool>> Criteria { get; }

        public List<Expression<Func<T, object>>> Includes { get; } = new(); //because include always used 

      
        #region CTORs
        // empty ctor to intialize includes in all cases 
        public BaseSpecifications()
        {

        }

        // to be used in case of getById == Where  
        public BaseSpecifications(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;
        } 
        #endregion

        protected void AddInclude (Expression<Func<T, object>> includeExp)
        {
            Includes.Add(includeExp);
        }

    }
}
