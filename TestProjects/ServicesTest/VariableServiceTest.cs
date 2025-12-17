using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using Moq;
using ServiceLogic;

namespace ServicesTest;

[TestClass]
public class VariableServiceTest
{
    private VariableService? _variableService;
    private Mock<IVariableRepository>? _variableRepository;
    private Variable? _genericVariable;
    private Guid _methodId;

    [TestInitialize]
    public void TestInitialize()
    {
        _variableRepository = new Mock<IVariableRepository>(MockBehavior.Strict);
        _variableService = new VariableService(_variableRepository.Object);
        _methodId = Guid.NewGuid();

        _genericVariable = new Variable
        {
            Id = Guid.NewGuid(),
            Name = "TestParameter",
            Type = new Class(),
            Method = new Method()
        };
    }

    [TestMethod]
    public void CreateVariable_WhenInfoIsCorrect_ShouldCreateVariable()
    {
        if(_genericVariable != null)
        {
            var parentClass = new Class { Name = "ParentClass" };
            var typeClass = new Class { Name = "string", ParentClass = parentClass };
            var instanceClass = typeClass;

            _genericVariable.Type = typeClass;
            _genericVariable.Instance = instanceClass;

            _variableRepository?.Setup(repo => repo.Add(_genericVariable));
            _variableService?.CreateVariable(_genericVariable);
        }

        Assert.IsNotNull(_genericVariable);

        _variableRepository?.VerifyAll();
    }

    [TestMethod]
    public void CreateVariable_WhenInfoIsIncorrect_ShouldThrowInvalidVariableException()
    {
        var invalidVariable = new Variable
        {
            Id = Guid.NewGuid(),
            Name = string.Empty,
            Type = new Class(),
        };

        _variableRepository?.Setup(repo => repo.GetAllVariables()).Returns([]);
        _variableRepository?.Setup(repo => repo.Add(invalidVariable)).Throws(new InvalidVariableException("Invalid variable"));

        Assert.ThrowsException<InvalidVariableException>(() => _variableService?.CreateVariable(invalidVariable));
    }

