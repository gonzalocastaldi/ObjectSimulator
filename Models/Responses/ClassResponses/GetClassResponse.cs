using Models.Responses.AttributeResponses;
using Models.Responses.MethodResponses;

namespace Models.Responses.ClassResponses;

public class GetClassResponse
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required bool IsAbstract { get; set; }
    public required bool IsSealed { get; set; }
    public GetClassResponse? ParentClass { get; set; }
    public List<GetAttributeResponse>? Attributes { get; set; }
    public List<GetMethodResponse>? Methods { get; set; }
    public required string Namespace { get; set; }
    public List<string>? Interfaces { get; set; }

    public bool AreEquivalent(GetClassResponse x, GetClassResponse y)
    {
        return x.Id == y.Id &&
               x.Name == y.Name &&
               x.IsAbstract == y.IsAbstract &&
               x.IsSealed == y.IsSealed &&
               x.ParentClass == y.ParentClass &&
               x.Attributes != null &&
               y.Attributes != null &&
               x.Attributes.SequenceEqual(y.Attributes) &&
               x.Methods != null &&
               y.Methods != null &&
               x.Methods.SequenceEqual(y.Methods);
    }
}
