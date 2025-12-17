using DataAccess.Repositories;
using Domain;
using Domain.CustomExceptions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace RepositoriesTest;

[TestClass]
public class VariableRepositoryTest
{
    private Guid _id;
    private Guid _methodId;
    private IQueryable<Variable>? _data;
    private Mock<DbSet<Variable>>? _mockSet;
    private Mock<DbContext>? _variableContextMock;
    private VariableRepository? _variableRepository;
    private Variable? _variable;

    [TestInitialize]
    public void Initialize()
    {
        _methodId = Guid.NewGuid();
        _id = Guid.NewGuid();
        _variable = new Variable
        {
            Id = _id,
            Name = "TestVariableName",
            Type = null
        };
        _data = new List<Variable>
        {
            _variable
        }.AsQueryable();
        _mockSet = new Mock<DbSet<Variable>>();
        _mockSet.As<IQueryable<Variable>>().Setup(m => m.Provider).Returns(_data.Provider);
        _mockSet.As<IQueryable<Variable>>().Setup(m => m.Expression).Returns(_data.Expression);
        _mockSet.As<IQueryable<Variable>>().Setup(m => m.ElementType).Returns(_data.ElementType);
        _mockSet.As<IQueryable<Variable>>().Setup(m => m.GetEnumerator()).Returns(() => _data.GetEnumerator());
        _variableContextMock = new Mock<DbContext>();
        _variableRepository = new VariableRepository(_variableContextMock.Object);
        _variableContextMock.Setup(x => x.Set<Variable>()).Returns(_mockSet.Object);
    }

    [TestMethod]
    public void AddVariableTest()
    {
        _variableContextMock.Setup(x => x.SaveChanges()).Returns(1);

        if(_variable != null)
        {
            _variableRepository.Add(_variable);
        }

        _variableContextMock.Verify(variableContext => variableContext.SaveChanges(), Times.Once());
    }

