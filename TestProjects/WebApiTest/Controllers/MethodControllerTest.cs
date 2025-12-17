using Domain.Enums;
using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.MethodRequests;
using Models.Responses.MethodResponses;
using Moq;
using ObjectSimulator.Controllers;

namespace WebApiTest.Controllers;

[TestClass]
public class MethodControllerTest
{
    private MethodController? _methodController;
    private Mock<IMethodAdapter>? _methodAdapterMock;

    [TestInitialize]
    public void Initialize()
    {
        _methodAdapterMock = new Mock<IMethodAdapter>(MockBehavior.Strict);
        _methodController = new MethodController(_methodAdapterMock.Object);
    }

    [TestMethod]
    public void GetAllMethods_WhenCalled_ShouldReturnOkWithMethods()
    {
        var expectedMethods = new List<GetMethodResponse>
        {
            new GetMethodResponse
            {
                Id = Guid.NewGuid(),
                Name = "Method2",
                ReturnType = "int",
                IsAbstract = false,
                IsSealed = false,
                AccessModifier = AccessType.Public
            },
            new GetMethodResponse
            {
                Id = Guid.NewGuid(),
                Name = "Method1",
                ReturnType = "void",
                IsAbstract = false,
                IsSealed = false,
                AccessModifier = AccessType.Public
            }
        };

        _methodAdapterMock!.Setup(adapter => adapter.GetAllMethods()).Returns(expectedMethods);

        var result = _methodController!.GetAllMethods();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedMethods, okResult.Value);

        _methodAdapterMock.Verify(adapter => adapter.GetAllMethods(), Times.Once);
    }

    [TestMethod]
    public void GetAllMethods_WhenNoMethodsExist_ShouldReturnOkWithEmptyList()
    {
        var expectedMethods = new List<GetMethodResponse>();

        _methodAdapterMock!.Setup(adapter => adapter.GetAllMethods()).Returns(expectedMethods);

        var result = _methodController!.GetAllMethods();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedMethods, okResult.Value);

        _methodAdapterMock.Verify(adapter => adapter.GetAllMethods(), Times.Once);
    }

    [TestMethod]
    public void GetMethodById_WhenMethodExists_ShouldReturnOkWithMethod()
    {
        var methodId = Guid.NewGuid();
        var expectedMethod = new GetMethodResponse
        {
            Id = methodId,
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public
        };

        _methodAdapterMock!.Setup(adapter => adapter.GetMethodById(methodId)).Returns(expectedMethod);

        var result = _methodController!.GetMethodById(methodId);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedMethod, okResult.Value);

        _methodAdapterMock.Verify(adapter => adapter.GetMethodById(methodId), Times.Once);
    }

    [TestMethod]
    public void GetMethodById_WhenMethodDoesNotExist_ShouldReturnNotFound()
    {
        var methodId = Guid.NewGuid();

        _methodAdapterMock!.Setup(adapter => adapter.GetMethodById(methodId)).Throws(new KeyNotFoundException("Method not found"));

        var exception = Assert.ThrowsException<KeyNotFoundException>(() => _methodController!.GetMethodById(methodId));
        Assert.AreEqual("Method not found", exception.Message);

        _methodAdapterMock.Verify(adapter => adapter.GetMethodById(methodId), Times.Once);
    }

    [TestMethod]
    public void CreateMethod_WhenRequestIsValid_ShouldReturnCreatedAtAction()
    {
        var classId = Guid.NewGuid();
        var request = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
        };

        var expectedResponse = new CreateMethodResponse
        {
            Id = Guid.NewGuid(),
        };

        _methodAdapterMock!.Setup(adapter => adapter.CreateMethod(request, classId)).Returns(expectedResponse);

        var result = _methodController!.CreateMethod(request, classId);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var createdResult = result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
        Assert.AreEqual(nameof(_methodController.CreateMethod), createdResult.ActionName);
        Assert.AreEqual(expectedResponse.Id, ((CreateMethodResponse)createdResult.Value!).Id);
        Assert.AreEqual(expectedResponse, createdResult.Value);

        _methodAdapterMock.Verify(adapter => adapter.CreateMethod(request, classId), Times.Once);
    }

    [TestMethod]
    public void CreateMethod_WhenAdapterThrowsException_ShouldThrowException()
    {
        var classId = Guid.NewGuid();
        var request = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
        };

        _methodAdapterMock!.Setup(adapter => adapter.CreateMethod(request, classId))
            .Throws(new InvalidOperationException("Error creating method"));

        var exception = Assert.ThrowsException<InvalidOperationException>(() => _methodController!.CreateMethod(request, classId));
        Assert.AreEqual("Error creating method", exception.Message);

        _methodAdapterMock.Verify(adapter => adapter.CreateMethod(request, classId), Times.Once);
    }

    [TestMethod]
    public void DeleteMethod_WhenMethodExists_ShouldReturnOkMessage()
    {
        var methodId = Guid.NewGuid();

        _methodAdapterMock!.Setup(adapter => adapter.DeleteMethod(methodId));

        var result = _methodController!.DeleteMethod(methodId);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual("Method deleted correctly.", okResult.Value);
        _methodAdapterMock.Verify(adapter => adapter.DeleteMethod(methodId), Times.Once);
    }

    [TestMethod]
    public void DeleteMethod_WhenAdapterThrowsException_ShouldThrowException()
    {
        var methodId = Guid.NewGuid();

        _methodAdapterMock!.Setup(adapter => adapter.DeleteMethod(methodId))
            .Throws(new KeyNotFoundException("Method not found"));

        var exception = Assert.ThrowsException<KeyNotFoundException>(() => _methodController!.DeleteMethod(methodId));
        Assert.AreEqual("Method not found", exception.Message);

        _methodAdapterMock.Verify(adapter => adapter.DeleteMethod(methodId), Times.Once);
    }
}
