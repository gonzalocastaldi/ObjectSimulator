using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class NamespaceRepository(DbContext dbContext) : INamespaceRepository
{
    private readonly DbContext _dbContext = dbContext;

    public void Add(Namespace namespaceToAdd)
    {
        try
        {
            _dbContext.Set<Namespace>().Add(namespaceToAdd);
            _dbContext.SaveChanges();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void AddNamespace(Namespace parentNamespace, Namespace namespaceToAdd)
    {
        try
        {
            var namespaceFound = _dbContext.Set<Namespace>()
                .Include(n => n.Children)
                .FirstOrDefault(n => n.Id == parentNamespace.Id);

            if(namespaceFound == null)
            {
                throw new ObjectNotFoundException($"El namespace padre con ID {parentNamespace.Id} no existe.");
            }

            namespaceFound.AddNamespace(namespaceToAdd);
            _dbContext.SaveChanges();
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(InvalidNamespaceException)
        {
            throw;
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void AddClass(Namespace namespaceToAddClass, Class classToAdd)
    {
        try
        {
            var namespaceFound = _dbContext.Set<Namespace>()
                .Include(n => n.Classes)
                .FirstOrDefault(n => n.Id == namespaceToAddClass.Id);

            if(namespaceFound == null)
            {
                throw new ObjectNotFoundException($"El namespace con ID {namespaceToAddClass.Id} no existe.");
            }

            namespaceFound.AddClass(classToAdd);
            _dbContext.SaveChanges();
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(InvalidNamespaceException)
        {
            throw;
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void AddInterface(Namespace namespaceToAddInterface, Interface interfaceToAdd)
    {
        try
        {
            var namespaceFound = _dbContext.Set<Namespace>()
                .Include(n => n.Interfaces)
                .FirstOrDefault(n => n.Id == namespaceToAddInterface.Id);

            if(namespaceFound == null)
            {
                throw new ObjectNotFoundException($"El namespace con ID {namespaceToAddInterface.Id} no existe.");
            }

            namespaceFound.AddInterface(interfaceToAdd);
            _dbContext.SaveChanges();
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(InvalidNamespaceException)
        {
            throw;
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public IEnumerable<Namespace> GetAllNamespaces()
    {
        try
        {
            return _dbContext.Set<Namespace>()
                .Include(n => n.Children)
                .ThenInclude(child => child.Children)
                .Include(n => n.Classes)
                .Include(n => n.Interfaces)
                .ToList();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public Namespace? GetNamespaceById(Guid id)
    {
        try
        {
            return _dbContext.Set<Namespace>().FirstOrDefault(p => p.Id == id);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public Namespace? GetNamespaceByName(string namespaceName)
    {
        try
        {
            return _dbContext.Set<Namespace>()
                .Include(n => n.Children)
                .ThenInclude(child => child.Children)
                .Include(n => n.Classes)
                .Include(n => n.Interfaces)
                .FirstOrDefault(n => n.Name == namespaceName);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public bool Exists(string name)
    {
        try
        {
            return _dbContext.Set<Namespace>().Any(n => n.Name == name);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }
}
