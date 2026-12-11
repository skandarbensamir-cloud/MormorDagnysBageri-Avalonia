using System.Linq.Expressions;
using Core.Interfaces;

namespace Core.Specifications;

public class BaseSpecification<T> : ISpecification<T>
{
    public Expression<Func<T, bool>>? Predicate {get; set;}
    public Expression<Func<T, Object>>? OrderByAscending {get; set;}
    public List<Expression<Func<T, object>>> Includes {get; set;} = [];

}