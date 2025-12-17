using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Responses.VariableResponses;
using Moq;
using ObjectSimulator.Controllers;

namespace WebApiTest.Controllers;

[TestClass]
public class VariableControllerTest
{
    private VariableController? _variableController;
    private Mock<IVariableAdapter>? _variableAdapterMock;

    [TestInitialize]
    public void Initialize()
    {
        _variableAdapterMock = new Mock<IVariableAdapter>(MockBehavior.Strict);
        _variableController = new VariableController(_variableAdapterMock.Object);
    }

    [TestMethod]
    public void GetAllVariables_ShouldReturnOkWithVariables()
    {
        var variables = new List<GetVariableResponse>
        {
            new GetVariableResponse
            {
                Id = Guid.NewGuid(), Name = "Variable1", Type = "TestClass", Instance = "TestInstance"
            },
            new GetVariableResponse
            {
                Id = Guid.NewGuid(), Name = "Variable2", Type = "TestClass", Instance = "TestInstance"
            }
        };
        _variableAdapterMock.Setup(adapter => adapter.GetAllVariables()).Returns(variables);

        var result = _variableController.GetAllVariables() as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        CollectionAssert.AreEqual(variables, result.Value as List<GetVariableResponse>);
    }

    [TestMethod]
    public void GetVariableById_WhenVariableExists_ShouldReturnOkWithVariable()
    {
        var variableId = Guid.NewGuid();
        var variable = new GetVariableResponse
        {
            Id = variableId,
            Name = "Variable1",
            Type = "TestClass",
            Instance = "TestInstance"
        };
        _variableAdapterMock.Setup(adapter => adapter.GetVariableById(variableId)).Returns(variable);

        var result = _variableController.GetVariableById(variableId) as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        Assert.AreEqual(variable, result.Value);
    }
}
