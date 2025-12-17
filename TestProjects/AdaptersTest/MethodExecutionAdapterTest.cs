using Adapter;
using IServiceLogic;
using Models.Requests.MethodExecutionRequests;
using Models.Responses.MethodExecutionResponse;
using Moq;

namespace AdaptersTest;

[TestClass]
public class MethodExecutionAdapterTest
{
    private MethodExecutionAdapter? _methodExecutionAdapter;
    private Mock<IMethodExecutionService>? _methodExecutionMock;

    [TestInitialize]
    public void Initialize()
    {
        _methodExecutionMock = new Mock<IMethodExecutionService>(MockBehavior.Strict);
        _methodExecutionAdapter = new MethodExecutionAdapter(_methodExecutionMock.Object);
    }

    [TestMethod]
    public void ExecuteMethod_ValidRequest_ShouldReturnExecutionResponse()
    {
        var executionRequest = new ExecutionRequest
        {
            ReferenceType = "ClassA",
            ObjectToCreateType = "ClassB",
            ReferenceMethodToExecute = "MethodA(param1:Type1, param2:Type2)"
        };

        var expectedResponse = new ExecutionResponse
        {
            Response = "ClassA.MethodA(Type1, Type2) -> ClassB.MethodA(Type1, Type2)"
        };

        _methodExecutionMock
            .Setup(m => m.CreateMethodExecution(
                executionRequest.ReferenceType,
                executionRequest.ObjectToCreateType,
                executionRequest.ReferenceMethodToExecute))
            .Returns(expectedResponse);

        var result = _methodExecutionAdapter.ExecuteMethod(executionRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedResponse.Response, result.Response);
        _methodExecutionMock.Verify(m => m.CreateMethodExecution(
            executionRequest.ReferenceType,
            executionRequest.ObjectToCreateType,
            executionRequest.ReferenceMethodToExecute), Times.Once);
    }
}
