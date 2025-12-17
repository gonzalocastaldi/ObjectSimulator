using Models.Requests.AttributeRequests;
using Models.Requests.MethodRequests;

namespace Models.Requests.ClassRequests;

public class UpdateClassRequest
{
    public string? Name { get; set; }
    public bool? IsAbstract { get; set; }
    public bool? IsSealed { get; set; }
    public string? ParentClass { get; set; }
    public List<CreateAttributeRequest>? Attributes { get; set; }
    public List<CreateMethodRequest>? Methods { get; set; }
    public string? Namespace { get; set; }
    public List<string>? Interfaces { get; set; }
}
