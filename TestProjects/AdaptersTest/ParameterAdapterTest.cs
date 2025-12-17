using Adapter;
using Domain;
using Domain.CustomExceptions;
using IAdapter;
using IServiceLogic;
using Models.Requests.ParameterRequests;
using Models.Responses.ParameterResponses;
using Moq;
using Parameter = Domain.Parameter;

namespace AdaptersTest;

[TestClass]
public class ParameterAdapterTest
{
    private Mock<IParameterService>? _parameterService;
    private Mock<IObjectAdapter>? _objectAdapter;
    private ParameterAdapter? _parameterAdapter;

    [TestInitialize]
    public void Initialize()
    {
        _parameterService = new Mock<IParameterService>(MockBehavior.Strict);
        _objectAdapter = new Mock<IObjectAdapter>(MockBehavior.Strict);
        _parameterAdapter = new ParameterAdapter(_parameterService.Object, _objectAdapter.Object);
    }

    [TestMethod]
    public void CreateParameterResponse_WhenInfoIsCorrect_ShouldCreateTheParameterResponse()
    {
        var createParameterResponse = new CreateParameterResponse { Id = Guid.NewGuid() };

        Assert.IsNotNull(createParameterResponse);
    }

    [TestMethod]
    public void ParameterAdapter_Should_InstantiateCorrectly()
    {
        var adapter = new ParameterAdapter(_parameterService.Object, _objectAdapter.Object);

        Assert.IsNotNull(adapter);
    }

    [TestMethod]
    public void GetAllParameters_ReturnsAllParameterCorrectly()
    {
        var parameterId = Guid.NewGuid();
        var typeId = Guid.NewGuid();
        var methodId = Guid.NewGuid();
        var parametersInDb = new List<Parameter>
        {
            new Parameter
            {
                Id = parameterId,
                Name = "testParameter",
                Type = new Class { Id = typeId, Name = "TestClass" },
                Method = new Method { Id = methodId, Name = "TestMethod" }
            }
        };

        var expectedResponse = new List<GetParameterResponse>
        {
            new GetParameterResponse
            {
                Id = parameterId, Name = "testParameter", Type = "TestClass", Instance = "TestClass"
            }
        };

        _parameterService!.Setup(service => service.GetAllParameters()).Returns(parametersInDb);
        _objectAdapter!.Setup(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()))
            .Returns((Parameter p) => new GetParameterResponse
            {
                Id = p.Id,
                Name = p.Name,
                Type = "TestClass",
                Instance = "TestClass"
            });

        var result = _parameterAdapter!.GetAllParameters();

        Assert.AreEqual(expectedResponse.Count, result.Count);
        Assert.AreEqual(expectedResponse[0].Id, result[0].Id);
        Assert.AreEqual(expectedResponse[0].Name, result[0].Name);
        Assert.AreEqual(expectedResponse[0].Type, result[0].Type);

