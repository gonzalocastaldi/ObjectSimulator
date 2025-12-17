using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Responses.ParameterResponses;
using Moq;
using ObjectSimulator.Controllers;

namespace WebApiTest.Controllers;

[TestClass]
public class ParameterControllerTest
{
    private ParameterController? _parameterController;
    private Mock<IParameterAdapter>? _parameterAdapterMock;

    [TestInitialize]
    public void Initialize()
    {
        _parameterAdapterMock = new Mock<IParameterAdapter>(MockBehavior.Strict);
        _parameterController = new ParameterController(_parameterAdapterMock.Object);
    }

    [TestMethod]
    public void GetAllParameters_ShouldReturnOkWithParameters()
    {
        var parameters = new List<GetParameterResponse>
        {
            new GetParameterResponse
            {
                Id = Guid.NewGuid(),
                Name = null,
                Type = null,
                Instance = null
            },
            new GetParameterResponse
            {
                Id = Guid.NewGuid(),
                Name = null,
                Type = null,
                Instance = null
            }
        };
        _parameterAdapterMock.Setup(adapter => adapter.GetAllParameters()).Returns(parameters);

        var controller = new ParameterController(_parameterAdapterMock.Object);

        var result = controller.GetAllParameters() as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        CollectionAssert.AreEqual(parameters, result.Value as List<GetParameterResponse>);
    }

    [TestMethod]
    public void GetParameterById_WhenParameterExists_ShouldReturnOkWithParameter()
    {
        var parameterId = Guid.NewGuid();
        var parameter = new GetParameterResponse
        {
            Id = parameterId,
            Name = null,
            Type = null,
            Instance = null
        };

        _parameterAdapterMock.Setup(adapter => adapter.GetParameterById(parameterId)).Returns(parameter);

        var result = _parameterController.GetParameterById(parameterId) as OkObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(200, result.StatusCode);
        Assert.AreEqual(parameter, result.Value);
    }
}
