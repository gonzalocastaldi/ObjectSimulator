using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;
using Moq;
using ServiceLogic;

namespace ServicesTest;

[TestClass]
public class NamespaceServiceTest
{
    private Mock<INamespaceRepository>? _mockNamespaceRepository;
    private INamespaceService? _namespaceService;

    [TestInitialize]
    public void Setup()
    {
        _mockNamespaceRepository = new Mock<INamespaceRepository>();
        _namespaceService = new NamespaceService(_mockNamespaceRepository.Object);
    }

    [TestMethod]
    public void CreateNamespace_WhenNamespaceIsValid_ShouldCallAddMethod()
    {
        var validNamespace = new Namespace("ValidNamespace", null);

        _namespaceService.CreateNamespace(validNamespace);

        _mockNamespaceRepository.Verify(r => r.Add(validNamespace), Times.Once);
    }

    [TestMethod]
    public void CreateNamespace_WhenNamespaceIsInvalid_ShouldThrowInvalidNamespaceException()
    {
        var invalidNamespace = new Namespace(null, null);

        var exception = Assert.ThrowsException<InvalidNamespaceException>(() =>
            _namespaceService.CreateNamespace(invalidNamespace));
        Assert.AreEqual("Name is required", exception.Message);

        _mockNamespaceRepository.Verify(r => r.Add(It.IsAny<Namespace>()), Times.Never);
    }

    [TestMethod]
    public void CreateNamespace_WhenNamespaceAlreadyExists_ShouldThrowInvalidNamespaceException()
    {
        var namespaceName = "ValidNamespace";
        var repeatedNamespace = new Namespace(namespaceName, null);

        _mockNamespaceRepository
            .Setup(r => r.Exists(namespaceName))
            .Returns(true);

        var exception = Assert.ThrowsException<InvalidNamespaceException>(() =>
            _namespaceService.CreateNamespace(repeatedNamespace));
        Assert.AreEqual($"El namespace con el nombre {namespaceName} ya existe.", exception.Message);

        _mockNamespaceRepository.Verify(r => r.Add(It.IsAny<Namespace>()), Times.Never);
    }

