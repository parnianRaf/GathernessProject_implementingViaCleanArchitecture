namespace Contracts;

public interface IUnitOfWorks
{
    bool SaveChanges();
    Task<bool> SaveChangesAsync();

}