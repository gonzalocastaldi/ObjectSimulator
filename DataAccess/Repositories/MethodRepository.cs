using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class MethodRepository(DbContext dbContext) : IMethodRepository
{
    private readonly DbContext _dbContext = dbContext;

    public void Add(Method method)
    {
        try
        {
            _dbContext.Set<Method>().Add(method);
            _dbContext.SaveChanges();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public bool Exists(string methodName)
    {
        try
        {
            return _dbContext.Set<Method>().Any(m => m.Name == methodName);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public List<Method> GetMethodByName(string methodName)
    {
        try
        {
            return _dbContext.Set<Method>()
                .Include(m => m.Class)
                .Include(m => m.Parameters)
                    .ThenInclude(p => p.Type)
                .Include(m => m.LocalVariables)
                    .ThenInclude(v => v.Type)
                .Include(m => m.InvokedMethods)
                    .ThenInclude(im => im.Parameters)
                        .ThenInclude(p => p.Type)
                .Include(m => m.InvokedMethods)
                    .ThenInclude(im => im.LocalVariables)
                        .ThenInclude(v => v.Type)
                .Include(m => m.InvokedMethods)
                    .ThenInclude(im => im.InvokedMethods) // Carga recursiva de InvokedMethods
                .Where(m => m.Name == methodName)
                .ToList();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public List<Method> GetAllMethods()
    {
        try
        {
            return _dbContext.Set<Method>()
                .Include(m => m.Class)
                .Include(m => m.Parameters)
                    .ThenInclude(p => p.Type)
                .Include(m => m.LocalVariables)
                    .ThenInclude(v => v.Type)
                .Include(m => m.InvokedMethods)
                    .ThenInclude(im => im.Parameters)
                        .ThenInclude(p => p.Type)
                .Include(m => m.InvokedMethods)
                    .ThenInclude(im => im.LocalVariables)
                        .ThenInclude(v => v.Type)
                .Include(m => m.InvokedMethods)
                    .ThenInclude(im => im.InvokedMethods) // Carga recursiva de InvokedMethods
                .ToList();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void DeleteMethod(Method method)
    {
        try
        {
            var methodToDelete = _dbContext.Set<Method>().FirstOrDefault(m => m.Id == method.Id);
            if(methodToDelete != null)
            {
                _dbContext.Set<Method>().Remove(methodToDelete);
                _dbContext.SaveChanges();
            }
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void UpdateMethod(Method methodUpdated)
    {
        try
        {
            var methodToUpdate = _dbContext.Set<Method>().FirstOrDefault(c => c.Id == methodUpdated.Id);

            if(methodToUpdate != null)
            {
                methodToUpdate.Name = methodUpdated.Name;
                methodToUpdate.ReturnType = methodUpdated.ReturnType;
                methodToUpdate.IsAbstract = methodUpdated.IsAbstract;
                methodToUpdate.IsSealed = methodUpdated.IsSealed;
                methodToUpdate.AccessModifier = methodUpdated.AccessModifier;
                methodToUpdate.Parameters = methodUpdated.Parameters;
                methodToUpdate.LocalVariables = methodUpdated.LocalVariables;
                methodToUpdate.InvokedMethods = methodUpdated.InvokedMethods;
                _dbContext.SaveChanges();
            }
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public Method? GetMethodById(Guid methodId)
    {
        try
        {
            return _dbContext.Set<Method>()
                .Include(m => m.Class)
                .Include(m => m.Parameters)
                    .ThenInclude(p => p.Type)
                .Include(m => m.LocalVariables)
                    .ThenInclude(v => v.Type)
                .Include(m => m.InvokedMethods)
                    .ThenInclude(im => im.Parameters)
                        .ThenInclude(p => p.Type)
                .Include(m => m.InvokedMethods)
                    .ThenInclude(im => im.LocalVariables)
                        .ThenInclude(v => v.Type)
                .Include(m => m.InvokedMethods)
                    .ThenInclude(im => im.InvokedMethods) // Carga recursiva de InvokedMethods
                .FirstOrDefault(m => m.Id == methodId);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }
}
