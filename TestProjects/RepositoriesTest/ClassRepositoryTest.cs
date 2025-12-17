using DataAccess.Repositories;
using Domain;
using Domain.CustomExceptions;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Moq;
using Attribute = Domain.Attribute;

namespace RepositoriesTest;

[TestClass]
public class ClassRepositoryTest
{
    private Guid _id;
    private IQueryable<Class>? _data;
    private Mock<DbSet<Class>>? _mockSet;
    private Mock<DbContext>? _classContextMock;
    private ClassRepository? _classRepository;
    private Class? _class;
    private Class? _parentClass;

    [TestInitialize]
    public void Initialize()
    {
        _id = Guid.NewGuid();

        _parentClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass",
            IsAbstract = true,
            IsSealed = false,
            ParentClass = null,
            Attributes = null,
            Methods = null
        };

        _class = new Class
        {
            Id = _id,
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = _parentClass,
            Attributes = null,
            Methods = null
        };
        _data = new List<Class?> { _class }.AsQueryable();
        _mockSet = new Mock<DbSet<Class>>();
        _mockSet.As<IQueryable<Class>>().Setup(m => m.Provider).Returns(_data.Provider);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.Expression).Returns(_data.Expression);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.ElementType).Returns(_data.ElementType);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.GetEnumerator()).Returns(() => _data.GetEnumerator());
        _classContextMock = new Mock<DbContext>();
        _classRepository = new ClassRepository(_classContextMock.Object);
        _classContextMock.Setup(x => x.Set<Class>()).Returns(_mockSet.Object);
    }

    [TestMethod]
    public void GetAllClassesTest()
    {
        _classRepository?.GetAllClasses();

        _classContextMock?.Verify(x => x.Set<Class>(), Times.Once());
    }

    [TestMethod]
    public void GetAllClasses_UnknownExceptionThrown()
    {
        var dbContextMock = new Mock<DbContext>();
        dbContextMock.Setup(dbContext => dbContext.Set<Class>()).Throws(new Exception("Unknown exception"));

        var classRepository = new ClassRepository(dbContextMock.Object);
        Assert.ThrowsException<UnknownRepositoryException>(classRepository.GetAllClasses);
    }

    [TestMethod]
    public void GetClassById_ReturnsClass()
    {
        var mockSet = new Mock<DbSet<Class>>();
        var classInDb = new Class
        {
            Id = _id,
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = new Class { Id = Guid.NewGuid(), Name = "ParentClass", IsAbstract = true, IsSealed = false },
            Attributes =
                [
                    new Attribute { Id = Guid.NewGuid(), Name = "TestAttribute", AccessModifier = AccessType.Public }
                ],
            Methods =
            [
                new Method { Id = Guid.NewGuid(), Name = "TestMethod", AccessModifier = AccessType.Public }
            ]
        };

        var data = new List<Class> { classInDb }.AsQueryable();
        mockSet.As<IQueryable<Class>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Class>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Class>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Class>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        var mockContext = new Mock<DbContext>();
        mockContext.Setup(c => c.Set<Class>()).Returns(mockSet.Object);

        var repository = new ClassRepository(mockContext.Object);

        var classReturn = repository.GetClassById(_id);

        Assert.AreEqual(classInDb, classReturn);
    }

    [TestMethod]
    public void GetClassById_ThrowsUnknownException()
    {
        var dbContextMock = new Mock<DbContext>();
        dbContextMock.Setup(dbContext => dbContext.Set<Class>()).Throws(new Exception("Unknown exception"));

        var classRepository = new ClassRepository(dbContextMock.Object);
        Assert.ThrowsException<UnknownRepositoryException>(() => classRepository.GetClassById(Guid.NewGuid()));
    }

    [TestMethod]
    public void CreateClass_WhenInfoIsCorrect_ShouldCreateClass()
    {
        var parentClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass",
            IsAbstract = true,
            IsSealed = false,
            Methods = []
        };

        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            AccessModifier = AccessType.Public,
            Parameters = []
        };

        var classToCreate = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ChildClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = parentClass,
            Attributes =
            [
                new Attribute
                {
                    Id = Guid.NewGuid(),
                    Name = "TestAttribute",
                    AccessModifier = AccessType.Public,
                    Type = parentClass
                }

            ],
            Methods = [method]
        };

        _mockSet?.Setup(x => x.Find(classToCreate.Id)).Returns(classToCreate);
        _classContextMock?.Setup(x => x.SaveChanges()).Returns(1);

        _classRepository?.CreateClass(classToCreate);
        var classInDb = _classContextMock?.Object.Set<Class>().Find(classToCreate.Id);

        Assert.AreEqual(classToCreate, classInDb);
    }

    [TestMethod]
    public void CreateClass_ThrowsUnknownException()
    {
        var dbContextMock = new Mock<DbContext>();
        dbContextMock.Setup(dbContext => dbContext.Set<Class>()).Throws(new Exception("Unknown exception"));

        var classRepository = new ClassRepository(dbContextMock.Object);
        Assert.ThrowsException<UnknownRepositoryException>(() => classRepository.CreateClass(new Class()));
    }

    [TestMethod]
    public void UpdateClass_WhenInfoIsCorrect_ShouldUpdateTheClass()
    {
        var classToUpdate = new Class
        {
            Id = _id,
            Name = "UpdatedClass",
            IsAbstract = true,
            IsSealed = true,
            ParentClass = _parentClass,
            Attributes =
            [
                new Attribute { Id = Guid.NewGuid(), Name = "UpdatedAttribute", AccessModifier = AccessType.Public }
            ],
            Methods =
            [
                new Method { Id = Guid.NewGuid(), Name = "UpdatedMethod", AccessModifier = AccessType.Public }
            ]
        };

        _mockSet?.Setup(x => x.Find(_id)).Returns(_class);
        _classContextMock?.Setup(x => x.SaveChanges()).Returns(1);

        _classRepository?.UpdateClass(classToUpdate);

        Assert.AreEqual(classToUpdate, _class);
        _classContextMock?.Verify(x => x.SaveChanges(), Times.Once());
    }

    [TestMethod]
    public void UpdateClass_ThrowsUnknownException()
    {
        var classToUpdate = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassToUpdate",
            IsAbstract = false,
            IsSealed = false
        };

        _mockSet?.As<IQueryable<Class>>()
            .Setup(m => m.Provider)
            .Throws(new Exception("Unknown exception"));

        Assert.ThrowsException<UnknownRepositoryException>(() => _classRepository?.UpdateClass(classToUpdate));
    }

    [TestMethod]
    public void DeleteClass_WhenInfoIsCorrect_ShouldDeleteTheClass()
    {
        _classContextMock.Setup(x => x.SaveChanges()).Returns(1);
        if(_class != null)
        {
            _classRepository.DeleteClass(_class);
        }

        _classContextMock.Verify(classContext => classContext.SaveChanges(), Times.Once());
    }

    [TestMethod]
    public void DeleteClass_ThrowsUnknownException()
    {
        var classToDelete = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassToDelete",
            IsAbstract = false,
            IsSealed = false
        };

        _mockSet?.Setup(x => x.Remove(classToDelete)).Throws(new Exception("Unknown exception"));
        Assert.ThrowsException<UnknownRepositoryException>(() => _classRepository.DeleteClass(classToDelete));
    }

    [TestMethod]
    public void GetClassByName_ReturnsClass_WhenClassExists()
    {
        var className = "TestClass";
        var classInDb = new Class
        {
            Id = Guid.NewGuid(),
            Name = className,
            IsAbstract = false,
            IsSealed = false,
            ParentClass = new Class { Id = Guid.NewGuid(), Name = "ParentClass", IsAbstract = true, IsSealed = false },
            Attributes =
        [
            new Attribute { Id = Guid.NewGuid(), Name = "TestAttribute", AccessModifier = AccessType.Public }
        ],
            Methods =
        [
            new Method { Id = Guid.NewGuid(), Name = "TestMethod", AccessModifier = AccessType.Public }
        ]
        };

        var data = new List<Class> { classInDb }.AsQueryable();
        var mockSet = new Mock<DbSet<Class>>();
        mockSet.As<IQueryable<Class>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Class>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Class>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Class>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        var mockContext = new Mock<DbContext>();
        mockContext.Setup(c => c.Set<Class>()).Returns(mockSet.Object);

        var repository = new ClassRepository(mockContext.Object);

        var result = repository.GetClassByName(className);

        Assert.IsNotNull(result);
        Assert.AreEqual(classInDb, result);
    }

    [TestMethod]
    public void GetClassByName_ThrowsUnknownRepositoryException_WhenExceptionOccurs()
    {
        var className = "TestClass";
        var mockContext = new Mock<DbContext>();
        mockContext.Setup(c => c.Set<Class>()).Throws(new Exception("Unknown exception"));

        var repository = new ClassRepository(mockContext.Object);

        Assert.ThrowsException<UnknownRepositoryException>(() => repository.GetClassByName(className));
    }

    [TestMethod]
    public void GetClassById_WithEmptyGuid_ReturnsNull()
    {
        var emptyGuid = Guid.Empty;

        var result = _classRepository!.GetClassById(emptyGuid);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetClassById_WithNonExistentId_ReturnsNull()
    {
        var nonExistentId = Guid.NewGuid();
        var mockData = new List<Class> { _class! }.AsQueryable();

        _mockSet!.As<IQueryable<Class>>().Setup(m => m.Provider).Returns(mockData.Provider);
        _mockSet!.As<IQueryable<Class>>().Setup(m => m.Expression).Returns(mockData.Expression);
        _mockSet!.As<IQueryable<Class>>().Setup(m => m.ElementType).Returns(mockData.ElementType);
        _mockSet!.As<IQueryable<Class>>().Setup(m => m.GetEnumerator()).Returns(mockData.GetEnumerator);

        var result = _classRepository!.GetClassById(nonExistentId);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void CreateClass_WithNullMethods_ShouldCreateClassSuccessfully()
    {
        var classToCreate = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithNullMethods",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = _parentClass,
            Attributes = [],
            Methods = null
        };

        _mockSet!.Setup(x => x.Add(It.IsAny<Class>()));
        _classContextMock!.Setup(x => x.SaveChanges()).Returns(1);

        _classRepository!.CreateClass(classToCreate);

        _mockSet.Verify(x => x.Add(It.IsAny<Class>()), Times.Once);
        _classContextMock.Verify(x => x.SaveChanges(), Times.Once);
    }

    [TestMethod]
    public void CreateClass_WithMethodsHavingNullInvokedMethods_ShouldCreateClassSuccessfully()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "MethodWithNullInvokedMethods",
            InvokedMethods = null
        };

        var classToCreate = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithMethodsHavingNullInvokedMethods",
            IsAbstract = false,
            IsSealed = false,
            Methods = [method]
        };

        _mockSet!.Setup(x => x.Add(It.IsAny<Class>()));
        _classContextMock!.Setup(x => x.SaveChanges()).Returns(1);

        _classRepository!.CreateClass(classToCreate);

        _mockSet.Verify(x => x.Add(It.IsAny<Class>()), Times.Once);
        _classContextMock.Verify(x => x.SaveChanges(), Times.Once);
    }

    [TestMethod]
    public void UpdateClass_WithNonExistentClass_ShouldDoNothing()
    {
        var classToUpdate = new Class
        {
            Id = Guid.NewGuid(),
            Name = "NonExistentClass",
            IsAbstract = false,
            IsSealed = false
        };

        var data = new List<Class>().AsQueryable(); // Empty collection
        _mockSet!.As<IQueryable<Class>>().Setup(m => m.Provider).Returns(data.Provider);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.Expression).Returns(data.Expression);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.ElementType).Returns(data.ElementType);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        _classRepository!.UpdateClass(classToUpdate);

        _classContextMock!.Verify(x => x.SaveChanges(), Times.Never);
    }

    [TestMethod]
    public void GetClassByName_WithNullOrEmptyName_ReturnsNull()
    {
        var resultNull = _classRepository!.GetClassByName(null!);
        Assert.IsNull(resultNull);

        var resultEmpty = _classRepository!.GetClassByName(string.Empty);
        Assert.IsNull(resultEmpty);
    }

    [TestMethod]
    public void GetClassByName_WithNonExistentClassName_ReturnsNull()
    {
        var nonExistentClassName = "NonExistentClass";

        var result = _classRepository!.GetClassByName(nonExistentClassName);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void DeleteClass_WithNullClass_ShouldDoNothing()
    {
        _classRepository!.DeleteClass(null!);

        _classContextMock!.Verify(x => x.SaveChanges(), Times.Never);
    }

    [TestMethod]
    public void GetAllClasses_WithEmptyDatabase_ReturnsEmptyList()
    {
        var data = new List<Class>().AsQueryable();
        var mockSet = new Mock<DbSet<Class>>();
        mockSet.As<IQueryable<Class>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Class>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Class>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Class>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        var mockContext = new Mock<DbContext>();
        mockContext.Setup(c => c.Set<Class>()).Returns(mockSet.Object);

        var repository = new ClassRepository(mockContext.Object);

        var result = repository.GetAllClasses();

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void CreateClass_WithNullInvokedMethodInList_ShouldSkipNullMethod()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "MethodWithNullInvokedMethod",
            InvokedMethods = [null!]
        };

        var classToCreate = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithNullInvokedMethod",
            IsAbstract = false,
            IsSealed = false,
            Methods = [method]
        };

        _mockSet!.Setup(x => x.Add(It.IsAny<Class>()));
        _classContextMock!.Setup(x => x.SaveChanges()).Returns(1);

        _classRepository!.CreateClass(classToCreate);

        _mockSet.Verify(x => x.Add(It.IsAny<Class>()), Times.Once);
        _classContextMock.Verify(x => x.SaveChanges(), Times.Once);
    }

    [TestMethod]
    public void UpdateClass_WithNullCollections_ShouldUpdateSuccessfully()
    {
        var classToUpdate = new Class
        {
            Id = _id,
            Name = "UpdatedClassWithNulls",
            IsAbstract = true,
            IsSealed = true,
            ParentClass = null,
            Attributes = null,
            Methods = null
        };

        var existingClass = new Class
        {
            Id = _id,
            Name = "ExistingClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = _parentClass,
            Attributes = [],
            Methods = []
        };

        var data = new List<Class> { existingClass }.AsQueryable();
        var mockSet = new Mock<DbSet<Class>>();
        mockSet.As<IQueryable<Class>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Class>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Class>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Class>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        var mockContext = new Mock<DbContext>();
        mockContext.Setup(c => c.Set<Class>()).Returns(mockSet.Object);
        mockContext.Setup(c => c.SaveChanges()).Returns(1);

        var repository = new ClassRepository(mockContext.Object);

        repository.UpdateClass(classToUpdate);

        Assert.AreEqual("UpdatedClassWithNulls", existingClass.Name);
        Assert.IsTrue(existingClass.IsAbstract);
        Assert.IsTrue(existingClass.IsSealed);
        Assert.IsNull(existingClass.ParentClass);
        Assert.IsNull(existingClass.Attributes);
        Assert.IsNull(existingClass.Methods);

        mockContext.Verify(x => x.SaveChanges(), Times.Once);
    }

    [TestMethod]
    public void GetClassByName_WithNullName_ShouldReturnNull()
    {
        var mockSet = new Mock<DbSet<Class>>();
        var data = new List<Class>().AsQueryable();
        mockSet.As<IQueryable<Class>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Class>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Class>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Class>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        var mockContext = new Mock<DbContext>();
        mockContext.Setup(c => c.Set<Class>()).Returns(mockSet.Object);

        var repository = new ClassRepository(mockContext.Object);

        var result = repository.GetClassByName(null!);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void UpdateClass_WithConcurrencyException_ShouldThrowUnknownRepositoryException()
    {
        var classToUpdate = new Class
        {
            Id = _id,
            Name = "UpdatedClass"
        };

        _mockSet!.As<IQueryable<Class>>().Setup(m => m.Provider).Throws(new DbUpdateConcurrencyException());

        Assert.ThrowsException<UnknownRepositoryException>(() =>
            _classRepository!.UpdateClass(classToUpdate));
    }

    [TestMethod]
    public void CreateClass_WithDbUpdateException_ShouldThrowUnknownRepositoryException()
    {
        var classToCreate = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithDbUpdateException"
        };

        _mockSet!.Setup(x => x.Add(It.IsAny<Class>())).Callback(() => { });
        _classContextMock!.Setup(x => x.SaveChanges()).Throws(new DbUpdateException("Constraint violation", new Exception()));

        Assert.ThrowsException<UnknownRepositoryException>(() =>
            _classRepository!.CreateClass(classToCreate));
    }

    [TestMethod]
    public void UpdateClassWithClassToUpdateId_WhenClassExists_ShouldUpdateValues()
    {
        var existingClass = new Class { Id = _id, Name = "Old", IsAbstract = false, IsSealed = false };
        var data = new List<Class> { existingClass }.AsQueryable();

        _mockSet!.As<IQueryable<Class>>().Setup(m => m.Provider).Returns(data.Provider);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.Expression).Returns(data.Expression);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.ElementType).Returns(data.ElementType);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
        _classContextMock!.Setup(x => x.SaveChanges()).Returns(1);

        var updated = new Class { Name = "New", IsAbstract = true, IsSealed = true, ParentClass = new Class() };
        _classRepository!.UpdateClassWithClassToUpdateId(updated, _id);

        Assert.AreEqual("New", existingClass.Name);
        Assert.IsTrue(existingClass.IsAbstract);
        Assert.IsTrue(existingClass.IsSealed);
        Assert.IsNotNull(existingClass.ParentClass);
        _classContextMock.Verify(x => x.SaveChanges(), Times.Once);
    }

    [TestMethod]
    public void UpdateClassWithClassToUpdateId_WhenClassDoesNotExist_ShouldNotCallSaveChanges()
    {
        var data = new List<Class>().AsQueryable();

        _mockSet!.As<IQueryable<Class>>().Setup(m => m.Provider).Returns(data.Provider);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.Expression).Returns(data.Expression);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.ElementType).Returns(data.ElementType);
        _mockSet.As<IQueryable<Class>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

        var updated = new Class { Name = "New" };
        _classRepository!.UpdateClassWithClassToUpdateId(updated, _id);

        _classContextMock!.Verify(x => x.SaveChanges(), Times.Never);
    }

    [TestMethod]
    public void UpdateClassWithClassToUpdateId_WhenExceptionThrown_ShouldThrowUnknownRepositoryException()
    {
        _mockSet!.As<IQueryable<Class>>().Setup(m => m.Provider).Throws(new Exception("fail"));

        var updated = new Class { Name = "New" };

        Assert.ThrowsException<UnknownRepositoryException>(() => _classRepository!.UpdateClassWithClassToUpdateId(updated, _id));
    }
}
