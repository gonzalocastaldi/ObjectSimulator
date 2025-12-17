using Adapter;
using Domain;
using Domain.CustomExceptions;
using IAdapter;
using IServiceLogic;
using Models.Requests.VariableRequests;
using Models.Responses.ClassResponses;
using Models.Responses.VariableResponses;
using Moq;

namespace AdaptersTest;

[TestClass]
public class VariableAdapterTest
{
    private Mock<IVariableService>? _variableService;
    private Mock<IObjectAdapter>? _objectAdapter;
    private VariableAdapter? _variableAdapter;

    [TestInitialize]
    public void Initialize()
    {
        _variableService = new Mock<IVariableService>(MockBehavior.Strict);
        _objectAdapter = new Mock<IObjectAdapter>(MockBehavior.Strict);
        _variableAdapter = new VariableAdapter(_variableService.Object, _objectAdapter.Object);
    }

    [TestMethod]
    public void CreateCreateVariableRespone_WhenInfoIsCorrect_ShouldCreateCreateVariableResponse()
    {
        var createVariableResponse = new CreateVariableResponse
        {
            Id = Guid.NewGuid()
        };

        Assert.IsNotNull(createVariableResponse);
    }

    [TestMethod]
    public void GetAllVariables_WhenVariablesExist_ShouldReturnListOfVariables()
    {
        var variable = new Variable
        {
            Id = Guid.NewGuid(),
            Name = "TestVariable",
            Type = new Class { Id = Guid.NewGuid(), Name = "TestClass" },
        };

        var expectedClassResponse = new GetClassResponse
        {
            Id = variable.Type.Id,
            Name = variable.Type.Name,
            IsAbstract = false,
            IsSealed = false,
            Namespace = "TestNamespace"
        };

        var variablesInDb = new List<Variable> { variable };

        _objectAdapter?.Setup(adapter => adapter.ConvertClassToGetClassResponse(variable.Type))
            .Returns(expectedClassResponse);

        _objectAdapter?.Setup(adapter => adapter.ConvertVariableToGetVariableResponse(variable))
            .Returns(new GetVariableResponse
            {
                Id = variable.Id,
                Name = variable.Name,
                Type = expectedClassResponse.Name,
                Instance = expectedClassResponse.Name,
            });

        _variableService?.Setup(service => service.GetAllVariables())
            .Returns(variablesInDb);

        _variableService?.Setup(service => service.GetAllVariables())
            .Returns(variablesInDb);

        var result = _variableAdapter?.GetAllVariables();

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result?.Count);
        Assert.AreEqual(variable.Id, result?[0].Id);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidVariableException))]
    public void GetAllVariables_WhenInvalidVariableExceptionIsThrown_ShouldPropagateException()
    {
        _variableService!.Setup(service => service.GetAllVariables())
            .Throws(new InvalidVariableException("Invalid variable"));

        _variableAdapter!.GetAllVariables();
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void GetAllVariables_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        _variableService!.Setup(service => service.GetAllVariables())
            .Throws(new ObjectNotFoundException("Object not found"));

        _variableAdapter!.GetAllVariables();
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void GetAllVariables_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        _variableService!.Setup(service => service.GetAllVariables())
            .Throws(new Exception("Generic error"));

        _variableAdapter!.GetAllVariables();
    }

    [TestMethod]
    public void GetVariableById_WhenInfoIsCorrect_ReturnsCorrectVariable()
    {
        var variableId = Guid.NewGuid();
        var variableInDb = new Variable
        {
            Id = variableId,
            Name = "TestVariable",
            Type = new Class { Id = Guid.NewGuid(), Name = "TestClass" }
        };

        var expectedClassResponse = new GetClassResponse
        {
            Id = variableInDb.Type.Id,
            Name = variableInDb.Type.Name,
            IsAbstract = false,
            IsSealed = false,
            Namespace = "TestNamespace"
        };

        var expectedResponse = new GetVariableResponse
        {
            Id = variableId,
            Name = "TestVariable",
            Type = expectedClassResponse.Name,
            Instance = expectedClassResponse.Name,
        };

        _objectAdapter?.Setup(adapter => adapter.ConvertVariableToGetVariableResponse(variableInDb))
            .Returns(expectedResponse);

        _objectAdapter?.Setup(adapter => adapter.ConvertClassToGetClassResponse(variableInDb.Type))
            .Returns(expectedClassResponse);

        _variableService?.Setup(service => service.GetVariableById(variableId))
            .Returns(variableInDb);

        var result = _variableAdapter?.GetVariableById(variableId);

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedResponse.Id, result?.Id);
        Assert.AreEqual(expectedResponse.Name, result?.Name);
        Assert.AreEqual(expectedResponse.Type, result?.Type);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidVariableException))]
    public void GetVariableById_WhenInvalidVariableExceptionIsThrown_ShouldPropagateException()
    {
        var variableId = Guid.NewGuid();

        _variableService!.Setup(service => service.GetVariableById(variableId))
            .Throws(new InvalidVariableException("Invalid variable"));

        _variableAdapter!.GetVariableById(variableId);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void GetVariableById_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var variableId = Guid.NewGuid();

        _variableService!.Setup(service => service.GetVariableById(variableId))
            .Throws(new ObjectNotFoundException("Object not found"));

        _variableAdapter!.GetVariableById(variableId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void GetVariableById_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var variableId = Guid.NewGuid();

        _variableService!.Setup(service => service.GetVariableById(variableId))
            .Throws(new Exception("Generic error"));

        _variableAdapter!.GetVariableById(variableId);
    }

    [TestMethod]
    public void CreateVariable_WhenRequestIsValid_ShouldReturnCorrectResponse()
    {
        var createVariableRequest = new CreateVariableRequest
        {
            Name = "TestVariable",
            Type = null,
            AccessModifier = "public",
            Instance = "TestInstance"
        };

        _objectAdapter?.Setup(adapter => adapter.ConvertCreateVariableRequestToVariable(createVariableRequest))
            .Returns(new Variable
            {
                Id = Guid.NewGuid(),
                Name = createVariableRequest.Name,
                Type = null
            });

        _objectAdapter?.Setup(adapter => adapter.ConvertCreateClassRequestToClass(null))
            .Returns((Class)null!);

        var createdVariable = new Variable
        {
            Id = Guid.NewGuid(),
            Name = createVariableRequest.Name,
            Type = null
        };

        _variableService?.Setup(service => service.CreateVariable(It.IsAny<Variable>()))
            .Callback<Variable>(v => v.Id = createdVariable.Id);

        _variableService?.Setup(service => service.GetVariableById(createdVariable.Id))
            .Returns(createdVariable);

        var result = _variableAdapter?.CreateVariable(createVariableRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(createdVariable.Id, result?.Id);

        _variableService?.Verify(service => service.CreateVariable(It.Is<Variable>(v => v.Name == createVariableRequest.Name)), Times.Once);
    }

    [TestMethod]
    public void CreateVariable_WhenRequestIsNotValid_ShouldReturnInvalidVariableException()
    {
        var createVariableRequest = new CreateVariableRequest
        {
            Name = null,
            Type = null,
            AccessModifier = "public",
            Instance = "TestInstance"
        };

        _objectAdapter?.Setup(adapter => adapter.ConvertCreateVariableRequestToVariable(createVariableRequest))
            .Returns(new Variable
            {
                Id = Guid.NewGuid(),
                Name = createVariableRequest.Name,
                Type = null
            });

        _objectAdapter?.Setup(adapter => adapter.ConvertCreateClassRequestToClass(null))
            .Returns((Class)null!);

        var createdVariable = new Variable
        {
            Id = Guid.NewGuid(),
            Name = createVariableRequest.Name,
            Type = null
        };

        _variableService?.Setup(service => service.CreateVariable(It.IsAny<Variable>()))
            .Callback<Variable>(v => v.Id = createdVariable.Id);

        _variableService?.Setup(service => service.GetVariableById(createdVariable.Id))
            .Returns(createdVariable);

        Assert.ThrowsException<InvalidVariableException>(() => _variableAdapter?.CreateVariable(createVariableRequest));
    }

    [TestMethod]
    public void CreateVariable_WhenRequestIsNotValid_shoulThrowUnknownAdapterException()
    {
        var createVariableRequest = new CreateVariableRequest
        {
            Name = "TestVariable",
            Type = null,
            AccessModifier = "public",
            Instance = "TestInstance"
        };

        _objectAdapter?.Setup(adapter => adapter.ConvertCreateClassRequestToClass(null))
            .Throws(new Exception("Class conversion failed"));

        Assert.ThrowsException<UnknownAdapterException>(() => _variableAdapter?.CreateVariable(createVariableRequest));
    }

    [TestMethod]
    public void CreateVariable_WhenConversionFails_ThrowsUnknownAdapterException()
    {
        _variableService?.Verify(service => service.CreateVariable(It.IsAny<Variable>()), Times.Never);

        var dummyCreateRequest = new CreateVariableRequest { Name = "TestClass", Type = null, AccessModifier = "protected", Instance = "TestInstance" };

        Assert.ThrowsException<UnknownAdapterException>(() => _variableAdapter?.CreateVariable(dummyCreateRequest));

        _variableService?.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidVariableException))]
    public void CreateVariable_WhenNameIsNull_ShouldThrowInvalidVariableException()
    {
        var createRequest = new CreateVariableRequest
        {
            Name = null,
            Type = null,
            AccessModifier = "public",
            Instance = "TestInstance"
        };

        _variableAdapter!.CreateVariable(createRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidVariableException))]
    public void CreateVariable_WhenInvalidVariableExceptionIsThrown_ShouldPropagateException()
    {
        var createRequest = new CreateVariableRequest
        {
            Name = "Test",
            Type = null,
            AccessModifier = "public",
            Instance = "TestInstance"
        };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateVariableRequestToVariable(createRequest))
            .Throws(new InvalidVariableException("Invalid variable"));

        _variableAdapter!.CreateVariable(createRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(RepeatedObjectException))]
    public void CreateVariable_WhenRepeatedObjectExceptionIsThrown_ShouldPropagateException()
    {
        var createRequest = new CreateVariableRequest
        {
            Name = "Test",
            Type = null,
            AccessModifier = "public",
            Instance = "TestInstance"
        };
        var variable = new Variable();

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateVariableRequestToVariable(createRequest))
            .Returns(variable);
        _variableService!.Setup(service => service.CreateVariable(variable))
            .Throws(new RepeatedObjectException());

        _variableAdapter!.CreateVariable(createRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void CreateVariable_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var createRequest = new CreateVariableRequest
        {
            Name = "Test",
            Type = null,
            AccessModifier = "public",
            Instance = "TestInstance"
        };
        var variable = new Variable();

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateVariableRequestToVariable(createRequest))
            .Returns(variable);
        _variableService!.Setup(service => service.CreateVariable(variable))
            .Throws(new Exception("Generic error"));

        _variableAdapter!.CreateVariable(createRequest);
    }

    [TestMethod]
    public void DeleteVariable_WhenVariableExists_ShouldDeleteVariable()
    {
        var variableId = Guid.NewGuid();
        var variableToDelete = new Variable { Id = variableId, Name = "TestVariable", Type = null };

        _variableService?.Setup(service => service.GetVariableById(variableId)).Returns(variableToDelete);
        _variableService?.Setup(service => service.DeleteVariable(variableToDelete));

        _variableAdapter?.DeleteVariable(variableId);

        _variableService?.Verify(service => service.GetVariableById(variableId), Times.Once);
        _variableService?.Verify(service => service.DeleteVariable(variableToDelete), Times.Once);
    }

    [TestMethod]
    public void DeleteVariable_WhenGetVariableByIdFails_ShouldThrowUnknownAdapterException()
    {
        var variableId = Guid.NewGuid();

        _variableService!.Setup(service => service.GetVariableById(variableId))
            .Throws(new Exception("Generic error"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _variableAdapter!.DeleteVariable(variableId));
        StringAssert.Contains(exception.Message, $"Error al eliminar la variable con ID {variableId}: Generic error");

        _variableService.Verify(service => service.GetVariableById(variableId), Times.Once);
        _variableService.Verify(service => service.DeleteVariable(It.IsAny<Variable>()), Times.Never);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidVariableException))]
    public void DeleteVariable_WhenInvalidVariableExceptionIsThrown_ShouldPropagateException()
    {
        var variableId = Guid.NewGuid();

        _variableService!.Setup(service => service.GetVariableById(variableId))
            .Throws(new InvalidVariableException("Invalid variable"));

        _variableAdapter!.DeleteVariable(variableId);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void DeleteVariable_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var variableId = Guid.NewGuid();

        _variableService!.Setup(service => service.GetVariableById(variableId))
            .Throws(new ObjectNotFoundException("Object not found"));

        _variableAdapter!.DeleteVariable(variableId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void DeleteVariable_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var variableId = Guid.NewGuid();

        _variableService!.Setup(service => service.GetVariableById(variableId))
            .Throws(new Exception("Generic error"));

        _variableAdapter!.DeleteVariable(variableId);
    }
}