    [TestMethod]
    public void GetAllNamespaces_WhenSuccessful_ShouldReturnListOfNamespaces()
    {
        var expectedNamespaces = new List<Namespace>
        {
            new Namespace("Namespace1", null),
            new Namespace("Namespace2", null)
        };
        _mockNamespaceRepository.Setup(r => r.GetAllNamespaces()).Returns(expectedNamespaces);

        var result = _namespaceService.GetAllNamespaces();

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedNamespaces.Count, result.Count);
        CollectionAssert.AreEqual(expectedNamespaces, result);
    }

    [TestMethod]
    public void GetAllNamespaces_WhenRepositoryThrowsException_ShouldThrowUnknownServiceException()
    {
        _mockNamespaceRepository.Setup(r => r.GetAllNamespaces())
            .Throws(new Exception("Error de base de datos"));

        var exception = Assert.ThrowsException<UnknownServiceException>(_namespaceService.GetAllNamespaces);
        Assert.AreEqual("Error de base de datos", exception.Message);
    }

    [TestMethod]
    public void GetNamespaceById_WhenNamespaceExists_ShouldReturnNamespace()
    {
        var namespaceId = Guid.NewGuid();
        var expectedNamespace = new Namespace("TestNamespace", null) { Id = namespaceId };
        _mockNamespaceRepository.Setup(r => r.GetNamespaceById(namespaceId))
            .Returns(expectedNamespace);

        var result = _namespaceService.GetNamespaceById(namespaceId);

        Assert.IsNotNull(result);
        Assert.AreEqual(namespaceId, result.Id);
        Assert.AreEqual(expectedNamespace.Name, result.Name);
    }

    [TestMethod]
    public void GetNamespaceById_WhenNamespaceDoesNotExist_ShouldThrowObjectNotFoundException()
    {
        var namespaceId = Guid.NewGuid();
        _mockNamespaceRepository.Setup(r => r.GetNamespaceById(namespaceId))
            .Returns((Namespace)null);

        var exception = Assert.ThrowsException<ObjectNotFoundException>(() =>
            _namespaceService.GetNamespaceById(namespaceId));
        Assert.AreEqual($"El namespace con el ID {namespaceId} no existe.", exception.Message);
    }

    [TestMethod]
    public void GetNamespaceById_WhenRepositoryThrowsException_ShouldThrowUnknownServiceException()
    {
        var namespaceId = Guid.NewGuid();
        _mockNamespaceRepository.Setup(r => r.GetNamespaceById(namespaceId))
            .Throws(new Exception("Error de base de datos"));

        var exception = Assert.ThrowsException<UnknownServiceException>(() =>
            _namespaceService.GetNamespaceById(namespaceId));
        Assert.AreEqual("Error de base de datos", exception.Message);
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

        _mockNamespaceRepository.Setup(r => r.GetNamespaceByName(namespaceName))
            .Returns(expectedNamespace);

        var result = _namespaceService.GetNamespaceByName(namespaceName);

        Assert.IsNotNull(result);
        Assert.AreEqual(namespaceName, result.Name);
        Assert.IsNotNull(result.Children);
        Assert.IsNotNull(result.Classes);
        Assert.IsNotNull(result.Interfaces);
        Assert.AreEqual(1, result.Children.Count);
        Assert.AreEqual(1, result.Classes.Count);
        Assert.AreEqual(1, result.Interfaces.Count);
    }

    [TestMethod]
    public void GetNamespaceByName_WhenNamespaceDoesNotExist_ShouldThrowObjectNotFoundException()
    {
        var namespaceName = "NonExistentNamespace";
        _mockNamespaceRepository.Setup(r => r.GetNamespaceByName(namespaceName))
            .Returns((Namespace)null);

        var exception = Assert.ThrowsException<ObjectNotFoundException>(() =>
            _namespaceService.GetNamespaceByName(namespaceName));
        Assert.AreEqual($"El namespace con el nombre {namespaceName} no existe.", exception.Message);
    }

    [TestMethod]
    public void AddNamespace_WhenParentNamespaceIsValid_ShouldCallAddNamespaceMethod()
    {
        var parentNamespace = new Namespace("ParentNamespace", null) { Id = Guid.NewGuid() };
        var namespaceToAdd = new Namespace("ChildNamespace", null);

        _namespaceService.AddNamespace(parentNamespace, namespaceToAdd);

        _mockNamespaceRepository.Verify(r => r.AddNamespace(parentNamespace, namespaceToAdd), Times.Once);
    }

    [TestMethod]
    public void AddNamespace_WhenNamespaceToAddIsInvalid_ShouldThrowInvalidNamespaceException()
    {
        var parentNamespace = new Namespace("ParentNamespace", null) { Id = Guid.NewGuid() };
        var invalidNamespace = new Namespace(null, null);

        var exception = Assert.ThrowsException<InvalidNamespaceException>(() =>
            _namespaceService.AddNamespace(parentNamespace, invalidNamespace));
        Assert.AreEqual("Name is required", exception.Message);

        _mockNamespaceRepository.Verify(r => r.AddNamespace(It.IsAny<Namespace>(), It.IsAny<Namespace>()), Times.Never);
    }

    [TestMethod]
    public void AddNamespace_WhenParentNamespaceDoesNotExist_ShouldThrowObjectNotFoundException()
    {
        var parentNamespace = new Namespace("NonExistentParentNamespace", null) { Id = Guid.NewGuid() };
        var namespaceToAdd = new Namespace("ChildNamespace", null);

        _mockNamespaceRepository.Setup(r => r.AddNamespace(parentNamespace, namespaceToAdd))
            .Throws(new ObjectNotFoundException($"El namespace padre con ID {parentNamespace.Id} no existe."));

        var exception = Assert.ThrowsException<ObjectNotFoundException>(() =>
            _namespaceService.AddNamespace(parentNamespace, namespaceToAdd));
        Assert.AreEqual($"El namespace padre con ID {parentNamespace.Id} no existe.", exception.Message);
    }

    [TestMethod]
    public void AddNamespace_WhenRepositoryThrowsException_ShouldThrowUnknownServiceException()
    {
        var parentNamespace = new Namespace("ParentNamespace", null) { Id = Guid.NewGuid() };
        var namespaceToAdd = new Namespace("ChildNamespace", null);

        _mockNamespaceRepository.Setup(r => r.AddNamespace(parentNamespace, namespaceToAdd))
            .Throws(new Exception("Database error"));

        var exception = Assert.ThrowsException<UnknownServiceException>(() =>
            _namespaceService.AddNamespace(parentNamespace, namespaceToAdd));
        Assert.AreEqual("Database error", exception.Message);
    }

    [TestMethod]
    public void AddClass_WhenClassIsValid_ShouldCallAddClassMethod()
    {
        var namespaceToAddClass = new Namespace("TestNamespace", null) { Id = Guid.NewGuid() };
        var classToAdd = new Class();

        _namespaceService.AddClass(namespaceToAddClass, classToAdd);

        _mockNamespaceRepository.Verify(r => r.AddClass(namespaceToAddClass, classToAdd), Times.Once);
    }

    [TestMethod]
    public void AddClass_WhenClassIsNull_ShouldThrowInvalidNamespaceException()
    {
        var namespaceToAddClass = new Namespace("TestNamespace", null) { Id = Guid.NewGuid() };
        Class? classToAdd = null;

        var exception = Assert.ThrowsException<InvalidNamespaceException>(() =>
            _namespaceService.AddClass(namespaceToAddClass, classToAdd!));
        Assert.AreEqual("La clase a agregar no puede ser nula.", exception.Message);

        _mockNamespaceRepository.Verify(r => r.AddClass(It.IsAny<Namespace>(), It.IsAny<Class>()), Times.Never);
    }

    [TestMethod]
    public void AddClass_WhenNamespaceDoesNotExist_ShouldThrowObjectNotFoundException()
    {
        var namespaceToAddClass = new Namespace("NonExistentNamespace", null) { Id = Guid.NewGuid() };
        var classToAdd = new Class();

        _mockNamespaceRepository.Setup(r => r.AddClass(namespaceToAddClass, classToAdd))
            .Throws(new ObjectNotFoundException($"El namespace con ID {namespaceToAddClass.Id} no existe."));

        var exception = Assert.ThrowsException<ObjectNotFoundException>(() =>
            _namespaceService.AddClass(namespaceToAddClass, classToAdd));
        Assert.AreEqual($"El namespace con ID {namespaceToAddClass.Id} no existe.", exception.Message);
    }

    [TestMethod]
    public void AddClass_WhenRepositoryThrowsException_ShouldThrowUnknownServiceException()
    {
        var namespaceToAddClass = new Namespace("TestNamespace", null) { Id = Guid.NewGuid() };
        var classToAdd = new Class();

        _mockNamespaceRepository.Setup(r => r.AddClass(namespaceToAddClass, classToAdd))
            .Throws(new Exception("Database error"));

        var exception = Assert.ThrowsException<UnknownServiceException>(() =>
            _namespaceService.AddClass(namespaceToAddClass, classToAdd));
        Assert.AreEqual("Database error", exception.Message);
    }

    [TestMethod]
    public void AddInterface_WhenInterfaceIsValid_ShouldCallAddInterfaceMethod()
    {
        var namespaceToAddInterface = new Namespace("TestNamespace", null) { Id = Guid.NewGuid() };
        var interfaceToAdd = new Interface();

        _namespaceService.AddInterface(namespaceToAddInterface, interfaceToAdd);

        _mockNamespaceRepository.Verify(r => r.AddInterface(namespaceToAddInterface, interfaceToAdd), Times.Once);
    }

    [TestMethod]
    public void AddInterface_WhenInterfaceIsNull_ShouldThrowInvalidNamespaceException()
    {
        var namespaceToAddInterface = new Namespace("TestNamespace", null) { Id = Guid.NewGuid() };
        Interface? interfaceToAdd = null;

        var exception = Assert.ThrowsException<InvalidNamespaceException>(() =>
            _namespaceService.AddInterface(namespaceToAddInterface, interfaceToAdd!));
        Assert.AreEqual("La interfaz a agregar no puede ser nula.", exception.Message);

        _mockNamespaceRepository.Verify(r => r.AddInterface(It.IsAny<Namespace>(), It.IsAny<Interface>()), Times.Never);
    }

    [TestMethod]
    public void AddInterface_WhenNamespaceDoesNotExist_ShouldThrowObjectNotFoundException()
    {
        var namespaceToAddInterface = new Namespace("NonExistentNamespace", null) { Id = Guid.NewGuid() };
        var interfaceToAdd = new Interface();

        _mockNamespaceRepository.Setup(r => r.AddInterface(namespaceToAddInterface, interfaceToAdd))
            .Throws(new ObjectNotFoundException($"El namespace con ID {namespaceToAddInterface.Id} no existe."));

        var exception = Assert.ThrowsException<ObjectNotFoundException>(() =>
            _namespaceService.AddInterface(namespaceToAddInterface, interfaceToAdd));
        Assert.AreEqual($"El namespace con ID {namespaceToAddInterface.Id} no existe.", exception.Message);
    }

    [TestMethod]
    public void AddInterface_WhenRepositoryThrowsException_ShouldThrowUnknownServiceException()
    {
        var namespaceToAddInterface = new Namespace("TestNamespace", null) { Id = Guid.NewGuid() };
        var interfaceToAdd = new Interface();

        _mockNamespaceRepository.Setup(r => r.AddInterface(namespaceToAddInterface, interfaceToAdd))
            .Throws(new Exception("Database error"));

        var exception = Assert.ThrowsException<UnknownServiceException>(() =>
            _namespaceService.AddInterface(namespaceToAddInterface, interfaceToAdd));
        Assert.AreEqual("Database error", exception.Message);
    }

    [TestMethod]
    public void Exists_WhenNamespaceExists_ShouldReturnTrue()
    {
        var namespaceName = "ExistingNamespace";
        _mockNamespaceRepository.Setup(r => r.Exists(namespaceName)).Returns(true);

        var result = _namespaceService.Exists(namespaceName);

        Assert.IsTrue(result);
        _mockNamespaceRepository.Verify(r => r.Exists(namespaceName), Times.Once);
    }

    [TestMethod]
    public void Exists_WhenNamespaceDoesNotExist_ShouldReturnFalse()
    {
        var namespaceName = "NonExistentNamespace";
        _mockNamespaceRepository.Setup(r => r.Exists(namespaceName)).Returns(false);

        var result = _namespaceService.Exists(namespaceName);

        Assert.IsFalse(result);
        _mockNamespaceRepository.Verify(r => r.Exists(namespaceName), Times.Once);
    }

    [TestMethod]
    public void Exists_WhenRepositoryThrowsException_ShouldThrowUnknownServiceException()
    {
        var namespaceName = "ErrorNamespace";
        _mockNamespaceRepository.Setup(r => r.Exists(namespaceName))
            .Throws(new Exception("Database error"));

        var exception = Assert.ThrowsException<UnknownServiceException>(() =>
            _namespaceService.Exists(namespaceName));
        Assert.AreEqual("Database error", exception.Message);
        _mockNamespaceRepository.Verify(r => r.Exists(namespaceName), Times.Once);
    }
}
