using Models.Requests.MethodRequests;

namespace Models.Requests.InterfaceRequests;

public class CreateInterfaceRequest
{
    public required string Name { get; set; }
    public List<CreateInterfaceMethodRequest>? InterfaceMethods { get; set; }
    public required string Namespace { get; set; }
}
