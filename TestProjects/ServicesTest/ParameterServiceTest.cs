using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using Moq;
using ServiceLogic;

namespace ServicesTest;
[TestClass]
public class ParameterServiceTest
{
    private ParameterService? _parameterService;
    private Mock<IParameterRepository>? _parameterRepository;
    private Parameter? _genericParameter;
    private Guid _methodId;

    [TestInitialize]
    public void TestInitialize()
    {
        _parameterRepository = new Mock<IParameterRepository>(MockBehavior.Strict);
        _methodId = Guid.NewGuid();
        _parameterService = new ParameterService(_parameterRepository.Object);
        var type = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestType"
        };
        _genericParameter = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "TestParameter",
            Type = type,
            Method = new Method(),
            Instance = type
        };
    }

    [TestMethod]
    public void CreateParameter_WhenInfoIsCorrect_ShouldCreateParameter()
    {
        if(_genericParameter != null)
        {
            _parameterRepository.Setup(repo => repo.Add(_genericParameter));
            _parameterRepository.Setup(repo => repo.Add(_genericParameter));
            _parameterService.CreateParameter(_genericParameter);
        }

        Assert.IsNotNull(_genericParameter);

        _parameterRepository.VerifyAll();
    }

    [TestMethod]
    public void CreateParameter_WhenInfoIsIncorrect_ShouldThrowInvalidParameterException()
    {
        var invalidParameter = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = string.Empty,
            Type = new Class(),
        };

        _parameterRepository.Setup(repo => repo.GetAllParameters()).Returns([]);
        _parameterRepository.Setup(repo => repo.Add(invalidParameter)).Throws(new InvalidParameterException("Invalid parameter"));

        Assert.ThrowsException<InvalidParameterException>(() => _parameterService.CreateParameter(invalidParameter));
    }

    [TestMethod]
    public void GetAllParameters_WhenInfoIsCorrect_ReturnsAllParametersCorrectly()
    {
        var expectedParameters = new List<Parameter?> { _genericParameter };

        _parameterRepository.Setup(repo => repo.GetAllParameters()).Returns(expectedParameters);

        List<Parameter> serviceResponse = _parameterService.GetAllParameters();

        Assert.IsTrue(expectedParameters.SequenceEqual(serviceResponse));

        _parameterRepository.VerifyAll();
    }

    [TestMethod]
    public void GetAllParameters_WhenInfoIsIncorrect_ThrowsUnknownServiceException()
    {
        _parameterRepository?.Setup(repo => repo.GetAllParameters()).Throws(new Exception("Error"));

        Assert.ThrowsException<UnknownServiceException>(() => _parameterService?.GetAllParameters());
    }

    [TestMethod]
    public void GetParameterById_WhenInfoIsCorrect_ShouldReturnsTheParameterCorrectly()
    {
        _parameterRepository.Setup(repo => repo.GetParameterById(It.IsAny<Guid>())).Returns(_genericParameter);

        Parameter serviceResponse = _parameterService.GetParameterById(Guid.NewGuid());

        Assert.AreEqual(_genericParameter, serviceResponse);

        _parameterRepository.VerifyAll();
    }

    [TestMethod]
    public void GetVariableById_WhenInfoIsIncorrect_ShouldThrowObjectNotFoundException()
    {
        _parameterRepository?.Setup(repo => repo.GetParameterById(It.IsAny<Guid>())).Returns((Parameter?)null);

        Assert.ThrowsException<ObjectNotFoundException>(() => _parameterService?.GetParameterById(Guid.NewGuid()));
    }

    [TestMethod]
    public void GetParameterById_WhenInfoIsIncorrect_ShouldThrowUnknownServiceException()
    {
        _parameterRepository?.Setup(repo => repo.GetParameterById(It.IsAny<Guid>())).Throws(new Exception("Error"));

        Assert.ThrowsException<UnknownServiceException>(() => _parameterService?.GetParameterById(Guid.NewGuid()));
    }

    [TestMethod]
    public void DeleteParameter_WhenInfoIsCorrect_ShouldDeleteParameter()
    {
        if(_genericParameter != null)
        {
            _parameterRepository?.Setup(repo => repo.DeleteParameter(_genericParameter));
            _parameterService?.DeleteParameter(_genericParameter);
            _parameterRepository?.Verify(repo => repo.DeleteParameter(_genericParameter), Times.Once);
        }

        Assert.IsNotNull(_genericParameter);

        _parameterRepository?.VerifyAll();
    }

    [TestMethod]
    public void DeleteParameter_WhenInfoIsIncorrect_ShouldThrowUnknownServiceException()
    {
        if(_genericParameter != null)
        {
            _parameterRepository?.Setup(repo => repo.DeleteParameter(_genericParameter)).Throws(new InvalidParameterException("Invalid parameter"));

            Assert.ThrowsException<UnknownServiceException>(() => _parameterService?.DeleteParameter(_genericParameter));
        }
    }

    [TestMethod]
    public void UpdateParameter_WhenInfoIsCorrect_UpdatesParameterCorrectly()
    {
        var type = new Class
        {
            Id = Guid.NewGuid(),
            Name = "UpdatedType"
        };
        var parameterWithUpdates = new Parameter
        {
            Id = _genericParameter.Id,
            Name = "UpdatedParameterName",
            Type = type,
            Instance = type,
        };

        _parameterRepository.Setup(repo => repo.GetParameterById(It.IsAny<Guid>())).Returns(_genericParameter);

        _parameterRepository.Setup(repo => repo.UpdateParameter(It.IsAny<Parameter>()));

        _parameterService.UpdateParameter(parameterWithUpdates);

        _parameterRepository.Verify(repo => repo.GetParameterById(It.IsAny<Guid>()), Times.Once);
        _parameterRepository.Verify(repo => repo.UpdateParameter(It.IsAny<Parameter>()), Times.Once);
    }

    [TestMethod]
    public void UpdateParameter_WhenInfoIsIncorrect_ShouldThrowInvalidParameterException()
    {
        var invalidParameter = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = string.Empty,
            Type = new Class(),
        };

        _parameterRepository?.Setup(repo => repo.GetParameterById(It.IsAny<Guid>())).Returns(_genericParameter);
        _parameterRepository?.Setup(repo => repo.UpdateParameter(It.IsAny<Parameter>())).Throws(new InvalidParameterException("Invalid parameter"));

        Assert.ThrowsException<InvalidParameterException>(() => _parameterService?.UpdateParameter(invalidParameter));
    }

    [TestMethod]
    public void UpdateParameter_WhenInfoIsIncorrect_ShouldThrowRepeatedObjectException()
    {
        var type = new Class
        {
            Id = Guid.NewGuid(),
            Name = "UpdatedType"
        };
        var invalidParameter = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "UpdatedParameterName",
            Type = type,
            Instance = type,
        };

        _parameterRepository?.Setup(repo => repo.GetParameterById(It.IsAny<Guid>())).Returns(_genericParameter);
        _parameterRepository?.Setup(repo => repo.UpdateParameter(It.IsAny<Parameter>())).Throws(new RepeatedObjectException());

        Assert.ThrowsException<RepeatedObjectException>(() => _parameterService?.UpdateParameter(invalidParameter));
    }

    [TestMethod]
    public void GetParametersOfAMethod_WhenParametersExist_ShouldReturnParameters()
    {
        var parameters = new List<Parameter>
        {
            new Parameter { Id = Guid.NewGuid(), Name = "Param1", Method = new Method { Id = _methodId } },
            new Parameter { Id = Guid.NewGuid(), Name = "Param2", Method = new Method { Id = _methodId } }
        };

        _parameterRepository?.Setup(repo => repo.GetParametersOfMethod(_methodId)).Returns(parameters);

        var result = _parameterService?.GetParametersOfAMethod(_methodId);

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result?.Count);
        Assert.IsTrue(result?.Any(p => p.Name == "Param1"));
        Assert.IsTrue(result?.Any(p => p.Name == "Param2"));

        _parameterRepository?.Verify(repo => repo.GetParametersOfMethod(_methodId), Times.Once);
    }

    [TestMethod]
    public void GetParametersOfAMethod_WhenNoParametersExist_ShouldReturnEmptyList()
    {
        _parameterRepository?.Setup(repo => repo.GetParametersOfMethod(_methodId)).Returns([]);

        var result = _parameterService?.GetParametersOfAMethod(_methodId);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result?.Count);

        _parameterRepository?.Verify(repo => repo.GetParametersOfMethod(_methodId), Times.Once);
    }

    [TestMethod]
    public void GetParametersOfAMethod_WhenExceptionIsThrown_ShouldThrowUnknownServiceException()
    {
        _parameterRepository?.Setup(repo => repo.GetParametersOfMethod(_methodId)).Throws(new Exception("Database error"));

        Assert.ThrowsException<UnknownServiceException>(() => _parameterService?.GetParametersOfAMethod(_methodId));

        _parameterRepository?.Verify(repo => repo.GetParametersOfMethod(_methodId), Times.Once);
    }

    [TestMethod]
    public void CreateParameter_WhenMethodIsNull_ShouldThrowInvalidParameterException()
    {
        var parameterWithNullMethod = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "TestParameter",
            Type = new Class(),
            Method = null
        };

        Assert.ThrowsException<InvalidParameterException>(
            () => _parameterService!.CreateParameter(parameterWithNullMethod),
            "The parameter must belong to a method.");
    }

    [TestMethod]
    public void UpdateParameter_WithNullParameter_ShouldThrowArgumentNullException()
    {
        Assert.ThrowsException<UnknownServiceException>(
            () => _parameterService!.UpdateParameter(null!));
    }

    [TestMethod]
    public void UpdateParameter_WhenParameterNotFound_ShouldThrowObjectNotFoundException()
    {
        var type = new Class
        {
            Id = Guid.NewGuid(),
            Name = "UpdatedType"
        };
        var nonExistentParameter = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "NonExistentParameter",
            Type = type,
            Instance = type,
        };

        _parameterRepository!.Setup(repo => repo.GetParameterById(nonExistentParameter.Id))
            .Returns((Parameter)null!);

        Assert.ThrowsException<UnknownServiceException>(
            () => _parameterService!.UpdateParameter(nonExistentParameter));
    }

    [TestMethod]
    public void UpdateParameter_WithGenericException_ShouldThrowUnknownServiceException()
    {
        var parameter = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "TestParameter",
            Type = new Class()
        };

        _parameterRepository!.Setup(repo => repo.GetParameterById(parameter.Id))
            .Throws(new Exception("Unexpected error"));

        Assert.ThrowsException<UnknownServiceException>(
            () => _parameterService!.UpdateParameter(parameter));
    }

    [TestMethod]
    public void DeleteParameter_WithNullParameter_ShouldThrowArgumentNullException()
    {
        _parameterRepository?.Setup(repo => repo.DeleteParameter(null!))
            .Throws(new UnknownServiceException(nameof(Parameter)));

        Assert.ThrowsException<UnknownServiceException>(
            () => _parameterService!.DeleteParameter(null!));
    }

    [TestMethod]
    public void GetParametersOfAMethod_WithEmptyGuid_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<UnknownServiceException>(
            () => _parameterService!.GetParametersOfAMethod(Guid.Empty));
    }

    [TestMethod]
    public void GetParameterById_WithEmptyGuid_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<UnknownServiceException>(
            () => _parameterService!.GetParameterById(Guid.Empty));
    }

    [TestMethod]
    public void CreateParameter_WithNullParameter_ShouldThrowArgumentNullException()
    {
        Assert.ThrowsException<NullReferenceException>(
            () => _parameterService!.CreateParameter(null!));
    }

    [TestMethod]
    public void CreateParameter_WhenParameterInstanceIsAbstract_ShouldThrowInvalidParameterException()
    {
        var abstractType = new Class
        {
            Id = Guid.NewGuid(),
            Name = "AbstractType",
            IsAbstract = true
        };

        var parameterWithAbstractType = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "TestParameter",
            Type = abstractType,
            Method = new Method(),
            Instance = abstractType
        };

        _parameterRepository?.Setup(repo => repo.Add(parameterWithAbstractType))
            .Throws(new InvalidParameterException("Cannot create parameter with abstract type"));

        Assert.ThrowsException<InvalidParameterException>(
            () => _parameterService!.CreateParameter(parameterWithAbstractType));
    }

    [TestMethod]
    public void CreateParameter_WhenParameterInstanceIsNotOfType_ShouldThrowInvalidParameterException()
    {
        var type = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestType"
        };
        var differentType = new Class
        {
            Id = Guid.NewGuid(),
            Name = "DifferentType"
        };

        var parameterWithDifferentInstance = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "TestParameter",
            Type = type,
            Method = new Method(),
            Instance = differentType
        };

        _parameterRepository?.Setup(repo => repo.Add(parameterWithDifferentInstance))
            .Throws(new InvalidParameterException("The instance must be of the same type as the parameter or a parent class of the type."));

        Assert.ThrowsException<InvalidParameterException>(
            () => _parameterService!.CreateParameter(parameterWithDifferentInstance));
    }

    [TestMethod]
    public void CreateParameter_WhenParameterInstanceParentClassIsNotOfType_ShouldThrowInvalidParameterException()
    {
        var type = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestType"
        };
        var parentClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass",
            ParentClass = type
        };

        var parameterWithParentInstance = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "TestParameter",
            Type = type,
            Method = new Method(),
            Instance = parentClass
        };

        _parameterRepository?.Setup(repo => repo.Add(parameterWithParentInstance))
            .Throws(new InvalidParameterException("The instance must be of the same type as the parameter or a parent class of the type."));

        Assert.ThrowsException<InvalidParameterException>(
            () => _parameterService!.CreateParameter(parameterWithParentInstance));
    }

    [TestMethod]
    public void DeleteParameter_WhenParameterIsNull_ShouldThrowUnknownServiceException()
    {
        _parameterRepository?.Setup(repo => repo.DeleteParameter(null!))
            .Throws(new UnknownServiceException("Parameter cannot be null"));

        Assert.ThrowsException<UnknownServiceException>(
            () => _parameterService!.DeleteParameter(null!));
    }
}
