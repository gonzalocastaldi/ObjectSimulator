using DataAccess.Repositories;
using Domain;
using Domain.CustomExceptions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace RepositoriesTest;

[TestClass]
public class ParameterRepositoryTest
{
    private Guid _id;
    private IQueryable<Parameter>? _data;
    private Mock<DbSet<Parameter>>? _mockSet;
    private Mock<DbContext>? _parameterContextMock;
    private ParameterRepository? _parameterRepository;
    private Parameter? _parameter;

    [TestInitialize]
    public void Initialize()
    {
        _id = Guid.NewGuid();
        _parameter = new Parameter
        {
            Id = _id,
            Name = "TestParameterName",
            Type = null
        };
        _data = new List<Parameter>
        {
            _parameter
        }.AsQueryable();
        _mockSet = new Mock<DbSet<Parameter>>();
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.Provider).Returns(_data.Provider);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.Expression).Returns(_data.Expression);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.ElementType).Returns(_data.ElementType);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.GetEnumerator()).Returns(() => _data.GetEnumerator());
        _parameterContextMock = new Mock<DbContext>();
        _parameterRepository = new ParameterRepository(_parameterContextMock.Object);
        _parameterContextMock.Setup(x => x.Set<Parameter>()).Returns(_mockSet.Object);
    }

    [TestMethod]
    public void AddParameterTest()
    {
        _parameterContextMock.Setup(x => x.SaveChanges()).Returns(1);

        if(_parameter != null)
        {
            _parameterRepository?.Add(_parameter);
        }

        _parameterContextMock?.Verify(parameterContext => parameterContext.SaveChanges(), Times.Once());
    }

    [TestMethod]
    public void CreateParameter_ThrowsUnknownException()
    {
        var dbContextMock = new Mock<DbContext>();
        dbContextMock.Setup(dbContext => dbContext.Set<Parameter>()).Throws(new Exception("Unknown exception"));

        var parameterRepository = new ParameterRepository(dbContextMock.Object);
        Assert.ThrowsException<UnknownRepositoryException>(() => parameterRepository.Add(new Parameter()));
    }

    [TestMethod]
    public void Exists_WhenParameterExists_ShouldReturnTrue()
    {
        var result = false;
        if(!string.IsNullOrEmpty(_parameter?.Name))
        {
            result = _parameterRepository.Exists(_parameter.Name);
        }

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Exists_WhenParameterDoesNotExist_ShouldReturnFalse()
    {
        var result = _parameterRepository.Exists("NonExistentParameter");

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void ExistsParameters_UnknownExceptionThrown()
    {
        var dbContextMock = new Mock<DbContext>();
        dbContextMock.Setup(dbContext => dbContext.Set<Parameter>()).Throws(new Exception("Unknown exception"));

        var parameterRepository = new ParameterRepository(dbContextMock.Object);
        Assert.ThrowsException<UnknownRepositoryException>(() => parameterRepository.Exists("TestParameterName"));
    }

    [TestMethod]
    public void GetAllParameters_WhenCalled_ShouldReturnAllParameters()
    {
        var result = _parameterRepository.GetAllParameters();

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Count);
        Assert.IsTrue(_parameter != null && result.Contains(_parameter));
    }

    [TestMethod]
    public void GetAllParameters_UnknownExceptionThrown()
    {
        var dbContextMock = new Mock<DbContext>();
        dbContextMock.Setup(dbContext => dbContext.Set<Parameter>()).Throws(new Exception("Unknown exception"));

        var parameterRepository = new ParameterRepository(dbContextMock.Object);
        Assert.ThrowsException<UnknownRepositoryException>(parameterRepository.GetAllParameters);
    }

    [TestMethod]
    public void DeleteParameter_WhenInfoIsCorrect_ShouldDeleteTheParameter()
    {
        _parameterContextMock.Setup(x => x.SaveChanges()).Returns(1);

        if(_parameter != null && _parameter.Name != null)
        {
            _parameterRepository?.DeleteParameter(_parameter);
        }

        _parameterContextMock?.Verify(parameterContext => parameterContext.SaveChanges(), Times.Once());
    }

    [TestMethod]
    public void DeleteParameter_ThrowsUnknownException()
    {
        var dbContextMock = new Mock<DbContext>();
        dbContextMock.Setup(dbContext => dbContext.Set<Parameter>()).Throws(new Exception("Unknown exception"));

        var parameterRepository = new ParameterRepository(dbContextMock.Object);
        Assert.ThrowsException<UnknownRepositoryException>(() => parameterRepository.DeleteParameter(new Parameter()));
    }

    [TestMethod]
    public void DeleteParameter_WithNull_ShouldNotInvokeSaveChanges()
    {
        _parameterRepository!.DeleteParameter(null!);

        _parameterContextMock?.Verify(context => context.SaveChanges(), Times.Never());
    }

    [TestMethod]
    public void GetParameterById_ReturnsParameter()
    {
        var mockSet = new Mock<DbSet<Parameter>>();
        var parameterInDb = new Parameter
        {
            Id = _id,
            Name = "TestClass",
            Type = null
        };

        var data = new List<Parameter> { parameterInDb }.AsQueryable();
        mockSet.As<IQueryable<Parameter>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Parameter>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Parameter>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Parameter>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        var mockContext = new Mock<DbContext>();
        mockContext.Setup(p => p.Set<Parameter>()).Returns(mockSet.Object);

        var repository = new ParameterRepository(mockContext.Object);

        var parameterReturn = repository.GetParameterById(_id);

        Assert.AreEqual(parameterInDb, parameterReturn);
    }

    [TestMethod]
    public void GetParameterById_ThrowsUnknownException()
    {
        var dbContextMock = new Mock<DbContext>();
        dbContextMock.Setup(dbContext => dbContext.Set<Parameter>()).Throws(new Exception("Unknown exception"));

        var parameterRepository = new ParameterRepository(dbContextMock.Object);
        Assert.ThrowsException<UnknownRepositoryException>(() => parameterRepository.GetParameterById(Guid.NewGuid()));
    }

    [TestMethod]
    public void UpdateParameter_WhenInfoIsCorrect_ShouldUpdateTheParameter()
    {
        var parameterToUpdate = new Parameter
        {
            Id = _id,
            Name = "UpdatedParameter",
            Type = null
        };

        _mockSet?.Setup(x => x.Find(_id)).Returns(_parameter);
        _parameterContextMock?.Setup(x => x.SaveChanges()).Returns(1);

        _parameterRepository?.UpdateParameter(parameterToUpdate);

        Assert.AreEqual(parameterToUpdate, _parameter);
        _parameterContextMock?.Verify(x => x.SaveChanges(), Times.Once());
    }

    [TestMethod]
    public void UpdateParameter_ThrowsUnknownException()
    {
        var parameterToUpdate = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "ClassToUpdate",
            Type = null
        };

        _mockSet?.As<IQueryable<Parameter>>()
            .Setup(m => m.Provider)
            .Throws(new Exception("Unknown exception"));

        Assert.ThrowsException<UnknownRepositoryException>(() => _parameterRepository?.UpdateParameter(parameterToUpdate));
    }

    [TestMethod]
    public void UpdateParameter_WhenFindReturnsNull_ShouldNotCallSaveChanges()
    {
        var parameterToUpdate = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "NonExistentParameter",
            Type = null
        };

        _mockSet!.Setup(x => x.Find(parameterToUpdate.Id)).Returns((Parameter?)null);

        var emptyData = new List<Parameter>().AsQueryable();
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.Provider).Returns(emptyData.Provider);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.Expression).Returns(emptyData.Expression);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.ElementType).Returns(emptyData.ElementType);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.GetEnumerator()).Returns(emptyData.GetEnumerator);

        _parameterRepository!.UpdateParameter(parameterToUpdate);

        _parameterContextMock!.Verify(x => x.SaveChanges(), Times.Never);
    }

    [TestMethod]
    public void GetParametersOfMethod_WhenParametersExist_ShouldReturnParameters()
    {
        var parameters = new List<Parameter>
        {
            new Parameter { Id = Guid.NewGuid(), Name = "Param1", Method = new Method { Id = _id } },
            new Parameter { Id = Guid.NewGuid(), Name = "Param2", Method = new Method { Id = _id } }
        }.AsQueryable();

        _mockSet!.As<IQueryable<Parameter>>().Setup(m => m.Provider).Returns(parameters.Provider);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.Expression).Returns(parameters.Expression);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.ElementType).Returns(parameters.ElementType);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.GetEnumerator()).Returns(parameters.GetEnumerator);

        var result = _parameterRepository!.GetParametersOfMethod(_id);

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(result.Any(p => p.Name == "Param1"));
        Assert.IsTrue(result.Any(p => p.Name == "Param2"));
    }

    [TestMethod]
    public void GetParametersOfMethod_WhenNoParametersExist_ShouldReturnEmptyList()
    {
        var parameters = new List<Parameter>().AsQueryable();

        _mockSet!.As<IQueryable<Parameter>>().Setup(m => m.Provider).Returns(parameters.Provider);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.Expression).Returns(parameters.Expression);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.ElementType).Returns(parameters.ElementType);
        _mockSet.As<IQueryable<Parameter>>().Setup(m => m.GetEnumerator()).Returns(parameters.GetEnumerator);

        var result = _parameterRepository!.GetParametersOfMethod(_id);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void GetParametersOfMethod_WhenExceptionIsThrown_ShouldThrowUnknownRepositoryException()
    {
        _mockSet!.As<IQueryable<Parameter>>()
            .Setup(m => m.Provider)
            .Throws(new Exception("Database error"));

        Assert.ThrowsException<UnknownRepositoryException>(() => _parameterRepository!.GetParametersOfMethod(_id));
    }
}
