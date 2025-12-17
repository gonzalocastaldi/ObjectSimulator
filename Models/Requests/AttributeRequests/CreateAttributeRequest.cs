namespace Models.Requests.AttributeRequests;

public class CreateAttributeRequest
{
    public required string Name { get; set; }
    public required string Type { get; set; }
    public required string Instance { get; set; }
    public required string AccessModifier { get; set; }
}