    [TestMethod]
    public void CreateVariable_WhenVariableInstanceIsNotOfType_ShouldThrowInvalidVariableException()
    {
        var typeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassA"
        };
        var differentClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassB"
        };

        var variableWithDifferentInstance = new Variable
        {
            Id = Guid.NewGuid(),
            Name = "TestVariable",
            Type = typeClass,
            Method = new Method(),
            Instance = differentClass
        };

        _variableRepository?.Setup(repo => repo.Add(variableWithDifferentInstance))
            .Throws(new InvalidVariableException("The instance must be of the same type as the variable or a parent class of the type."));

        Assert.ThrowsException<InvalidVariableException>(() => _variableService!.CreateVariable(variableWithDifferentInstance));
    }

    [TestMethod]
    public void CreateVariable_WhenVariableInstanceIsAbstract_ShouldThrowInvalidAttributeException()
    {
        var abstractClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "AbstractClass",
            IsAbstract = true
        };

        var variableWithAbstractInstance = new Variable
        {
            Id = Guid.NewGuid(),
            Name = "TestVariable",
            Type = abstractClass,
            Method = new Method(),
            Instance = abstractClass
        };

        _variableRepository?.Setup(repo => repo.Add(variableWithAbstractInstance))
            .Throws(new InvalidAttributeException("Cannot create variable with abstract instance"));

        Assert.ThrowsException<InvalidAttributeException>(() => _variableService!.CreateVariable(variableWithAbstractInstance));
    }

    [TestMethod]
    public void GetAllVariables_WhenInfoIsCorrect_ReturnsAllVariablesCorrectly()
    {
        var expectedVariables = new List<Variable?> { _genericVariable };

        _variableRepository.Setup(repo => repo.GetAllVariables()).Returns(expectedVariables);

        List<Variable> serviceResponse = _variableService.GetAllVariables();

        Assert.IsTrue(expectedVariables.SequenceEqual(serviceResponse));

        _variableRepository.VerifyAll();
    }

    [TestMethod]
    public void GetAllVariables_WhenInfoIsIncorrect_ThrowsUnknownServiceException()
    {
        _variableRepository?.Setup(repo => repo.GetAllVariables()).Throws(new Exception("Error"));

        Assert.ThrowsException<UnknownServiceException>(() => _variableService?.GetAllVariables());
    }

    [TestMethod]
    public void GetVariableById_WhenInfoIsCorrect_ShouldReturnsTheVariableCorrectly()
    {
        _variableRepository.Setup(repo => repo.GetVariableById(It.IsAny<Guid>())).Returns(_genericVariable);

        Variable serviceResponse = _variableService.GetVariableById(Guid.NewGuid());

        Assert.AreEqual(_genericVariable, serviceResponse);

        _variableRepository.VerifyAll();
    }

    [TestMethod]
    public void GetVariableById_WhenInfoIsIncorrect_ShouldThrowObjectNotFoundException()
    {
        _variableRepository?.Setup(repo => repo.GetVariableById(It.IsAny<Guid>())).Returns((Variable?)null);

        Assert.ThrowsException<ObjectNotFoundException>(() => _variableService?.GetVariableById(Guid.NewGuid()));
    }

    [TestMethod]
    public void GetVariableById_WhenInfoIsIncorrect_ShouldThrowUnknownServiceException()
    {
        _variableRepository?.Setup(repo => repo.GetVariableById(It.IsAny<Guid>())).Throws(new Exception("Error"));

        Assert.ThrowsException<UnknownServiceException>(() => _variableService?.GetVariableById(Guid.NewGuid()));
    }

    [TestMethod]
    public void DeleteVariable_WhenInfoIsCorrect_ShouldDeleteVariable()
    {
        if(_genericVariable != null)
        {
            _variableRepository?.Setup(repo => repo.DeleteVariable(_genericVariable));
            _variableService?.DeleteVariable(_genericVariable);
            _variableRepository?.Verify(repo => repo.DeleteVariable(_genericVariable), Times.Once);
        }

        Assert.IsNotNull(_genericVariable);

        _variableRepository?.VerifyAll();
    }

    [TestMethod]
    public void DeleteVariable_WhenInfoIsIncorrect_ShouldThrowInvalidVariableException()
    {
        if(_genericVariable != null)
        {
            _variableRepository?.Setup(repo => repo.DeleteVariable(_genericVariable)).Throws(new InvalidVariableException("Invalid variable"));

            Assert.ThrowsException<InvalidVariableException>(() => _variableService?.DeleteVariable(_genericVariable));
        }
    }

    [TestMethod]
    public void UpdateVariable_WhenInfoIsCorrect_UpdatesVariableCorrectly()
    {
        var parentClass = new Class { Name = "ParentClass" };
        var typeClass = new Class { Name = "string", ParentClass = parentClass };
        var instanceClass = typeClass;

        var variableWithUpdates = new Variable
        {
            Id = _genericVariable.Id,
            Name = "UpdatedVariableName",
            Type = typeClass,
            Instance = instanceClass
        };

        _variableRepository.Setup(repo => repo.GetVariableById(It.IsAny<Guid>())).Returns(_genericVariable);

        _variableRepository.Setup(repo => repo.UpdateVariable(It.IsAny<Variable>()));

        _variableService.UpdateVariable(variableWithUpdates);

        _variableRepository.Verify(repo => repo.GetVariableById(It.IsAny<Guid>()), Times.Once);
        _variableRepository.Verify(repo => repo.UpdateVariable(It.IsAny<Variable>()), Times.Once);
    }

    [TestMethod]
    public void UpdateVariable_WhenInfoIsIncorrect_ShouldThrowInvalidVariableException()
    {
        var invalidVariable = new Variable
        {
            Id = Guid.NewGuid(),
            Name = string.Empty,
            Type = new Class(),
        };

        _variableRepository?.Setup(repo => repo.GetVariableById(It.IsAny<Guid>())).Returns(_genericVariable);
        _variableRepository?.Setup(repo => repo.UpdateVariable(It.IsAny<Variable>())).Throws(new InvalidVariableException("Invalid variable"));

        Assert.ThrowsException<InvalidVariableException>(() => _variableService?.UpdateVariable(invalidVariable));
    }

    [TestMethod]
    public void UpdateVariable_WhenInfoIsIncorrect_ShouldThrowRepeatedObjectException()
    {
        var parentClass = new Class { Name = "ParentClass" };
        var typeClass = new Class { Name = "string", ParentClass = parentClass };
        var instanceClass = typeClass;

        var invalidVariable = new Variable
        {
            Id = Guid.NewGuid(),
            Name = "UpdatedVariableName",
            Type = typeClass,
            Instance = instanceClass
        };

        _variableRepository?.Setup(repo => repo.GetVariableById(It.IsAny<Guid>())).Returns(_genericVariable);
        _variableRepository?.Setup(repo => repo.UpdateVariable(It.IsAny<Variable>())).Throws(new RepeatedObjectException());

        Assert.ThrowsException<RepeatedObjectException>(() => _variableService?.UpdateVariable(invalidVariable));
    }

    [TestMethod]
    public void GetVariablesOfAMethod_WhenVariablesExist_ShouldReturnVariables()
    {
        var variables = new List<Variable>
        {
            new Variable { Id = Guid.NewGuid(), Name = "Variable1", Method = new Method { Id = _methodId } },
            new Variable { Id = Guid.NewGuid(), Name = "Variable2", Method = new Method { Id = _methodId } }
        };

        _variableRepository?.Setup(repo => repo.GetVariablesOfMethod(_methodId)).Returns(variables);

        var result = _variableService?.GetVariablesOfAMethod(_methodId);

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result?.Count);
        Assert.IsTrue(result?.Any(v => v.Name == "Variable1"));
        Assert.IsTrue(result?.Any(v => v.Name == "Variable2"));

        _variableRepository?.Verify(repo => repo.GetVariablesOfMethod(_methodId), Times.Once);
    }

    [TestMethod]
    public void GetVariablesOfAMethod_WhenNoVariablesExist_ShouldReturnEmptyList()
    {
        _variableRepository?.Setup(repo => repo.GetVariablesOfMethod(_methodId)).Returns([]);

        var result = _variableService?.GetVariablesOfAMethod(_methodId);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result?.Count);

        _variableRepository?.Verify(repo => repo.GetVariablesOfMethod(_methodId), Times.Once);
    }

    [TestMethod]
    public void GetVariablesOfAMethod_WhenExceptionIsThrown_ShouldThrowUnknownServiceException()
    {
        _variableRepository?.Setup(repo => repo.GetVariablesOfMethod(_methodId)).Throws(new Exception("Database error"));

        Assert.ThrowsException<UnknownServiceException>(() => _variableService?.GetVariablesOfAMethod(_methodId));

        _variableRepository?.Verify(repo => repo.GetVariablesOfMethod(_methodId), Times.Once);
    }
}
