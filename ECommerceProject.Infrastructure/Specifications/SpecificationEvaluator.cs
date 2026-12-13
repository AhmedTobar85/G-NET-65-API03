using ECommerceProject.Domain.Contracts;
using ECommerceProject.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Infrastructure.Specifications
{
    internal static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity,TKey>(IQueryable<TEntity> inputQuery,ISpecifications<TEntity,TKey> spec) where TEntity :BaseEntity<TKey>
        {
            var query = inputQuery;
            if(spec.Criteria != null)
            {
                query = query.Where(spec.Criteria);
            }

            if(spec.IncludeExpressions.Any())
            {
                query = spec.IncludeExpressions.Aggregate(query, (Current, nextExp) => Current.Include(nextExp));
            }
            if(spec.Orderby != null)
            {
                query = query.OrderBy(spec.Orderby);
            }
            else if(spec.OrderbyDescending !=null)
            {
                query = query.OrderByDescending(spec.OrderbyDescending);
            }
            if(spec.IsPaginated)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }

            return query;
        }
    }
}
