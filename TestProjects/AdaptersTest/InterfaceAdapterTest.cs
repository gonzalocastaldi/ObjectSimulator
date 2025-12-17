using Adapter;
using Domain;
using Domain.CustomExceptions;
using IAdapter;
using IServiceLogic;
using Models.Requests.InterfaceRequests;
using Models.Responses.InterfaceResponses;
using Moq;

namespace AdaptersTest;

[TestClass]
public class InterfaceAdapterTest
{
    private Mock<IInterfaceService>? _interfaceService;
    private Mock<IObjectAdapter>? _objectAdapter;
    private IInterfaceAdapter? _interfaceAdapter;

    [TestInitialize]
    public void Initialize()
    {
        _interfaceService = new Mock<IInterfaceService>(MockBehavior.Strict);
        _objectAdapter = new Mock<IObjectAdapter>(MockBehavior.Strict);
        _interfaceAdapter = new InterfaceAdapter(_interfaceService.Object, _objectAdapter.Object);
    }

    #region GetAllInterfaces Tests

    [TestMethod]
    public void GetAllInterfaces_WhenInterfacesExist_ShouldReturnListOfInterfaces()
    {
        var mockInterfaces = new List<Interface>
        {
            new Interface { Id = Guid.NewGuid(), Name = "ITest1" },
            new Interface { Id = Guid.NewGuid(), Name = "ITest2" }
        };

        var mockResponses = new List<GetInterfaceResponse>
        {
            new () { Id = mockInterfaces[0].Id, Name = "ITest1", InterfaceMethods = [], InterfaceNamespace = "TestNamespace" },
            new() { Id = mockInterfaces[1].Id, Name = "ITest2", InterfaceMethods = [], InterfaceNamespace = "TestNamespace" }
        };

        _interfaceService!.Setup(service => service.GetAllInterfaces())
            .Returns(mockInterfaces);

        for(var i = 0; i < mockInterfaces.Count; i++)
        {
            var mockInterface = mockInterfaces[i];
            var mockResponse = mockResponses[i];

            _objectAdapter!.Setup(adapter => adapter.ConvertInterfaceToGetInterfaceResponse(mockInterface))
                .Returns(mockResponse);
        }

        var result = _interfaceAdapter!.GetAllInterfaces();

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(mockResponses[0].Id, result[0].Id);
        Assert.AreEqual(mockResponses[1].Id, result[1].Id);

        _interfaceService.Verify(service => service.GetAllInterfaces(), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertInterfaceToGetInterfaceResponse(It.IsAny<Interface>()), Times.Exactly(2));
    }

