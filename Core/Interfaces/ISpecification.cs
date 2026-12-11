using System.Linq.Expressions;

namespace Core.Interfaces;

public interface ISpecification<T>
{
    Expression<Func<T, bool>>? Predicate {get; set;}
    Expression<Func<T, object>>? OrderByAscending {get; set;}
    List<Expression<Func<T, object>>> Includes {get; set;}
}