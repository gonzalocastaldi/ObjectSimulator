using Models.Requests.MethodExecutionRequests;
using Models.Responses.MethodExecutionResponse;

namespace IAdapter;

public interface IMethodExecutionAdapter
{
    public ExecutionResponse ExecuteMethod(ExecutionRequest executionRequest);
}
