namespace Models.Requests.NamespaceRequests;

public class CreateNamespaceRequest
{
    public required string Name { get; set; }

    public string? Parent { get; set; }
}
