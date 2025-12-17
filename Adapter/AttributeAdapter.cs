using Domain.CustomExceptions;
using IAdapter;
using IServiceLogic;
using Models.Requests.AttributeRequests;
using Models.Responses.AttributeResponses;
using Attribute = Domain.Attribute;

namespace Adapter;

public class AttributeAdapter(IAttributeService attributeService, IObjectAdapter objectAdapter, IClassAdapter classAdapter) : IAttributeAdapter
{
    private readonly IAttributeService _attributeService = attributeService;
    private readonly IObjectAdapter _objectAdapter = objectAdapter;
    private readonly IClassAdapter _classAdapter = classAdapter;

    public List<GetAttributeResponse> GetAllAttributes()
    {
        try
        {
            var attributesInDb = _attributeService.GetAllAttributes();
            var attributesToReturn = attributesInDb.Select(_objectAdapter.ConvertAttributeToGetAttributeResponse).ToList();
            return attributesToReturn;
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
            throw new UnknownAdapterException($"Error al obtener todos los atributos: {ex.Message}");
        }
    }

    public GetAttributeResponse GetAttributeById(Guid attributeId)
    {
        try
        {
            Attribute attributeInDb = _attributeService.GetAttributeById(attributeId);
            GetAttributeResponse attributeToReturn = _objectAdapter.ConvertAttributeToGetAttributeResponse(attributeInDb);
            return attributeToReturn;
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
            throw new UnknownAdapterException($"Error al obtener el atributo con ID {attributeId}: {ex.Message}");
        }
    }

    public CreateAttributeResponse CreateAttribute(CreateAttributeRequest attributeToCreateRequest, Guid classId)
    {
        try
        {
            var attributeToCreate = _objectAdapter.ConvertCreateAttributeRequestToAttribute(attributeToCreateRequest);
            var classToCheck = _classAdapter.GetClassById(classId);
            _attributeService.ValidateAttributeNameUniquenessInClassWithClass(attributeToCreate, classToCheck);
            _attributeService.CreateAttribute(attributeToCreate);
            _classAdapter.AddAttribute(classId, attributeToCreate);

            var attributeResponse = new CreateAttributeResponse
            {
                Id = attributeToCreate.Id,
            };

            return attributeResponse;
        }
        catch(InvalidAttributeException)
        {
            throw;
        }
        catch(RepeatedObjectException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al crear el atributo: {ex.Message}");
        }
    }

    public void DeleteAttribute(Guid attributeToDeleteId)
    {
        try
        {
            _attributeService.DeleteAttribute(attributeToDeleteId);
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
            throw new UnknownAdapterException($"Error al eliminar el atributo con ID {attributeToDeleteId}: {ex.Message}");
        }
    }

    public void UpdateAttribute(UpdateAttributeRequest attributeToUpdateRequest, Guid attributeToUpdateId)
    {
        var attributeToUpdate = _attributeService.GetAttributeById(attributeToUpdateId);
        try
        {
            var attributeUpdated = _objectAdapter.ConvertUpdateAttributeRequestToAttribute(attributeToUpdateRequest, attributeToUpdate);
            _attributeService.UpdateAttribute(attributeUpdated);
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
            throw new UnknownAdapterException($"Error al actualizar el atributo con ID {attributeToUpdate.Id}: {ex.Message}");
        }
    }
}