    [TestMethod]
    public void Exists_WhenVariableExists_ShouldReturnTrue()
    {
        var result = false;
        if(_variable?.Id != null)
        {
            if(_variableRepository != null)
            {
                result = _variableRepository.Exists(_variable.Id);
            }
        }

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Exists_WhenVariableDoesNotExist_ShouldReturnFalse()
    {
        var result = _variableRepository.Exists(Guid.NewGuid());

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void GetAllVariables_WhenCalled_ShouldReturnAllVariables()
    {
        var result = _variableRepository.GetAllVariables();

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Count);
        Assert.IsTrue(_variable != null && result.Contains(_variable));
    }

    [TestMethod]
    public void GetVariableById_ReturnsVariable()
    {
        var variableId = Guid.NewGuid();
        var variableInDb = new Variable
        {
            Id = variableId,
            Name = "TestVariable",
            Type = new Class { Id = Guid.NewGuid(), Name = "Class" },
        };

        var data = new List<Variable> { variableInDb }.AsQueryable();

        var mockSet = new Mock<DbSet<Variable>>();
        mockSet.As<IQueryable<Variable>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Variable>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Variable>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Variable>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        var mockContext = new Mock<DbContext>();
        mockContext.Setup(c => c.Set<Variable>()).Returns(mockSet.Object);

        var repository = new VariableRepository(mockContext.Object);

        var variableReturn = repository.GetVariableById(variableId);

        Assert.AreEqual(variableInDb, variableReturn);
    }

    [TestMethod]
    public void GetVariableById_NonExistingId_ReturnsNull()
    {
        var existingVariableId = Guid.NewGuid();
        var nonExistingVariableId = Guid.NewGuid();

        var variableInDb = new Variable
        {
            Id = existingVariableId,
            Name = "TestVariable",
            Type = new Class { Id = Guid.NewGuid(), Name = "Class" },
        };

        var data = new List<Variable> { variableInDb }.AsQueryable();

        var mockSet = new Mock<DbSet<Variable>>();
        mockSet.As<IQueryable<Variable>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Variable>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Variable>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Variable>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        var mockContext = new Mock<DbContext>();
        mockContext.Setup(c => c.Set<Variable>()).Returns(mockSet.Object);

        var repository = new VariableRepository(mockContext.Object);

        var variableReturn = repository.GetVariableById(nonExistingVariableId);

        Assert.IsNull(variableReturn);
    }

    [TestMethod]
    public void GetVariableById_ThrowsUnknownException()
    {
        var dbContextMock = new Mock<DbContext>();
        dbContextMock.Setup(dbContext => dbContext.Set<Variable>()).Throws(new Exception("Unknown exception"));

        var variableRepository = new VariableRepository(dbContextMock.Object);

        Assert.ThrowsException<UnknownRepositoryException>(() => variableRepository.GetVariableById(Guid.NewGuid()));
    }

    [TestMethod]
    public void DeleteVariable_WhenInfoIsCorrect_ShouldDeleteTheVariable()
    {
        _variableContextMock.Setup(x => x.SaveChanges()).Returns(1);
        if(_variable != null)
        {
            _variableRepository.DeleteVariable(_variable);
        }

        _variableContextMock.Verify(classContext => classContext.SaveChanges(), Times.Once());
    }

    [TestMethod]
    public void DeleteClass_WhenInfoIsIncorrect_ThrowsUnknownException()
    {
        var variablToDelete = new Variable
        {
            Id = Guid.NewGuid(),
            Name = "ClassToDelete",
            Type = new Class { Id = Guid.NewGuid(), Name = "Class" },
        };

        _mockSet?.Setup(x => x.Remove(variablToDelete)).Throws(new Exception("Unknown exception"));
        Assert.ThrowsException<UnknownRepositoryException>(() => _variableRepository.DeleteVariable(variablToDelete));
    }

    [TestMethod]
    public void DeleteVariable_WithNull_ShouldNotInvokeSaveChanges()
    {
        _variableRepository!.DeleteVariable(null!);

        _variableContextMock.Verify(context => context.SaveChanges(), Times.Never());
    }

    [TestMethod]
    public void UpdateVariable_WhenInfoIsCorrect_ShouldUpdateTheVariable()
    {
        var variableToUpdate = new Variable
        {
            Id = _id,
            Name = "ClassToDelete",
            Type = new Class { Id = Guid.NewGuid(), Name = "Class" },
        };

        _mockSet?.Setup(x => x.Find(_id)).Returns(_variable);
        _variableContextMock?.Setup(x => x.SaveChanges()).Returns(1);

        _variableRepository?.UpdateVariable(variableToUpdate);

        Assert.AreEqual(variableToUpdate, _variable);
        _variableContextMock?.Verify(x => x.SaveChanges(), Times.Once());
    }

    [TestMethod]
    public void UpdateVariable_WhenInfoIsIncorrect_ThrowsUnknownException()
    {
        var variableToUpdate = new Variable
        {
            Id = Guid.NewGuid(),
            Name = "ClassToDelete",
            Type = new Class { Id = Guid.NewGuid(), Name = "Class" },
        };

        _mockSet?.As<IQueryable<Variable>>()
            .Setup(m => m.Provider)
            .Throws(new Exception("Unknown exception"));

        Assert.ThrowsException<UnknownRepositoryException>(() => _variableRepository?.UpdateVariable(variableToUpdate));
    }

    [TestMethod]
    public void GetVariablesOfMethod_WhenVariablesExist_ShouldReturnVariables()
    {
        var variables = new List<Variable>
    {
        new Variable { Id = Guid.NewGuid(), Name = "Variable1", Method = new Method { Id = _methodId } },
        new Variable { Id = Guid.NewGuid(), Name = "Variable2", Method = new Method { Id = _methodId } }
    }.AsQueryable();

        _mockSet!.As<IQueryable<Variable>>().Setup(m => m.Provider).Returns(variables.Provider);
        _mockSet.As<IQueryable<Variable>>().Setup(m => m.Expression).Returns(variables.Expression);
        _mockSet.As<IQueryable<Variable>>().Setup(m => m.ElementType).Returns(variables.ElementType);
        _mockSet.As<IQueryable<Variable>>().Setup(m => m.GetEnumerator()).Returns(variables.GetEnumerator);

        var result = _variableRepository!.GetVariablesOfMethod(_methodId);

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(result.Any(v => v.Name == "Variable1"));
        Assert.IsTrue(result.Any(v => v.Name == "Variable2"));
    }

    [TestMethod]
    public void GetVariablesOfMethod_WhenNoVariablesExist_ShouldReturnEmptyList()
    {
        var variables = new List<Variable>().AsQueryable();

        _mockSet!.As<IQueryable<Variable>>().Setup(m => m.Provider).Returns(variables.Provider);
        _mockSet.As<IQueryable<Variable>>().Setup(m => m.Expression).Returns(variables.Expression);
        _mockSet.As<IQueryable<Variable>>().Setup(m => m.ElementType).Returns(variables.ElementType);
        _mockSet.As<IQueryable<Variable>>().Setup(m => m.GetEnumerator()).Returns(variables.GetEnumerator);

        var result = _variableRepository!.GetVariablesOfMethod(_methodId);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void GetVariablesOfMethod_WhenExceptionIsThrown_ShouldThrowUnknownRepositoryException()
    {
        _mockSet!.As<IQueryable<Variable>>()
            .Setup(m => m.Provider)
            .Throws(new Exception("Database error"));

        Assert.ThrowsException<UnknownRepositoryException>(() => _variableRepository!.GetVariablesOfMethod(_methodId));
    }
}
