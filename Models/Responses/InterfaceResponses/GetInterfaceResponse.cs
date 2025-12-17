using Models.Responses.MethodResponses;

namespace Models.Responses.InterfaceResponses;

public class GetInterfaceResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public List<GetInterfaceMethodResponse>? InterfaceMethods { get; set; }
    public required string InterfaceNamespace { get; set; }
}
