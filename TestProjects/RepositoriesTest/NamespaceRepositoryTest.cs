using DataAccess.Repositories;
using Domain;
using Domain.CustomExceptions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace RepositoriesTest;

[TestClass]
public class NamespaceRepositoryTest
{
    private Mock<DbContext>? _mockDbContext;
    private NamespaceRepository? _namespaceRepository;

    [TestInitialize]
    public void Setup()
    {
        _mockDbContext = new Mock<DbContext>();
        _namespaceRepository = new NamespaceRepository(_mockDbContext.Object);
    }

    [TestMethod]
    public void Add_WhenNamespaceIsValid_ShouldAddNamespaceSuccessfully()
    {
        var mockDbSet = new Mock<DbSet<Namespace>>();
        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var namespaceToAdd = new Namespace("TestNamespace", null);

        _namespaceRepository.Add(namespaceToAdd);

        mockDbSet.Verify(dbSet => dbSet.Add(It.Is<Namespace>(n => n.Name == "TestNamespace")), Times.Once);
        _mockDbContext.Verify(db => db.SaveChanges(), Times.Once);
    }

    [TestMethod]
    public void Add_WhenDbContextThrowsException_ShouldThrowUnknownRepositoryException()
    {
        var mockDbSet = new Mock<DbSet<Namespace>>();
        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);
        _mockDbContext.Setup(db => db.SaveChanges()).Throws(new Exception("Database error"));

        var namespaceToAdd = new Namespace("TestNamespace", null);

