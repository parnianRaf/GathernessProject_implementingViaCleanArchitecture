using System.Linq.Expressions;
using GathernessProject_AppCore;

namespace Contracts;
public interface IBaseRepository<T> where T : BaseClass
{
    bool Add(T item);
    bool Update(T item);
    bool Delete(T item);
    bool AddList(List<T> list);
    bool UpdateList(List<T> list);
    bool DeleteList(List<T> list); 
    T? Get(Guid id, bool withTracking = true);
    IEnumerable<T> GetAll(Expression<Func<T, bool>>? predicate = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
    bool Attach(T item);
}