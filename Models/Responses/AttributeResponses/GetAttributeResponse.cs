using Domain.Enums;

namespace Models.Responses.AttributeResponses;

public class GetAttributeResponse
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Type { get; set; }
    public required string Instance { get; set; }
    public required AccessType AccessModifier { get; set; }
}
