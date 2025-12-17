namespace Models.Requests.MethodExecutionRequests;

public class ExecutionRequest
{
    public required string ReferenceType { get; set; }
    public required string ObjectToCreateType { get; set; }
    public required string ReferenceMethodToExecute { get; set; }
}
