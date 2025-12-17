using Models.Requests.InterfaceRequests;
using Models.Responses.InterfaceResponses;

namespace IAdapter;

public interface IInterfaceAdapter
{
    public List<GetInterfaceResponse> GetAllInterfaces();
    public GetInterfaceResponse GetInterfaceById(Guid interfaceId);
    public CreateInterfaceResponse CreateInterface(CreateInterfaceRequest interfaceToCreateRequest);
    public void DeleteInterface(Guid interfaceToDeleteId);
}