        var exception = Assert.ThrowsException<UnknownRepositoryException>(() => _namespaceRepository.Add(namespaceToAdd));
        Assert.AreEqual("Database error", exception.Message);
    }

    [TestMethod]
    public void GetAllNamespaces_WhenNamespacesExist_ShouldReturnNamespaces()
    {
        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace>
        {
            new Namespace("Namespace1", null),
            new Namespace("Namespace2", null)
        }.AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var result = _namespaceRepository.GetAllNamespaces();

        Assert.AreEqual(2, result.Count());
        Assert.AreEqual("Namespace1", result.ElementAt(0).Name);
        Assert.AreEqual("Namespace2", result.ElementAt(1).Name);
    }

    [TestMethod]
    public void GetAllNamespaces_WhenDbContextThrowsException_ShouldThrowUnknownRepositoryException()
    {
        _mockDbContext.Setup(c => c.Set<Namespace>()).Throws(new Exception("Database error"));

        var exception = Assert.ThrowsException<UnknownRepositoryException>(_namespaceRepository.GetAllNamespaces);
        Assert.AreEqual("Database error", exception.Message);
    }

    [TestMethod]
    public void GetNamespaceById_WhenNamespaceExists_ShouldReturnNamespace()
    {
        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaceId = Guid.NewGuid();
        var namespaceToReturn = new Namespace("TestNamespace", null) { Id = namespaceId };

        var namespaces = new List<Namespace> { namespaceToReturn }.AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var result = _namespaceRepository.GetNamespaceById(namespaceId);

        Assert.IsNotNull(result);
        Assert.AreEqual(namespaceId, result.Id);
        Assert.AreEqual("TestNamespace", result.Name);
    }

    [TestMethod]
    public void GetNamespaceById_WhenNamespaceDoesNotExist_ShouldReturnNull()
    {
        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace>().AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var result = _namespaceRepository.GetNamespaceById(Guid.NewGuid());

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetNamespaceById_WhenDbContextThrowsException_ShouldThrowUnknownRepositoryException()
    {
        _mockDbContext.Setup(c => c.Set<Namespace>()).Throws(new Exception("Database error"));

        var exception = Assert.ThrowsException<UnknownRepositoryException>(() => _namespaceRepository.GetNamespaceById(Guid.NewGuid()));
        Assert.AreEqual("Database error", exception.Message);
    }

    [TestMethod]
    public void Exists_WhenNamespaceExists_ShouldReturnTrue()
    {
        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace>
        {
            new Namespace("ExistingNamespace", null)
        }.AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var result = _namespaceRepository.Exists("ExistingNamespace");

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Exists_WhenNamespaceDoesNotExist_ShouldReturnFalse()
    {
        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace>().AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var result = _namespaceRepository.Exists("NonExistingNamespace");

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Exists_WhenDbContextThrowsException_ShouldThrowUnknownRepositoryException()
    {
        _mockDbContext.Setup(c => c.Set<Namespace>()).Throws(new Exception("Database error"));

        var exception = Assert.ThrowsException<UnknownRepositoryException>(() => _namespaceRepository.Exists("AnyNamespace"));
        Assert.AreEqual("Database error", exception.Message);
    }

    [TestMethod]
    public void GetNamespaceByName_WhenNamespaceExists_ShouldReturnNamespaceWithAllData()
    {
        var namespaceName = "TestNamespace";
        var expectedNamespace = new Namespace(namespaceName, null)
        {
            Children = [new Namespace("ChildNamespace", null)],
            Classes = [new Class()],
            Interfaces = [new Interface()]
        };

        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace> { expectedNamespace }.AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var result = _namespaceRepository.GetNamespaceByName(namespaceName);

        Assert.IsNotNull(result);
        Assert.IsTrue(result.Equals(expectedNamespace));
    }

    [TestMethod]
    public void GetNamespaceByName_WhenNamespaceDoesNotExist_ShouldReturnNull()
    {
        var namespaceName = "NonExistentNamespace";
        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace>().AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var result = _namespaceRepository.GetNamespaceByName(namespaceName);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetNamespaceByName_WhenDbContextThrowsException_ShouldThrowUnknownRepositoryException()
    {
        var namespaceName = "TestNamespace";
        _mockDbContext.Setup(c => c.Set<Namespace>()).Throws(new Exception("Database error"));

        var exception = Assert.ThrowsException<UnknownRepositoryException>(() =>
            _namespaceRepository.GetNamespaceByName(namespaceName));
        Assert.AreEqual("Database error", exception.Message);
    }

    [TestMethod]
    public void AddClass_WhenNamespaceExists_ShouldAddClassSuccessfully()
    {
        var namespaceId = Guid.NewGuid();
        var namespaceToAddClass = new Namespace("TestNamespace", null) { Id = namespaceId };
        var classToAdd = new Class();

        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace> { namespaceToAddClass }.AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        _namespaceRepository.AddClass(namespaceToAddClass, classToAdd);

        Assert.IsTrue(namespaceToAddClass.Classes.Contains(classToAdd));
        _mockDbContext.Verify(db => db.SaveChanges(), Times.Once);
    }

    [TestMethod]
    public void AddClass_WhenNamespaceDoesNotExist_ShouldThrowObjectNotFoundException()
    {
        var namespaceId = Guid.NewGuid();
        var namespaceToAddClass = new Namespace("NonExistentNamespace", null) { Id = namespaceId };
        var classToAdd = new Class();

        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace>().AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var exception = Assert.ThrowsException<ObjectNotFoundException>(() =>
            _namespaceRepository.AddClass(namespaceToAddClass, classToAdd));
        Assert.AreEqual($"El namespace con ID {namespaceId} no existe.", exception.Message);
    }

    [TestMethod]
    public void AddClass_WhenDbContextThrowsException_ShouldThrowUnknownRepositoryException()
    {
        var namespaceId = Guid.NewGuid();
        var namespaceToAddClass = new Namespace("TestNamespace", null) { Id = namespaceId };
        var classToAdd = new Class();

        _mockDbContext.Setup(c => c.Set<Namespace>()).Throws(new Exception("Database error"));

        var exception = Assert.ThrowsException<UnknownRepositoryException>(() =>
            _namespaceRepository.AddClass(namespaceToAddClass, classToAdd));
        Assert.AreEqual("Database error", exception.Message);
    }

    [TestMethod]
    public void AddInterface_WhenNamespaceExists_ShouldAddInterfaceSuccessfully()
    {
        var namespaceId = Guid.NewGuid();
        var namespaceToAddInterface = new Namespace("TestNamespace", null) { Id = namespaceId };
        var interfaceToAdd = new Interface();

        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace> { namespaceToAddInterface }.AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        _namespaceRepository.AddInterface(namespaceToAddInterface, interfaceToAdd);

        Assert.IsTrue(namespaceToAddInterface.Interfaces.Contains(interfaceToAdd));
        _mockDbContext.Verify(db => db.SaveChanges(), Times.Once);
    }

    [TestMethod]
    public void AddInterface_WhenNamespaceDoesNotExist_ShouldThrowObjectNotFoundException()
    {
        var namespaceId = Guid.NewGuid();
        var namespaceToAddInterface = new Namespace("NonExistentNamespace", null) { Id = namespaceId };
        var interfaceToAdd = new Interface();

        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace>().AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var exception = Assert.ThrowsException<ObjectNotFoundException>(() =>
            _namespaceRepository.AddInterface(namespaceToAddInterface, interfaceToAdd));
        Assert.AreEqual($"El namespace con ID {namespaceId} no existe.", exception.Message);
    }

    [TestMethod]
    public void AddInterface_WhenDbContextThrowsException_ShouldThrowUnknownRepositoryException()
    {
        var namespaceId = Guid.NewGuid();
        var namespaceToAddInterface = new Namespace("TestNamespace", null) { Id = namespaceId };
        var interfaceToAdd = new Interface();

        _mockDbContext.Setup(c => c.Set<Namespace>()).Throws(new Exception("Database error"));

        var exception = Assert.ThrowsException<UnknownRepositoryException>(() =>
            _namespaceRepository.AddInterface(namespaceToAddInterface, interfaceToAdd));
        Assert.AreEqual("Database error", exception.Message);
    }

    [TestMethod]
    public void AddNamespace_WhenParentNamespaceExists_ShouldAddNamespaceSuccessfully()
    {
        var parentNamespaceId = Guid.NewGuid();
        var parentNamespace = new Namespace("ParentNamespace", null) { Id = parentNamespaceId };
        var namespaceToAdd = new Namespace("ChildNamespace", null);

        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace> { parentNamespace }.AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        _namespaceRepository.AddNamespace(parentNamespace, namespaceToAdd);

        Assert.IsTrue(parentNamespace.Children.Contains(namespaceToAdd));
        _mockDbContext.Verify(db => db.SaveChanges(), Times.Once);
    }

    [TestMethod]
    public void AddNamespace_WhenParentNamespaceDoesNotExist_ShouldThrowObjectNotFoundException()
    {
        var parentNamespaceId = Guid.NewGuid();
        var parentNamespace = new Namespace("NonExistentParentNamespace", null) { Id = parentNamespaceId };
        var namespaceToAdd = new Namespace("ChildNamespace", null);

        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace>().AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var exception = Assert.ThrowsException<ObjectNotFoundException>(() =>
            _namespaceRepository.AddNamespace(parentNamespace, namespaceToAdd));
        Assert.AreEqual($"El namespace padre con ID {parentNamespaceId} no existe.", exception.Message);
    }

    [TestMethod]
    public void AddNamespace_WhenDbContextThrowsException_ShouldThrowUnknownRepositoryException()
    {
        var parentNamespaceId = Guid.NewGuid();
        var parentNamespace = new Namespace("ParentNamespace", null) { Id = parentNamespaceId };
        var namespaceToAdd = new Namespace("ChildNamespace", null);

        _mockDbContext.Setup(c => c.Set<Namespace>()).Throws(new Exception("Database error"));

        var exception = Assert.ThrowsException<UnknownRepositoryException>(() =>
            _namespaceRepository.AddNamespace(parentNamespace, namespaceToAdd));
        Assert.AreEqual("Database error", exception.Message);
    }

    [TestMethod]
    public void AddNamespace_WhenNamespaceWithSameNameExists_ShouldThrowInvalidNamespaceException()
    {
        var parentNamespaceId = Guid.NewGuid();
        var parentNamespace = new Namespace("ParentNamespace", null) { Id = parentNamespaceId };
        var existingNamespace = new Namespace("DuplicateNamespace", null);
        parentNamespace.AddNamespace(existingNamespace);

        var namespaceToAdd = new Namespace("DuplicateNamespace", null);

        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace> { parentNamespace }.AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var exception = Assert.ThrowsException<InvalidNamespaceException>(() =>
            _namespaceRepository.AddNamespace(parentNamespace, namespaceToAdd));
        Assert.AreEqual($"Ya existe un namespace con el nombre '{namespaceToAdd.Name}' en este nivel.", exception.Message);
    }

    [TestMethod]
    public void AddClass_WhenClassWithSameNameExists_ShouldThrowInvalidNamespaceException()
    {
        var namespaceId = Guid.NewGuid();
        var namespaceToAddClass = new Namespace("TestNamespace", null) { Id = namespaceId };
        var existingClass = new Class { Name = "DuplicateClass" };
        namespaceToAddClass.AddClass(existingClass);

        var classToAdd = new Class { Name = "DuplicateClass" };

        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace> { namespaceToAddClass }.AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var exception = Assert.ThrowsException<InvalidNamespaceException>(() =>
            _namespaceRepository.AddClass(namespaceToAddClass, classToAdd));
        Assert.AreEqual($"Ya existe una clase con el nombre '{classToAdd.Name}' en este namespace.", exception.Message);
    }

    [TestMethod]
    public void AddInterface_WhenInterfaceWithSameNameExists_ShouldThrowInvalidNamespaceException()
    {
        var namespaceId = Guid.NewGuid();
        var namespaceToAddInterface = new Namespace("TestNamespace", null) { Id = namespaceId };
        var existingInterface = new Interface { Name = "DuplicateInterface" };
        namespaceToAddInterface.AddInterface(existingInterface);

        var interfaceToAdd = new Interface { Name = "DuplicateInterface" };

        var mockDbSet = new Mock<DbSet<Namespace>>();
        var namespaces = new List<Namespace> { namespaceToAddInterface }.AsQueryable();

        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Provider).Returns(namespaces.Provider);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.Expression).Returns(namespaces.Expression);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.ElementType).Returns(namespaces.ElementType);
        mockDbSet.As<IQueryable<Namespace>>().Setup(m => m.GetEnumerator()).Returns(namespaces.GetEnumerator());

        _mockDbContext.Setup(c => c.Set<Namespace>()).Returns(mockDbSet.Object);

        var exception = Assert.ThrowsException<InvalidNamespaceException>(() =>
            _namespaceRepository.AddInterface(namespaceToAddInterface, interfaceToAdd));
        Assert.AreEqual($"Ya existe una interfaz con el nombre '{interfaceToAdd.Name}' en este namespace.", exception.Message);
    }
}
