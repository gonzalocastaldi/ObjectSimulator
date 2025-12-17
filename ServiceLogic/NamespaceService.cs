using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;

namespace ServiceLogic;

public class NamespaceService(INamespaceRepository namespaceRepository) : INamespaceService
{
    private readonly INamespaceRepository _namespaceRepository = namespaceRepository;

    public void CreateNamespace(Namespace namespaceToCreate)
    {
        try
        {
            namespaceToCreate.NamespaceValidator();
            ValidateRepeatedNamespace(namespaceToCreate);
            _namespaceRepository.Add(namespaceToCreate);
        }
        catch(InvalidNamespaceException exceptionCaught)
        {
            throw new InvalidNamespaceException(exceptionCaught.Message);
        }
    }

    public List<Namespace> GetAllNamespaces()
    {
        try
        {
            return _namespaceRepository.GetAllNamespaces().ToList();
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    public Namespace GetNamespaceById(Guid namespaceId)
    {
        Namespace? namespaceFound;
        try
        {
            namespaceFound = _namespaceRepository.GetNamespaceById(namespaceId);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }

        if(namespaceFound == null)
        {
            throw new ObjectNotFoundException($"El namespace con el ID {namespaceId} no existe.");
        }

        return namespaceFound;
    }

    public Namespace GetNamespaceByName(string namespaceName)
    {
        Namespace? namespaceFound;
        try
        {
            namespaceFound = _namespaceRepository.GetNamespaceByName(namespaceName);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }

        if(namespaceFound == null)
        {
            throw new ObjectNotFoundException($"El namespace con el nombre {namespaceName} no existe.");
        }

        return namespaceFound;
    }

    public void AddNamespace(Namespace parentNamespace, Namespace namespaceToAdd)
    {
        try
        {
            namespaceToAdd.NamespaceValidator();
            _namespaceRepository.AddNamespace(parentNamespace, namespaceToAdd);
        }
        catch(InvalidNamespaceException exceptionCaught)
        {
            throw new InvalidNamespaceException(exceptionCaught.Message);
        }
        catch(ObjectNotFoundException exceptionCaught)
        {
            throw new ObjectNotFoundException(exceptionCaught.Message);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    public void AddClass(Namespace namespaceToAddClass, Class classToAdd)
    {
        try
        {
            if(classToAdd == null)
            {
                throw new InvalidNamespaceException("La clase a agregar no puede ser nula.");
            }

            _namespaceRepository.AddClass(namespaceToAddClass, classToAdd);
        }
        catch(InvalidNamespaceException exceptionCaught)
        {
            throw new InvalidNamespaceException(exceptionCaught.Message);
        }
        catch(ObjectNotFoundException exceptionCaught)
        {
            throw new ObjectNotFoundException(exceptionCaught.Message);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    public void AddInterface(Namespace namespaceToAddInterface, Interface interfaceToAdd)
    {
        try
        {
            if(interfaceToAdd == null)
            {
                throw new InvalidNamespaceException("La interfaz a agregar no puede ser nula.");
            }

            _namespaceRepository.AddInterface(namespaceToAddInterface, interfaceToAdd);
        }
        catch(InvalidNamespaceException exceptionCaught)
        {
            throw new InvalidNamespaceException(exceptionCaught.Message);
        }
        catch(ObjectNotFoundException exceptionCaught)
        {
            throw new ObjectNotFoundException(exceptionCaught.Message);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    public bool Exists(string name)
    {
        try
        {
            return _namespaceRepository.Exists(name);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    private void ValidateRepeatedNamespace(Namespace namespaceToValidate)
    {
        if(namespaceToValidate.Name != null && Exists(namespaceToValidate.Name))
        {
            throw new InvalidNamespaceException($"El namespace con el nombre {namespaceToValidate.Name} ya existe.");
        }
    }
}