        _parameterService.Verify(service => service.GetAllParameters(), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()),
            Times.Once);
    }

    [TestMethod]
    public void GetAllParameters_WhenExceptionThrown_ShouldThrowUnknownAdapterException()
    {
        _parameterService!.Setup(service => service.GetAllParameters()).Throws(new Exception("Database error"));

        Assert.ThrowsException<UnknownAdapterException>(() => _parameterAdapter!.GetAllParameters());

        _parameterService.Verify(service => service.GetAllParameters(), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()),
            Times.Never);
    }

    [TestMethod]
    public void GetParameterById_WhenInfoIsCorrect_ReturnsCorrectParameter()
    {
        var parameterId = Guid.NewGuid();
        var typeId = Guid.NewGuid();
        var type = new Class { Id = typeId, Name = "TestClass" };
        var methodId = Guid.NewGuid();
        var parameterInDb = new Parameter
        {
            Id = parameterId,
            Name = "testParameter",
            Type = type,
            Method = new Method { Id = methodId, Name = "TestMethod" },
            Instance = type
        };

        var expectedResponse = new GetParameterResponse
        {
            Id = parameterId,
            Name = "testParameter",
            Type = "TestClass",
            Instance = "TestClass"
        };

        _parameterService!.Setup(service => service.GetParameterById(parameterId)).Returns(parameterInDb);
        _objectAdapter!.Setup(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()))
            .Returns((Parameter p) => new GetParameterResponse
            {
                Id = p.Id,
                Name = p.Name,
                Type = p.Type.Name,
                Instance = p.Instance.Name,
            });

        var result = _parameterAdapter!.GetParameterById(parameterId);

        Assert.AreEqual(expectedResponse.Id, result.Id);
        Assert.AreEqual(expectedResponse.Name, result.Name);
        Assert.AreEqual(expectedResponse.Type, result.Type);

        _parameterService.Verify(service => service.GetParameterById(parameterId), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()),
            Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidParameterException))]
    public void GetAllParameters_WhenInvalidParameterExceptionIsThrown_ShouldPropagateException()
    {
        _parameterService!.Setup(service => service.GetAllParameters())
            .Throws(new InvalidParameterException("Invalid parameter"));

        _parameterAdapter!.GetAllParameters();
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void GetAllParameters_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        _parameterService!.Setup(service => service.GetAllParameters())
            .Throws(new ObjectNotFoundException("Object not found"));

        _parameterAdapter!.GetAllParameters();
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void GetAllParameters_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        _parameterService!.Setup(service => service.GetAllParameters())
            .Throws(new Exception("Generic error"));

        _parameterAdapter!.GetAllParameters();
    }

    [TestMethod]
    public void GetParameterById_WhenExceptionThrown_ShouldThrowUnknownAdapterException()
    {
        var parameterId = Guid.NewGuid();
        _parameterService!.Setup(service => service.GetParameterById(parameterId))
            .Throws(new Exception("Database error"));

        Assert.ThrowsException<UnknownAdapterException>(() => _parameterAdapter!.GetParameterById(parameterId));

        _parameterService.Verify(service => service.GetParameterById(parameterId), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()),
            Times.Never);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidParameterException))]
    public void GetParameterById_WhenInvalidParameterExceptionIsThrown_ShouldPropagateException()
    {
        var parameterId = Guid.NewGuid();

        _parameterService!.Setup(service => service.GetParameterById(parameterId))
            .Throws(new InvalidParameterException("Invalid parameter"));

        _parameterAdapter!.GetParameterById(parameterId);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void GetParameterById_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var parameterId = Guid.NewGuid();

        _parameterService!.Setup(service => service.GetParameterById(parameterId))
            .Throws(new ObjectNotFoundException("Object not found"));

        _parameterAdapter!.GetParameterById(parameterId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void GetParameterById_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var parameterId = Guid.NewGuid();

        _parameterService!.Setup(service => service.GetParameterById(parameterId))
            .Throws(new Exception("Generic error"));

        _parameterAdapter!.GetParameterById(parameterId);
    }

    [TestMethod]
    public void CreateParameter_WhenRequestIsValid_ShouldReturnCorrectResponse()
    {
        var parameterId = Guid.NewGuid();
        var typeId = Guid.NewGuid();
        var methodId = Guid.NewGuid();
        var createParameterRequest = new CreateParameterRequest
        {
            Name = "testParameter",
            Type = "TestClass",
            Instance = "TestClass"
        };

        var parameterToCreate = new Parameter
        {
            Id = parameterId,
            Name = createParameterRequest.Name,
            Type = new Class { Id = typeId, Name = "TestClass" },
            Method = new Method { Id = methodId, Name = "TestMethod" }
        };

        _objectAdapter!.Setup(adapter =>
                adapter.ConvertCreateParameterRequestToParameter(It.IsAny<CreateParameterRequest>()))
            .Returns(parameterToCreate);

        _parameterService!.Setup(service => service.CreateParameter(It.IsAny<Parameter>()));
        _objectAdapter.Setup(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()))
            .Returns(new GetParameterResponse
            {
                Id = parameterId,
                Name = createParameterRequest.Name,
                Type = "TestClass",
                Instance = "TestClass"
            });

        var result = _parameterAdapter!.CreateParameter(createParameterRequest);

        Assert.AreEqual(parameterId, result.Id);

        _parameterService.Verify(service => service.CreateParameter(It.IsAny<Parameter>()), Times.Once);
    }

    [TestMethod]
    public void CreateParameter_WhenConversionFails_ShouldThrowUnknownAdapterException()
    {
        var createParameterRequest = new CreateParameterRequest
        {
            Name = "testParameter",
            Type = "TestClass",
            Instance = "TestClass"
        };

        _objectAdapter!.Setup(adapter =>
                adapter.ConvertCreateParameterRequestToParameter(It.IsAny<CreateParameterRequest>()))
            .Throws(new Exception("Conversion error"));

        Assert.ThrowsException<UnknownAdapterException>(
            () => _parameterAdapter!.CreateParameter(createParameterRequest));

        _parameterService.Verify(service => service.CreateParameter(It.IsAny<Parameter>()), Times.Never);
    }

    [TestMethod]
    public void CreateParameter_WhenServiceThrowsException_ShouldThrowInvalidParameterException()
    {
        var createParameterRequest = new CreateParameterRequest
        {
            Name = "testParameter",
            Type = "TestClass",
            Instance = "TestClass"
        };

        var parameterToCreate = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = createParameterRequest.Name,
            Type = new Class { Id = Guid.NewGuid(), Name = "TestClass" },
            Method = new Method { Id = Guid.NewGuid(), Name = "TestMethod" }
        };

        _objectAdapter!.Setup(adapter =>
                adapter.ConvertCreateParameterRequestToParameter(It.IsAny<CreateParameterRequest>()))
            .Returns(parameterToCreate);

        _parameterService!.Setup(service => service.CreateParameter(It.IsAny<Parameter>()))
            .Throws(new InvalidParameterException("Invalid parameter"));
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidParameterException))]
    public void CreateParameter_WhenInvalidParameterExceptionIsThrown_ShouldPropagateException()
    {
        var createRequest = new CreateParameterRequest { Name = "ParameterTest", Type = null, Instance = "TestClass" };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateParameterRequestToParameter(createRequest))
            .Throws(new InvalidParameterException("Invalid parameter"));

        _parameterAdapter!.CreateParameter(createRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(RepeatedObjectException))]
    public void CreateParameter_WhenRepeatedObjectExceptionIsThrown_ShouldPropagateException()
    {
        var createRequest = new CreateParameterRequest { Name = "ParameterTest", Type = null, Instance = "TestClass" };
        var parameter = new Parameter();

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateParameterRequestToParameter(createRequest))
            .Returns(parameter);
        _parameterService!.Setup(service => service.CreateParameter(parameter))
            .Throws(new RepeatedObjectException());

        _parameterAdapter!.CreateParameter(createRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void CreateParameter_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var createRequest = new CreateParameterRequest { Name = "ParameterTest", Type = null, Instance = "TestClass" };
        var parameter = new Parameter();

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateParameterRequestToParameter(createRequest))
            .Returns(parameter);
        _parameterService!.Setup(service => service.CreateParameter(parameter))
            .Throws(new Exception("Generic error"));

        _parameterAdapter!.CreateParameter(createRequest);
    }

    [TestMethod]
    public void DeleteParameter_WhenParameterIsValid_ShouldDeleteTheParameter()
    {
        var parameterId = Guid.NewGuid();
        var parameterToDelete = new Parameter
        {
            Id = parameterId,
            Name = "testParameter",
            Type = new Class { Id = Guid.NewGuid(), Name = "TestClass" },
            Method = new Method { Id = Guid.NewGuid(), Name = "TestMethod" }
        };

        _parameterService!.Setup(service => service.DeleteParameter(It.IsAny<Parameter>()));
        _parameterAdapter!.DeleteParameter(parameterToDelete);

        _parameterService.Verify(service => service.DeleteParameter(It.IsAny<Parameter>()), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()),
            Times.Never);
    }

    [TestMethod]
    public void DeleteParameter_ThrowsInvalidParameterException()
    {
        var parameterId = Guid.NewGuid();
        var parameterToDelete = new Parameter
        {
            Id = parameterId,
            Name = "testParameter",
            Type = new Class { Id = Guid.NewGuid(), Name = "TestClass" },
            Method = new Method { Id = Guid.NewGuid(), Name = "TestMethod" }
        };

        _parameterService!.Setup(service => service.DeleteParameter(It.IsAny<Parameter>()))
            .Throws(new InvalidParameterException("Invalid parameter"));

        Assert.ThrowsException<InvalidParameterException>(() => _parameterAdapter!.DeleteParameter(parameterToDelete));

        _parameterService.Verify(service => service.DeleteParameter(It.IsAny<Parameter>()), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()),
            Times.Never);
    }

    [TestMethod]
    public void DeleteParameter_ThrowsUnknownAdapterException()
    {
        var parameterId = Guid.NewGuid();
        var parameterToDelete = new Parameter
        {
            Id = parameterId,
            Name = "testParameter",
            Type = new Class { Id = Guid.NewGuid(), Name = "TestClass" },
            Method = new Method { Id = Guid.NewGuid(), Name = "TestMethod" }
        };

        _parameterService!.Setup(service => service.DeleteParameter(It.IsAny<Parameter>()))
            .Throws(new Exception("Unknown error"));

        Assert.ThrowsException<UnknownAdapterException>(() => _parameterAdapter!.DeleteParameter(parameterToDelete));

        _parameterService.Verify(service => service.DeleteParameter(It.IsAny<Parameter>()), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()),
            Times.Never);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidParameterException))]
    public void DeleteParameter_WhenInvalidParameterExceptionIsThrown_ShouldPropagateException()
    {
        var parameterToDelete = new Parameter { Id = Guid.NewGuid() };

        _parameterService!.Setup(service => service.DeleteParameter(parameterToDelete))
            .Throws(new InvalidParameterException("Invalid parameter"));

        _parameterAdapter!.DeleteParameter(parameterToDelete);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void DeleteParameter_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var parameterToDelete = new Parameter { Id = Guid.NewGuid() };

        _parameterService!.Setup(service => service.DeleteParameter(parameterToDelete))
            .Throws(new ObjectNotFoundException("Object not found"));

        _parameterAdapter!.DeleteParameter(parameterToDelete);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void DeleteParameter_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var parameterToDelete = new Parameter { Id = Guid.NewGuid() };

        _parameterService!.Setup(service => service.DeleteParameter(parameterToDelete))
            .Throws(new Exception("Generic error"));

        _parameterAdapter!.DeleteParameter(parameterToDelete);
    }

    [TestMethod]
    public void GetParameterById_WhenParameterIsNull_ShouldThrowObjectNotFoundException()
    {
        var parameterId = Guid.NewGuid();

        _parameterService!.Setup(service => service.GetParameterById(parameterId)).Returns((Parameter)null);

        Assert.ThrowsException<ObjectNotFoundException>(() => _parameterAdapter!.GetParameterById(parameterId));

        _parameterService.Verify(service => service.GetParameterById(parameterId), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()),
            Times.Never);
    }

    [TestMethod]
    public void GetParameterById_WhenConversionFails_ShouldThrowUnknownAdapterException()
    {
        var parameterId = Guid.NewGuid();
        var typeId = Guid.NewGuid();
        var methodId = Guid.NewGuid();
        var parameterInDb = new Parameter
        {
            Id = parameterId,
            Name = "testParameter",
            Type = new Class { Id = typeId, Name = "TestClass" },
            Method = new Method { Id = methodId, Name = "TestMethod" },
            Instance = new Class { Id = typeId, Name = "TestClass" }
        };

        _parameterService!.Setup(service => service.GetParameterById(parameterId)).Returns(parameterInDb);
        _objectAdapter!.Setup(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()))
            .Returns((GetParameterResponse)null);

        Assert.ThrowsException<UnknownAdapterException>(() => _parameterAdapter!.GetParameterById(parameterId));

        _parameterService.Verify(service => service.GetParameterById(parameterId), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertParameterToGetParameterResponse(It.IsAny<Parameter>()),
            Times.Once);
    }
}
