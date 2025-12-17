using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;

namespace ServiceLogic;

public class InterfaceService(IInterfaceRepository interfaceRepository, IClassService classService) : IInterfaceService
{
    private readonly IInterfaceRepository _interfaceRepository = interfaceRepository;
    private readonly IClassService _classService = classService;

    public void CreateInterface(Interface newInterface)
    {
        if(newInterface == null)
        {
            throw new ArgumentNullException(nameof(newInterface), "Interface cannot be null.");
        }

        try
        {
            newInterface.InterfaceValidator();
            CheckIfInterfaceAlreadyExists(newInterface);
            _interfaceRepository.Add(newInterface);
        }
        catch(InvalidInterfaceException ex)
        {
            throw new InvalidInterfaceException($"Failed to create interface: {ex.Message}");
        }
        catch(Exception ex)
        {
            throw new InvalidOperationException("An error occurred while creating the interface.", ex);
        }
    }

    public void CheckIfInterfaceAlreadyExists(Interface anInterface)
    {
        _interfaceRepository.CheckIfInterfaceAlreadyExists(anInterface);
    }

    public void ValidateInterfaceMethods(Interface anInterface)
    {
        foreach(var interfaceMethod in anInterface.InterfaceMethods)
        {
            if(!interfaceMethod.IsAbstract)
            {
                throw new InvalidInterfaceException($"Method {interfaceMethod.Name} in interface {anInterface.Name} must be abstract.");
            }
        }
    }

    public void DeleteInterface(Guid id)
    {
        if(id == Guid.Empty)
        {
            throw new InvalidInterfaceException("The ID cannot be an empty GUID.");
        }

        try
        {
            var interfaceToDelete = _interfaceRepository.GetInterfaceById(id);
            CheckIfInterfaceIsBeingUsed(interfaceToDelete);
            _interfaceRepository.DeleteInterface(id);
        }
        catch(InvalidInterfaceException ex)
        {
            throw new InvalidInterfaceException($"Failed to delete interface: {ex.Message}");
        }
        catch(Exception ex)
        {
            throw new InvalidOperationException("An unexpected error occurred while deleting the interface.", ex);
        }
    }

    private void CheckIfInterfaceIsBeingUsed(Interface interfaceToDelete)
    {
        var allClasses = _classService.GetAllClasses();
        var classesUsingInterface = allClasses.Where(c => c.Interfaces != null &&
            c.Interfaces.Any(i => i.Id == interfaceToDelete.Id)).ToList();

        if(classesUsingInterface.Any())
        {
            var classNames = string.Join(", ", classesUsingInterface.Select(c => c.Name));
            throw new InvalidInterfaceException($"No se puede eliminar la interfaz '{interfaceToDelete.Name}' porque está siendo utilizada por las siguientes clases: {classNames}");
        }
    }

    public IEnumerable<Interface> GetAllInterfaces()
    {
        try
        {
            return _interfaceRepository.GetAllInterfaces();
        }
        catch(Exception ex)
        {
            throw new InvalidOperationException("An error occurred while retrieving interfaces:", ex);
        }
    }

    public Interface GetInterfaceById(Guid id)
    {
        Interface interfaceFound;
        try
        {
            interfaceFound = _interfaceRepository.GetInterfaceById(id);
        }
        catch(Exception exception)
        {
            throw new InvalidOperationException($"An error occurred while retrieving the interface with ID {id}.", exception);
        }

        if(interfaceFound == null)
        {
            throw new InvalidInterfaceException($"Interface with ID {id} not found.");
        }

        return interfaceFound;
    }

    public Interface GetInterfaceByName(string interfaceName)
    {
        if(string.IsNullOrEmpty(interfaceName))
        {
            throw new ArgumentException("The interface name cannot be null or empty.", nameof(interfaceName));
        }

        Interface? interfaceFound;
        try
        {
            interfaceFound = _interfaceRepository.GetInterfaceByName(interfaceName);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }

        if(interfaceFound == null)
        {
            throw new ObjectNotFoundException("La interfaz con el nombre " + interfaceName + " no existe.");
        }

        return interfaceFound;
    }
}
