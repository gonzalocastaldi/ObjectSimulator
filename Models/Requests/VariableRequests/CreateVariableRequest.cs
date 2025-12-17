namespace Models.Requests.VariableRequests;

public class CreateVariableRequest
{
    public required string Name { get; set; }
    public required string Type { get; set; }
    public required string Instance { get; set; }
    public required string AccessModifier { get; set; }
}
