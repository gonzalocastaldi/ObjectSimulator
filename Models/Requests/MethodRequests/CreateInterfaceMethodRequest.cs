using Models.Requests.ParameterRequests;

namespace Models.Requests.MethodRequests;

public class CreateInterfaceMethodRequest
{
    public required string Name { get; set; }
    public required string ReturnType { get; set; }
    public List<CreateParameterRequest>? Parameters { get; set; }
}
