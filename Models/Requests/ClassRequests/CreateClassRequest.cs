using Domain;
using Models.Requests.AttributeRequests;
using Models.Requests.MethodRequests;

namespace Models.Requests.ClassRequests;

public class CreateClassRequest
{
    public required string Name { get; set; }
    public required bool IsAbstract { get; set; }
    public required bool IsSealed { get; set; }
    public string? ParentClass { get; set; }
    public List<CreateAttributeRequest>? Attributes { get; set; }
    public List<CreateMethodRequest>? Methods { get; set; }
    public required string Namespace { get; set; }

    public List<string>? Interfaces { get; set; }

    public static implicit operator CreateClassRequest(Class v)
    {
        throw new NotImplementedException();
    }
}
