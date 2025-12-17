namespace Models.Responses.VariableResponses;

public class GetVariableResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Type { get; set; }
    public required string Instance { get; set; }
}
