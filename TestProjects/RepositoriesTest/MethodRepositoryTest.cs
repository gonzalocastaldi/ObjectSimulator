using DataAccess.Repositories;
using Domain;
using Domain.CustomExceptions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace RepositoriesTest;

[TestClass]
public class MethodRepositoryTest
{
    private Guid _id;
    private Method? _method;
    private IQueryable<Method>? _data;
    private Mock<DbSet<Method>>? _mockSet;
    private Mock<DbContext>? _methodContextMock;
    private MethodRepository? _methodRepository;

    [TestInitialize]
    public void Initialize()
    {
        _id = Guid.NewGuid();
        _method = new Method
        {
            Id = _id,
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = Domain.Enums.AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };
        _data = new List<Method>
        {
            _method
        }.AsQueryable();
        _mockSet = new Mock<DbSet<Method>>();
        _mockSet.As<IQueryable<Method>>().Setup(m => m.Provider).Returns(_data.Provider);
        _mockSet.As<IQueryable<Method>>().Setup(m => m.Expression).Returns(_data.Expression);
        _mockSet.As<IQueryable<Method>>().Setup(m => m.ElementType).Returns(_data.ElementType);
        _mockSet.As<IQueryable<Method>>().Setup(m => m.GetEnumerator()).Returns(() => _data.GetEnumerator());
        _methodContextMock = new Mock<DbContext>();
        _methodRepository = new MethodRepository(_methodContextMock.Object);
        _methodContextMock.Setup(x => x.Set<Method>()).Returns(_mockSet.Object);
    }

    [TestMethod]
    public void Add_WhenInfoIsCorrect_ShouldAddTheMethod()
    {
        _methodContextMock.Setup(x => x.SaveChanges()).Returns(1);
        if(_method != null)
        {
            _methodRepository.Add(_method);
        }

        _methodContextMock.Verify(methodContext => methodContext.SaveChanges(), Times.Once());
    }

    [TestMethod]
    public void Add_throwsUnknownException()
    {
        _methodContextMock.Setup(x => x.Set<Method>()).Throws(new Exception("Unknown exception"));

        Assert.ThrowsException<UnknownRepositoryException>(() => _methodRepository.Add(_method!));
    }

