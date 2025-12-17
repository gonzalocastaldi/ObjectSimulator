namespace Models.Requests.AttributeRequests;

public class UpdateAttributeRequest
{
    public string? Name { get; set; }
    public string? Type { get; set; }
    public string? Instance { get; set; }
    public string? AccessModifier { get; set; }
}
