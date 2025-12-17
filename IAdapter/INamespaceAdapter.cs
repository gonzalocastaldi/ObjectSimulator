using Models.Requests.NamespaceRequests;
using Models.Responses.NamespaceResponses;

namespace IAdapter;

public interface INamespaceAdapter
{
    public List<GetNamespaceResponse> GetAllNamespaces();
    public GetNamespaceResponse GetNamespaceById(Guid namespaceId);
    public CreateNamespaceResponse CreateNamespace(CreateNamespaceRequest namespaceToCreateRequest);
}