    [TestMethod]
    public void Exists_WhenMethodExists_ShouldReturnTrue()
    {
        var result = false;
        if(!string.IsNullOrEmpty(_method?.Name))
        {
            result = _methodRepository.Exists(_method.Name);
        }

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Exists_WhenMethodDoesNotExist_ShouldReturnFalse()
    {
        var result = _methodRepository.Exists("NonExistentMethod");

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Exist_ThrowsUnknownException()
    {
        _methodContextMock.Setup(x => x.Set<Method>()).Throws(new Exception("Unknown exception"));

        Assert.ThrowsException<UnknownRepositoryException>(() => _methodRepository.Exists("TestMethod"));
    }

    [TestMethod]
    public void GetAllMethods_WhenCalled_ShouldReturnAllMethods()
    {
        var result = _methodRepository.GetAllMethods();

        Assert.AreEqual(1, result.Count);
        Assert.IsTrue(_method != null && result.Contains(_method));
    }

    [TestMethod]
    public void GetAllMethod_ThrowsUnknownException()
    {
        _methodContextMock.Setup(x => x.Set<Method>()).Throws(new Exception("Unknown exception"));

        Assert.ThrowsException<UnknownRepositoryException>(_methodRepository.GetAllMethods);
    }

    [TestMethod]
    public void DeleteMethod_WhenInfoIsCorrect_ShouldDeleteTheMethod()
    {
        _methodContextMock.Setup(x => x.SaveChanges()).Returns(1);
        if(_method != null)
        {
            _methodRepository.DeleteMethod(_method);
        }

        _methodContextMock.Verify(methodContext => methodContext.SaveChanges(), Times.Once());
    }

    [TestMethod]
    public void DeleteMethod_ThrowsUnknownException()
    {
        _methodContextMock.Setup(x => x.Set<Method>()).Throws(new Exception("Unknown exception"));

        if(_method != null)
        {
            Assert.ThrowsException<UnknownRepositoryException>(() => _methodRepository.DeleteMethod(_method));
        }
    }

    [TestMethod]
    public void DeleteMethod_WithNull_ShouldNotInvokeSaveChanges()
    {
        Assert.ThrowsException<UnknownRepositoryException>(() => _methodRepository.DeleteMethod(null!));

        _methodContextMock.Verify(context => context.SaveChanges(), Times.Never());
    }

    [TestMethod]
    public void UpdateMethod_WhenInfoIsCorrect_ShouldUpdateTheMethod()
    {
        var methodToUpdate = new Method
        {
            Id = _id,
            Name = "UpdatedClass",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = Domain.Enums.AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };

        _mockSet?.Setup(x => x.Find(_id)).Returns(_method);
        _methodContextMock?.Setup(x => x.SaveChanges()).Returns(1);

        _methodRepository?.UpdateMethod(methodToUpdate);

        Assert.AreEqual(methodToUpdate, _method);
        _methodContextMock?.Verify(x => x.SaveChanges(), Times.Once());
    }

    [TestMethod]
    public void UpdateMethod_ThrowsUnknownException()
    {
        var methodToUpdate = new Method
        {
            Id = _id,
            Name = "UpdatedMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = Domain.Enums.AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };

        _mockSet?.As<IQueryable<Method>>()
            .Setup(m => m.Provider)
            .Throws(new Exception("Unknown exception"));

        Assert.ThrowsException<UnknownRepositoryException>(() => _methodRepository?.UpdateMethod(methodToUpdate));
    }

    [TestMethod]
    public void GetMethodById_ReturnsMethod()
    {
        var mockSet = new Mock<DbSet<Method>>();
        var methodInDb = new Method
        {
            Id = _id,
            Name = "UpdatedMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = Domain.Enums.AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };

        var data = new List<Method> { methodInDb }.AsQueryable();
        mockSet.As<IQueryable<Method>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Method>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Method>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Method>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        var mockContext = new Mock<DbContext>();
        mockContext.Setup(c => c.Set<Method>()).Returns(mockSet.Object);

        var repository = new MethodRepository(mockContext.Object);

        var methodReturn = repository.GetMethodById(_id);

        Assert.AreEqual(methodInDb, methodReturn);
    }

    [TestMethod]
    public void GetMethodById_ThrowsUnknownException()
    {
        var dbContextMock = new Mock<DbContext>();
        dbContextMock.Setup(dbContext => dbContext.Set<Method>()).Throws(new Exception("Unknown exception"));

        var methodRepository = new MethodRepository(dbContextMock.Object);
        Assert.ThrowsException<UnknownRepositoryException>(() => methodRepository.GetMethodById(Guid.NewGuid()));
    }

    [TestMethod]
    public void GetMethodByName_ReturnsAllMatchingMethodsWithNavigationProperties()
    {
        var methodName = "DuplicateMethod";
        var classInstance = new Class { Id = Guid.NewGuid(), Name = "Class1", IsAbstract = false, IsSealed = false, ClassNamespace = new Namespace("NS", null) };
        var parameterType = new Class { Id = Guid.NewGuid(), Name = "ParamClass", IsAbstract = false, IsSealed = false, ClassNamespace = new Namespace("NS", null) };

        var method1 = new Method
        {
            Id = Guid.NewGuid(),
            Name = methodName,
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = Domain.Enums.AccessType.Public,
            Parameters = [new Parameter { Id = Guid.NewGuid(), Name = "param1", Type = parameterType }],
            LocalVariables = [new Variable { Id = Guid.NewGuid(), Name = "var1", Type = parameterType }],
            Class = classInstance,
            InvokedMethods = null
        };

        var method2 = new Method
        {
            Id = Guid.NewGuid(),
            Name = methodName,
            ReturnType = "int",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = Domain.Enums.AccessType.Public,
            Parameters = [new Parameter { Id = Guid.NewGuid(), Name = "param2", Type = parameterType }],
            LocalVariables = [new Variable { Id = Guid.NewGuid(), Name = "var2", Type = parameterType }],
            Class = classInstance,
            InvokedMethods = null
        };

        var data = new List<Method> { method1, method2 }.AsQueryable();
        var mockSet = new Mock<DbSet<Method>>();
        mockSet.As<IQueryable<Method>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Method>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Method>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Method>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        var mockContext = new Mock<DbContext>();
        mockContext.Setup(c => c.Set<Method>()).Returns(mockSet.Object);

        var repository = new MethodRepository(mockContext.Object);

        var result = repository.GetMethodByName(methodName);

        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(result.Contains(method1));
        Assert.IsTrue(result.Contains(method2));
        Assert.IsTrue(result.All(m => m.Class != null));
        Assert.IsTrue(result.All(m => m.Parameters != null && m.Parameters.Any()));
        Assert.IsTrue(result.All(m => m.LocalVariables != null && m.LocalVariables.Any()));
    }
}
