using Models.Responses.ParameterResponses;

namespace Models.Responses.MethodResponses;

public class GetInterfaceMethodResponse
{
    public required string Name { get; set; }
    public required string ReturnType { get; set; }
    public List<GetParameterResponse>? Parameters { get; set; }
}
