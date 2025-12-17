using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.InterfaceRequests;
using Models.Responses.InterfaceResponses;
using Moq;
using ObjectSimulator.Controllers;

namespace WebApiTest.Controllers;

[TestClass]
public class InterfaceControllerTest
{
    private Mock<IInterfaceAdapter>? _interfaceAdapter;
    private InterfaceController? _interfaceController;

    [TestInitialize]
    public void Initialize()
    {
        _interfaceAdapter = new Mock<IInterfaceAdapter>(MockBehavior.Strict);
        _interfaceController = new InterfaceController(_interfaceAdapter.Object);
    }

    #region GetAllInterfaces Tests

    [TestMethod]
    public void GetAllInterfaces_ShouldReturnOkObjectResult_WithListOfInterfaces()
    {
        var interfaces = new List<GetInterfaceResponse>
        {
            new GetInterfaceResponse
            {
                Id = Guid.NewGuid(),
                Name = "ITest1",
                InterfaceMethods = [],
                InterfaceNamespace = "TestNamespace"
            },
            new GetInterfaceResponse { Id = Guid.NewGuid(), Name = "ITest2", InterfaceMethods = [], InterfaceNamespace = "TestNamespace" }
        };

        _interfaceAdapter!.Setup(adapter => adapter.GetAllInterfaces())
            .Returns(interfaces);

        var result = _interfaceController!.GetAllInterfaces();

        Assert.IsNotNull(result);
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult!.StatusCode);

        var returnedInterfaces = okResult.Value as List<GetInterfaceResponse>;
        Assert.IsNotNull(returnedInterfaces);
        Assert.AreEqual(2, returnedInterfaces!.Count);

        _interfaceAdapter.Verify(adapter => adapter.GetAllInterfaces(), Times.Once);
    }

    [TestMethod]
    public void GetAllInterfaces_WhenEmptyList_ShouldReturnOkWithEmptyList()
    {
        var emptyInterfaces = new List<GetInterfaceResponse>();

        _interfaceAdapter!.Setup(adapter => adapter.GetAllInterfaces())
            .Returns(emptyInterfaces);

        var result = _interfaceController!.GetAllInterfaces();

        Assert.IsNotNull(result);
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult!.StatusCode);

        var returnedInterfaces = okResult.Value as List<GetInterfaceResponse>;
        Assert.IsNotNull(returnedInterfaces);
        Assert.AreEqual(0, returnedInterfaces!.Count);

        _interfaceAdapter.Verify(adapter => adapter.GetAllInterfaces(), Times.Once);
    }

    #endregion

    #region GetInterfaceById Tests

    [TestMethod]
    public void GetInterfaceById_WhenInterfaceExists_ShouldReturnOkWithInterface()
    {
        var interfaceId = Guid.NewGuid();
        var interfaceResponse = new GetInterfaceResponse
        {
            Id = interfaceId,
            Name = "ITestInterface",
            InterfaceMethods = [],
            InterfaceNamespace = "TestNamespace",
        };

        _interfaceAdapter!.Setup(adapter => adapter.GetInterfaceById(interfaceId))
            .Returns(interfaceResponse);

        var result = _interfaceController!.GetInterfaceById(interfaceId);

        Assert.IsNotNull(result);
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult!.StatusCode);

        var returnedInterface = okResult.Value as GetInterfaceResponse;
        Assert.IsNotNull(returnedInterface);
        Assert.AreEqual(interfaceId, returnedInterface!.Id);
        Assert.AreEqual("ITestInterface", returnedInterface.Name);

        _interfaceAdapter.Verify(adapter => adapter.GetInterfaceById(interfaceId), Times.Once);
    }

    #endregion

    #region CreateInterface Tests

    [TestMethod]
    public void CreateInterface_WithValidRequest_ShouldReturnCreatedWithInterface()
    {
        var interfaceId = Guid.NewGuid();
        var createRequest = new CreateInterfaceRequest
        {
            Name = "ITestInterface",
            InterfaceMethods = [],
            Namespace = "TestNamespace",
        };

        var createResponse = new CreateInterfaceResponse { Id = interfaceId };

        _interfaceAdapter!.Setup(adapter => adapter.CreateInterface(createRequest))
            .Returns(createResponse);

        var result = _interfaceController!.CreateInterface(createRequest);

        Assert.IsNotNull(result);
        var createdResult = result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
        Assert.AreEqual(201, createdResult!.StatusCode);

        Assert.AreEqual("CreateInterface", createdResult.ActionName);

        Assert.IsTrue(createdResult.RouteValues!.ContainsKey("id"));
        Assert.AreEqual(interfaceId, createdResult.RouteValues["id"]);

        var returnedResponse = createdResult.Value as CreateInterfaceResponse;
        Assert.IsNotNull(returnedResponse);
        Assert.AreEqual(interfaceId, returnedResponse!.Id);

        _interfaceAdapter.Verify(adapter => adapter.CreateInterface(createRequest), Times.Once);
    }

    #endregion

    #region DeleteInterface Tests

    [TestMethod]
    public void DeleteInterface_WithValidId_ShouldReturnOkWithSuccessMessage()
    {
        var interfaceId = Guid.NewGuid();
        _interfaceAdapter!.Setup(adapter => adapter.DeleteInterface(interfaceId));

        var result = _interfaceController!.DeleteInterface(interfaceId);

        Assert.IsNotNull(result);
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult!.StatusCode);

        Assert.AreEqual("Interface deleted correctly.", okResult.Value);

        _interfaceAdapter.Verify(adapter => adapter.DeleteInterface(interfaceId), Times.Once);
    }

    #endregion
}
