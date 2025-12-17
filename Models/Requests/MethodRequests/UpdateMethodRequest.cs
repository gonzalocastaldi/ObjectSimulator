using Models.Requests.ParameterRequests;
using Models.Requests.VariableRequests;

namespace Models.Requests.MethodRequests;

public class UpdateMethodRequest
{
    public string? Name { get; set; }
    public string? ReturnType { get; set; }
    public bool IsAbstract { get; set; }
    public bool IsSealed { get; set; }
    public bool IsStatic { get; set; }
    public bool IsVirtual { get; set; }
    public bool IsOverride { get; set; }
    public string? AccessModifier { get; set; }
    public List<CreateParameterRequest>? Parameters { get; set; }
    public List<CreateVariableRequest>? LocalVariables { get; set; }
    public List<string>? InvokedMethods { get; set; }
}
