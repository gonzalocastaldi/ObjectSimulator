using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class InterfaceRepository(DbContext dbContext) : IInterfaceRepository
{
    private readonly DbContext _dbContext = dbContext;

    public void Add(Interface anInterface)
    {
        if(anInterface == null)
        {
            throw new ArgumentNullException(nameof(anInterface), "Interface cannot be null.");
        }

        if(string.IsNullOrEmpty(anInterface.Name))
        {
            throw new InvalidInterfaceException("The 'Name' field is required.");
        }

        try
        {
            _dbContext.Set<Interface>().Add(anInterface);
            _dbContext.SaveChanges();
        }
        catch(InvalidInterfaceException ex)
        {
            throw new InvalidInterfaceException(ex.Message);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void CheckIfInterfaceAlreadyExists(Interface anInterface)
    {
        var existingInterface = _dbContext.Set<Interface>().FirstOrDefault(i => i.Name == anInterface.Name);

        if(existingInterface != null && existingInterface.Id != anInterface.Id)
        {
            throw new InvalidInterfaceException($"An interface with the name '{anInterface.Name}' already exists.");
        }

        if(existingInterface != null)
        {
            throw new InvalidInterfaceException($"An interface with ID {anInterface.Id} already exists.");
        }
    }

    public void DeleteInterface(Guid id)
    {
        var anInterface = _dbContext.Set<Interface>().Find(id);
        if(anInterface == null)
        {
            throw new InvalidInterfaceException($"Interface with ID {id} not found.");
        }

        try
        {
            _dbContext.Set<Interface>().Remove(anInterface);
            _dbContext.SaveChanges();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public IEnumerable<Interface> GetAllInterfaces()
    {
        try
        {
            return _dbContext.Set<Interface>()
                .Include(i => i.InterfaceMethods)
                .ThenInclude(im => im.Parameters)
                .ThenInclude(p => p.Type)
                .Include(i => i.InterfaceMethods)
                .ThenInclude(im => im.Parameters)
                .ThenInclude(p => p.Instance)
                .Include(i => i.InterfaceNamespace)
                .ToList();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public Interface GetInterfaceById(Guid id)
    {
        if(id == Guid.Empty)
        {
            throw new ArgumentException("The ID cannot be an empty GUID.", nameof(id));
        }

        try
        {
            var anInterface = _dbContext.Set<Interface>()
                .Include(i => i.InterfaceMethods)
                .ThenInclude(im => im.Parameters)
                .ThenInclude(p => p.Type)
                .Include(i => i.InterfaceMethods)
                .ThenInclude(im => im.Parameters)
                .ThenInclude(p => p.Instance)
                .Include(i => i.InterfaceNamespace)
                .FirstOrDefault(i => i.Id == id);

            if(anInterface == null)
            {
                throw new InvalidInterfaceException($"Interface with ID {id} not found.");
            }

            return anInterface;
        }
        catch(InvalidInterfaceException)
        {
            throw;
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public Interface GetInterfaceByName(string interfaceName)
    {
        if(string.IsNullOrEmpty(interfaceName))
        {
            throw new ArgumentException("The name cannot be null or empty.", nameof(interfaceName));
        }

        try
        {
            var anInterface = _dbContext.Set<Interface>()
                .Include(i => i.InterfaceMethods)
                .ThenInclude(im => im.Parameters)
                .ThenInclude(p => p.Type) // Incluye el tipo del parámetro
                .Include(i => i.InterfaceMethods)
                .ThenInclude(im => im.Parameters)
                .ThenInclude(p => p.Instance) // Incluye la instancia del parámetro (si es una entidad)
                .Include(i => i.InterfaceNamespace)
                .FirstOrDefault(i => i.Name == interfaceName);

            if(anInterface == null)
            {
                throw new InvalidInterfaceException($"La interfaz con nombre '{interfaceName}' no existe.");
            }

            return anInterface;
        }
        catch(InvalidInterfaceException)
        {
            throw;
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }
}
