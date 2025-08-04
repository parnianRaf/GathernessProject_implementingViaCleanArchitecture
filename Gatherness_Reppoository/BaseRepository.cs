using System.Linq.Expressions;
using DataBaseConnection;
using GathernessProject_AppCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Contracts;
namespace Gatherness_Reppoository;

public class BaseRepository<T> : IBaseRepository<T> where T :BaseClass
{
    private readonly DataDbContext _context;
    private readonly DbSet<T> _dbset;

    public BaseRepository(DataDbContext context)
    {
        _context = context;
        _dbset = context.Set<T>();
    }

    #region Commands
    public bool Add(T item)
    {
        EntityEntry<T> entry = _dbset.Add(item);
        return entry.State == EntityState.Added;
    }

    public bool Update(T item)
    {
        EntityEntry<T> entry = _dbset.Update(item);
        return entry.State == EntityState.Modified;
    }

    public bool Attach(T item)
    {
        EntityEntry<T> entry = _dbset.Attach(item);
        return true;
    }

    public bool Delete(T item)
    {
        EntityEntry<T> entry = _dbset.Remove(item);
        return entry.State == EntityState.Deleted;
    }

    public bool AddList(List<T> list)
    {
        _dbset.AddRange(list);
        return true;
    }

    public bool UpdateList(List<T> list)
    {
        _dbset.UpdateRange(list);
        return true;
    }

    public bool DeleteList(List<T> list)
    {
        _dbset.RemoveRange(list);
        return true;
    }
    #endregion

    #region Queries

    public T? Get(Guid id , bool withTracking = true)
    {
        return withTracking ? _dbset.Find(id) :
            _dbset.AsNoTracking().FirstOrDefault(x => x.Id == id);
    }

    public IEnumerable<T> GetAll(Expression<Func<T, bool>>? predicate = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
    {
        var list = _dbset.AsQueryable();
        if (predicate != null)
        {
            list = list.Where(predicate);
        }

        if (orderBy != null)
        {
            list = orderBy(list);
        }
        return list;

    }

    #endregion

 

}

