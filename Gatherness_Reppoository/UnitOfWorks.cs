using Contracts;
using Microsoft.EntityFrameworkCore;

namespace Gatherness_Reppoository;

public class UnitOfWorks: IUnitOfWorks , IDisposable
{
    private readonly DbContext _context;

    public UnitOfWorks(DbContext context)
    {
        _context = context;
    }
    public bool SaveChanges()
    {
        try
        {
            return _context.SaveChanges() > 0;

        }
        catch (Exception e)
        {
            while (e.InnerException != null)
            {
                e = e.InnerException;
            }
            throw e;
        }
    }

    public async Task<bool> SaveChangesAsync()
    {
        try
        {
            return await _context.SaveChangesAsync() > 0;
        }
        catch (Exception e)
        {
            while (e.InnerException != null)
            {
                e = e.InnerException;
            }
            throw e;
        }
    }
    public void Dispose()
    {
        _context.Dispose();
    }

}