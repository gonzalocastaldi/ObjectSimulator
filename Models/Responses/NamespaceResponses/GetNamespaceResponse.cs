using Models.Responses.ClassResponses;
using Models.Responses.InterfaceResponses;

namespace Models.Responses.NamespaceResponses;

public class GetNamespaceResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }

    public required string? Parent { get; set; }

    public List<CreateNamespaceResponse>? Children { get; set; }
    public List<GetClassResponse>? Classes { get; set; }
    public List<GetInterfaceResponse>? Interfaces { get; set; }
}
