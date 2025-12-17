using Models.Responses.MethodExecutionResponse;

namespace IServiceLogic;

public interface IMethodExecutionService
{
    public ExecutionResponse CreateMethodExecution(string referenceType, string objectToCreateType, string referenceMethodToExecute);
}
