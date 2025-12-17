namespace Models.Requests.ParameterRequests;

public class CreateParameterRequest
{
    public required string Name { get; set; }
    public required string Type { get; set; }

    public required string Instance { get; set; }
}
