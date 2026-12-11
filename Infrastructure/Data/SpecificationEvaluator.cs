using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class SpecificationEvaluator<T> where T : BaseEntity
{
    public static IQueryable<T> GetQuery(IQueryable<T> query, ISpecification<T> spec)
    {
        if (spec.Predicate is not null)
        {
            query = query.Where(spec.Predicate);
        }
        
        if (spec.OrderByAscending is not null)
        {
            query = query.OrderBy(spec.OrderByAscending);
        }

        foreach (var include in spec.Includes)
        {
            query = query.Include(include);
        }

        return query;
    }
}