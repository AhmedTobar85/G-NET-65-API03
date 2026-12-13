using ECommerceProject.Domain.Contracts;
using ECommerceProject.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ECommerceProject.Application.Specifications
{
    internal abstract class BaseSpecification<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];

        public Expression<Func<TEntity, bool>>? Criteria {get; private set;}

        public Expression<Func<TEntity, object>>? Orderby { get; private set; }

        public Expression<Func<TEntity, object>>? OrderbyDescending { get; private set; }
        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool IsPaginated { get; private set; }

        protected BaseSpecification(Expression<Func<TEntity, bool>>? criteria)
        {
            Criteria = criteria;
        }

        protected void ApplyPagination(int pageSize,int pageIndex)
        {
            IsPaginated = true;
            Take = pageIndex;
            Skip = (pageIndex - 1) * pageSize;
        }
        protected void AddOrderBy(Expression<Func<TEntity, object>> orderByExpression)
        {
            Orderby = orderByExpression;
        }
        protected void AddOrderByDescending(Expression<Func<TEntity, object>> orderByDescExpression)
        {
            OrderbyDescending = orderByDescExpression;
        }
        protected void AddInclude(Expression<Func<TEntity, object>> include )
        {
            IncludeExpressions.Add(include);
        }

     
    }
}
