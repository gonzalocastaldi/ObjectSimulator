using Domain;
using Domain.CustomExceptions;
using IAdapter;
using IServiceLogic;
using Models.Requests.ClassRequests;
using Models.Responses.ClassResponses;
using Attribute = Domain.Attribute;

namespace Adapter;

public class ClassAdapter(IClassService classService, IObjectAdapter objectAdapter) : IClassAdapter
{
    private readonly IClassService _classService = classService;
    private readonly IObjectAdapter _objectAdapter = objectAdapter;

    public List<GetClassResponse> GetAllClasses()
    {
        try
        {
            var classesInDb = _classService.GetAllClasses();
            var classesToReturn = classesInDb.Select(_objectAdapter.ConvertClassToGetClassResponse).ToList();
            return classesToReturn;
        }
        catch(InvalidClassException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al obtener todas las clases: {ex.Message}");
        }
    }

    public GetClassResponse GetClassById(Guid classId)
    {
        if(classId == Guid.Empty)
        {
            throw new InvalidClassException("The class ID cannot be empty.");
        }

        try
        {
            Class classInDb = _classService.GetClassById(classId);
            GetClassResponse classToReturn = _objectAdapter.ConvertClassToGetClassResponse(classInDb);
            return classToReturn;
        }
        catch(InvalidClassException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al obtener la clase con ID {classId}: {ex.Message}");
        }
    }

    public CreateClassResponse CreateClass(CreateClassRequest classToCreateRequest)
    {
        try
        {
            var classToCreate = _objectAdapter.ConvertCreateClassRequestToClass(classToCreateRequest);
            _classService.CreateClass(classToCreate);

            var classResponse = new CreateClassResponse
            {
                Id = classToCreate.Id,
            };

            return classResponse;
        }
        catch(InvalidClassException)
        {
            throw;
        }
        catch(RepeatedObjectException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al crear la clase: {ex.Message}");
        }
    }

    public void UpdateClass(CreateClassRequest updatedClass, Guid classToUpdateId)
    {
        try
        {
            var classUpdated = _objectAdapter.ConvertCreateClassRequestToClass(updatedClass);
            _classService.UpdateClass(classUpdated, classToUpdateId);
        }
        catch(InvalidClassException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al actualizar la clase con ID {classToUpdateId}: {ex.Message}");
        }
    }

    public void DeleteClass(Guid classToDeleteId)
    {
        try
        {
            var classToDelete = _classService.GetClassById(classToDeleteId);
            _classService.DeleteClass(classToDelete);
        }
        catch(InvalidClassException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al eliminar la clase con ID {classToDeleteId}: {ex.Message}");
        }
    }

    public void AddAttribute(Guid classId, Attribute attribute)
    {
        try
        {
            Class classInDb = _classService.GetClassById(classId);
            attribute.Class = classInDb;
            _classService.AddAttribute(classInDb.Id, attribute);
        }
        catch(InvalidClassException)
        {
            throw;
        }
        catch(InvalidAttributeException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al agregar el atributo a la clase con ID {classId}: {ex.Message}");
        }
    }

    public void AddMethod(Guid classId, Method method)
    {
        try
        {
            Class classInDb = _classService.GetClassById(classId);

            method.Class = classInDb;
            _classService.AddMethod(classInDb.Id, method);
        }
        catch(InvalidClassException)
        {
            throw;
        }
        catch(InvalidMethodException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al agregar el método a la clase con ID {classId}: {ex.Message}");
        }
    }
}
