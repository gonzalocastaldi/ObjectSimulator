using Domain;
using Domain.CustomExceptions;
using IAdapter;
using IServiceLogic;
using Models.Requests.NamespaceRequests;
using Models.Responses.NamespaceResponses;

namespace Adapter;

public class NamespaceAdapter(INamespaceService namespaceService, IObjectAdapter objectAdapter) : INamespaceAdapter
{
    private readonly INamespaceService _namespaceService = namespaceService;
    private readonly IObjectAdapter _objectAdapter = objectAdapter;

    public List<GetNamespaceResponse> GetAllNamespaces()
    {
        try
        {
            var namespacesInDb = _namespaceService.GetAllNamespaces();
            var namespacesToReturn = namespacesInDb
                .Select(_objectAdapter.ConvertNamespaceToGetNamespaceResponse)
                .ToList();
            return namespacesToReturn;
        }
        catch(InvalidNamespaceException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al obtener todos los namespaces: {ex.Message}");
        }
    }

    public GetNamespaceResponse GetNamespaceById(Guid namespaceId)
    {
        try
        {
            Namespace namespaceInDb = _namespaceService.GetNamespaceById(namespaceId);
            GetNamespaceResponse namespaceToReturn = _objectAdapter.ConvertNamespaceToGetNamespaceResponse(namespaceInDb);
            return namespaceToReturn;
        }
        catch(InvalidNamespaceException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al obtener el namespace con ID {namespaceId}: {ex.Message}");
        }
    }

    public CreateNamespaceResponse CreateNamespace(CreateNamespaceRequest namespaceToCreateRequest)
    {
        try
        {
            var namespaceToCreate = _objectAdapter.ConvertCreateNamespaceRequestToNamespace(namespaceToCreateRequest);
            _namespaceService.CreateNamespace(namespaceToCreate);

            var namespaceResponse = new CreateNamespaceResponse()
            {
                Id = namespaceToCreate.Id,
            };

            return namespaceResponse;
        }
        catch(InvalidNamespaceException)
        {
            throw;
        }
        catch(RepeatedObjectException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al crear el namespace: {ex.Message}");
        }
    }
}
