using IAdapter;
using IServiceLogic;
using Models.Requests.MethodExecutionRequests;
using Models.Responses.MethodExecutionResponse;

namespace Adapter;

public class MethodExecutionAdapter(IMethodExecutionService methodExecution) : IMethodExecutionAdapter
{
    private readonly IMethodExecutionService _methodExecution = methodExecution;
    public ExecutionResponse ExecuteMethod(ExecutionRequest executionRequest)
    {
        return _methodExecution.CreateMethodExecution(executionRequest.ReferenceType, executionRequest.ObjectToCreateType, executionRequest.ReferenceMethodToExecute);
    }
}
