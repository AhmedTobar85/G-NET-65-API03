using ECommerceProject.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ECommerceProject.Domain.Contracts
{
    public interface ISpecifications<TEntity,TKey>where TEntity : BaseEntity<TKey>
    {
        ICollection<Expression<Func<TEntity,object>>> IncludeExpressions { get; }
        Expression<Func<TEntity, bool>>? Criteria { get; }
        Expression<Func<TEntity,object>>? Orderby { get; }
        Expression<Func<TEntity,object>>? OrderbyDescending { get; }
        int Take { get; }
        int Skip { get; }
        bool IsPaginated { get; }

    }
}
