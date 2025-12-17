using Domain;
using Domain.CustomExceptions;
using IAdapter;
using IServiceLogic;
using Models.Requests.InterfaceRequests;
using Models.Responses.InterfaceResponses;

namespace Adapter;

public class InterfaceAdapter(IInterfaceService interfaceService, IObjectAdapter objectAdapter) : IInterfaceAdapter
{
    private readonly IInterfaceService _interfaceService = interfaceService;
    private readonly IObjectAdapter _objectAdapter = objectAdapter;

    public List<GetInterfaceResponse> GetAllInterfaces()
    {
        try
        {
            var interfacesInDb = _interfaceService.GetAllInterfaces();
            var interfacesToReturn = interfacesInDb.Select(_objectAdapter.ConvertInterfaceToGetInterfaceResponse).ToList();
            return interfacesToReturn;
        }
        catch(InvalidInterfaceException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al obtener todas las interfaces: {ex.Message}");
        }
    }

    public GetInterfaceResponse GetInterfaceById(Guid interfaceId)
    {
        try
        {
            Interface interfaceInDb = _interfaceService.GetInterfaceById(interfaceId);
            GetInterfaceResponse interfaceToReturn = _objectAdapter.ConvertInterfaceToGetInterfaceResponse(interfaceInDb);
            return interfaceToReturn;
        }
        catch(InvalidInterfaceException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al obtener la interfaz con ID {interfaceId}: {ex.Message}");
        }
    }

    public CreateInterfaceResponse CreateInterface(CreateInterfaceRequest interfaceToCreateRequest)
    {
        try
        {
            var interfaceToCreate = _objectAdapter.ConvertCreateInterfaceRequestToInterface(interfaceToCreateRequest);
            _interfaceService.CreateInterface(interfaceToCreate);

            var interfaceResponse = new CreateInterfaceResponse
            {
                Id = interfaceToCreate.Id
            };

            return interfaceResponse;
        }
        catch(InvalidInterfaceException)
        {
            throw;
        }
        catch(RepeatedObjectException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al crear la interfaz: {ex.Message}");
        }
    }

    public void DeleteInterface(Guid interfaceToDeleteId)
    {
        try
        {
            _interfaceService.DeleteInterface(interfaceToDeleteId);
        }
        catch(InvalidInterfaceException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al eliminar la interfaz con ID {interfaceToDeleteId}: {ex.Message}");
        }
    }
}
