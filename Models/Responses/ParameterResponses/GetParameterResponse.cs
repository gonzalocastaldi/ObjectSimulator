namespace Models.Responses.ParameterResponses;

public class GetParameterResponse
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Type { get; set; }

    public required string Instance { get; set; }
}