    [TestMethod]
    public void GetAllInterfaces_WhenServiceThrowsInvalidInterfaceException_ShouldPropagateException()
    {
        _interfaceService!.Setup(service => service.GetAllInterfaces())
            .Throws(new InvalidInterfaceException("Test exception"));

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceAdapter!.GetAllInterfaces());
        _interfaceService.Verify(service => service.GetAllInterfaces(), Times.Once);
    }

    [TestMethod]
    public void GetAllInterfaces_WhenServiceThrowsObjectNotFoundException_ShouldPropagateException()
    {
        _interfaceService!.Setup(service => service.GetAllInterfaces())
            .Throws(new ObjectNotFoundException("Test exception"));

        Assert.ThrowsException<ObjectNotFoundException>(() => _interfaceAdapter!.GetAllInterfaces());
        _interfaceService.Verify(service => service.GetAllInterfaces(), Times.Once);
    }

    [TestMethod]
    public void GetAllInterfaces_WhenServiceThrowsGenericException_ShouldThrowUnknownAdapterException()
    {
        _interfaceService!.Setup(service => service.GetAllInterfaces())
            .Throws(new Exception("Test exception"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _interfaceAdapter!.GetAllInterfaces());
        Assert.IsTrue(exception.Message.Contains("Error al obtener todas las interfaces"));
        _interfaceService.Verify(service => service.GetAllInterfaces(), Times.Once);
    }

    #endregion

    #region GetInterfaceById Tests

    [TestMethod]
    public void GetInterfaceById_WhenInterfaceExists_ShouldReturnInterface()
    {
        var interfaceId = Guid.NewGuid();
        var mockInterface = new Interface { Id = interfaceId, Name = "ITestInterface" };
        var mockResponse = new GetInterfaceResponse { Id = interfaceId, Name = "ITestInterface", InterfaceMethods = [], InterfaceNamespace = "TestNamespace" };

        _interfaceService!.Setup(service => service.GetInterfaceById(interfaceId))
            .Returns(mockInterface);

        _objectAdapter!.Setup(adapter => adapter.ConvertInterfaceToGetInterfaceResponse(mockInterface))
            .Returns(mockResponse);

        var result = _interfaceAdapter!.GetInterfaceById(interfaceId);

        Assert.IsNotNull(result);
        Assert.AreEqual(interfaceId, result.Id);
        Assert.AreEqual("ITestInterface", result.Name);

        _interfaceService.Verify(service => service.GetInterfaceById(interfaceId), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertInterfaceToGetInterfaceResponse(mockInterface), Times.Once);
    }

    [TestMethod]
    public void GetInterfaceById_WhenServiceThrowsInvalidInterfaceException_ShouldPropagateException()
    {
        var interfaceId = Guid.NewGuid();
        _interfaceService!.Setup(service => service.GetInterfaceById(interfaceId))
            .Throws(new InvalidInterfaceException("Test exception"));

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceAdapter!.GetInterfaceById(interfaceId));
        _interfaceService.Verify(service => service.GetInterfaceById(interfaceId), Times.Once);
    }

    [TestMethod]
    public void GetInterfaceById_WhenServiceThrowsObjectNotFoundException_ShouldPropagateException()
    {
        var interfaceId = Guid.NewGuid();
        _interfaceService!.Setup(service => service.GetInterfaceById(interfaceId))
            .Throws(new ObjectNotFoundException("Test exception"));

        Assert.ThrowsException<ObjectNotFoundException>(() => _interfaceAdapter!.GetInterfaceById(interfaceId));
        _interfaceService.Verify(service => service.GetInterfaceById(interfaceId), Times.Once);
    }

    [TestMethod]
    public void GetInterfaceById_WhenServiceThrowsGenericException_ShouldThrowUnknownAdapterException()
    {
        var interfaceId = Guid.NewGuid();
        _interfaceService!.Setup(service => service.GetInterfaceById(interfaceId))
            .Throws(new Exception("Test exception"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _interfaceAdapter!.GetInterfaceById(interfaceId));
        Assert.IsTrue(exception.Message.Contains($"Error al obtener la interfaz con ID {interfaceId}"));
        _interfaceService.Verify(service => service.GetInterfaceById(interfaceId), Times.Once);
    }

    #endregion

    #region CreateInterface Tests

    [TestMethod]
    public void CreateInterface_WhenRequestIsValid_ShouldReturnCreatedInterfaceResponse()
    {
        var interfaceRequest = new CreateInterfaceRequest
        {
            Name = "ITestInterface",
            InterfaceMethods = [],
            Namespace = "TestNamespace"
        };

        var domainInterface = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "ITestInterface",
            InterfaceMethods = [],
            InterfaceNamespace = new Namespace
            {
                Name = "TestNamespace",
            }
        };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateInterfaceRequestToInterface(interfaceRequest))
            .Returns(domainInterface);

        _interfaceService!.Setup(service => service.CreateInterface(domainInterface));

        var result = _interfaceAdapter!.CreateInterface(interfaceRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(domainInterface.Id, result.Id);

        _objectAdapter.Verify(adapter => adapter.ConvertCreateInterfaceRequestToInterface(interfaceRequest), Times.Once);
        _interfaceService.Verify(service => service.CreateInterface(domainInterface), Times.Once);
    }

    [TestMethod]
    public void CreateInterface_WhenServiceThrowsInvalidInterfaceException_ShouldPropagateException()
    {
        var interfaceRequest = new CreateInterfaceRequest
        {
            Name = "ITestInterface",
            InterfaceMethods = [],
            Namespace = "TestNamespace",
        };

        var domainInterface = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "ITestInterface"
        };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateInterfaceRequestToInterface(interfaceRequest))
            .Returns(domainInterface);

        _interfaceService!.Setup(service => service.CreateInterface(domainInterface))
            .Throws(new InvalidInterfaceException("Test exception"));

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceAdapter!.CreateInterface(interfaceRequest));

        _objectAdapter.Verify(adapter => adapter.ConvertCreateInterfaceRequestToInterface(interfaceRequest), Times.Once);
        _interfaceService.Verify(service => service.CreateInterface(domainInterface), Times.Once);
    }

    [TestMethod]
    public void CreateInterface_WhenServiceThrowsRepeatedObjectException_ShouldPropagateException()
    {
        var interfaceRequest = new CreateInterfaceRequest
        {
            Name = "ITestInterface",
            InterfaceMethods = [],
            Namespace = "TestNamespace",
        };

        var domainInterface = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "ITestInterface"
        };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateInterfaceRequestToInterface(interfaceRequest))
            .Returns(domainInterface);

        _interfaceService!.Setup(service => service.CreateInterface(domainInterface))
            .Throws(new RepeatedObjectException());

        Assert.ThrowsException<RepeatedObjectException>(() => _interfaceAdapter!.CreateInterface(interfaceRequest));

        _objectAdapter.Verify(adapter => adapter.ConvertCreateInterfaceRequestToInterface(interfaceRequest), Times.Once);
        _interfaceService.Verify(service => service.CreateInterface(domainInterface), Times.Once);
    }

    [TestMethod]
    public void CreateInterface_WhenServiceThrowsGenericException_ShouldThrowUnknownAdapterException()
    {
        var interfaceRequest = new CreateInterfaceRequest
        {
            Name = "ITestInterface",
            InterfaceMethods = [],
            Namespace = "TestNamespace",
        };

        var domainInterface = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "ITestInterface"
        };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateInterfaceRequestToInterface(interfaceRequest))
            .Returns(domainInterface);

        _interfaceService!.Setup(service => service.CreateInterface(domainInterface))
            .Throws(new Exception("Test exception"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _interfaceAdapter!.CreateInterface(interfaceRequest));
        Assert.IsTrue(exception.Message.Contains("Error al crear la interfaz"));

        _objectAdapter.Verify(adapter => adapter.ConvertCreateInterfaceRequestToInterface(interfaceRequest), Times.Once);
        _interfaceService.Verify(service => service.CreateInterface(domainInterface), Times.Once);
    }

    #endregion

    #region DeleteInterface Tests

    [TestMethod]
    public void DeleteInterface_WhenIdIsValid_ShouldDeleteInterface()
    {
        var interfaceId = Guid.NewGuid();
        _interfaceService!.Setup(service => service.DeleteInterface(interfaceId));

        _interfaceAdapter!.DeleteInterface(interfaceId);

        _interfaceService.Verify(service => service.DeleteInterface(interfaceId), Times.Once);
    }

    [TestMethod]
    public void DeleteInterface_WhenServiceThrowsInvalidInterfaceException_ShouldPropagateException()
    {
        var interfaceId = Guid.NewGuid();
        _interfaceService!.Setup(service => service.DeleteInterface(interfaceId))
            .Throws(new InvalidInterfaceException("Test exception"));

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceAdapter!.DeleteInterface(interfaceId));

        _interfaceService.Verify(service => service.DeleteInterface(interfaceId), Times.Once);
    }

    [TestMethod]
    public void DeleteInterface_WhenServiceThrowsObjectNotFoundException_ShouldPropagateException()
    {
        var interfaceId = Guid.NewGuid();
        _interfaceService!.Setup(service => service.DeleteInterface(interfaceId))
            .Throws(new ObjectNotFoundException("Test exception"));

        Assert.ThrowsException<ObjectNotFoundException>(() => _interfaceAdapter!.DeleteInterface(interfaceId));

        _interfaceService.Verify(service => service.DeleteInterface(interfaceId), Times.Once);
    }

    [TestMethod]
    public void DeleteInterface_WhenServiceThrowsGenericException_ShouldThrowUnknownAdapterException()
    {
        var interfaceId = Guid.NewGuid();
        _interfaceService!.Setup(service => service.DeleteInterface(interfaceId))
            .Throws(new Exception("Test exception"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _interfaceAdapter!.DeleteInterface(interfaceId));
        Assert.IsTrue(exception.Message.Contains($"Error al eliminar la interfaz con ID {interfaceId}"));

        _interfaceService.Verify(service => service.DeleteInterface(interfaceId), Times.Once);
    }

    #endregion

    [TestMethod]
    public void CreateInterface_WhenObjectAdapterThrowsGenericException_ShouldThrowUnknownAdapterException()
    {
        var request = new CreateInterfaceRequest
        {
            Name = "NewInterface",
            InterfaceMethods = [],
            Namespace = "FaultyNamespace"
        };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateInterfaceRequestToInterface(request))
            .Throws(new Exception("Conversion failure"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _interfaceAdapter!.CreateInterface(request));
        Assert.IsTrue(exception.Message.Contains("Error al crear la interfaz: Conversion failure"));
    }

    [TestMethod]
    public void GetInterfaceById_WhenObjectAdapterThrowsException_ShouldThrowUnknownAdapterException()
    {
        var id = Guid.NewGuid();
        var mockInterface = new Interface { Id = id, Name = "BrokenInterface" };
        _interfaceService!.Setup(service => service.GetInterfaceById(id)).Returns(mockInterface);
        _objectAdapter!.Setup(adapter => adapter.ConvertInterfaceToGetInterfaceResponse(mockInterface))
            .Throws(new Exception("Mapping error"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _interfaceAdapter!.GetInterfaceById(id));
        Assert.IsTrue(exception.Message.Contains($"Error al obtener la interfaz con ID {id}: Mapping error"));
    }
}
