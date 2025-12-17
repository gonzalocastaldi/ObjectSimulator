using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;
using Moq;
using ServiceLogic;

namespace ServicesTest;

[TestClass]
public class InterfaceServiceTest
{
    private IInterfaceService? _interfaceService;
    private Mock<IInterfaceRepository>? _interfaceRepository;
    private Mock<IClassService>? _classService;
    private Interface? _interface;
    private Guid _id;

    [TestInitialize]
    public void Initialize()
    {
        _id = Guid.NewGuid();
        _interface = new Interface
        {
            Id = _id,
            Name = "ITestInterface",
            InterfaceMethods = [new Method("TestMethod", "void", null)]
        };
        _interfaceRepository = new Mock<IInterfaceRepository>();
        _classService = new Mock<IClassService>();
        _interfaceService = new InterfaceService(_interfaceRepository.Object, _classService.Object);
    }

    [TestMethod]
    public void CreateInterface_ShouldAddNewInterface_WhenDataIsValid()
    {
        var interfaceToCreate = _interface;

        if(interfaceToCreate == null)
        {
            throw new ArgumentNullException(nameof(interfaceToCreate));
        }

        _interfaceRepository!.Setup(x => x.Add(interfaceToCreate)).Verifiable();
        _interfaceService!.CreateInterface(interfaceToCreate);

        _interfaceRepository.Verify(x => x.Add(interfaceToCreate), Times.Once);
    }

    [TestMethod]
    public void CreateInterface_ShouldThrowException_WhenInterfaceIsNull()
    {
        _interface = null;

        Assert.ThrowsException<ArgumentNullException>(() => _interfaceService!.CreateInterface(_interface!));
    }

    [TestMethod]
    public void CreateInterface_ShouldThrowException_WhenInterfaceHasInvalidName()
    {
        var invalidInterface = new Interface
        {
            Id = Guid.NewGuid(),
            Name = null,
            InterfaceMethods = [new Method("TestMethod", "void", null)]
        };

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceService!.CreateInterface(invalidInterface));
    }

    [TestMethod]
    public void CreateInterface_ShouldThrowException_WhenInterfaceHasNoMethods()
    {
        var invalidInterface = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "ITestInterface",
            InterfaceMethods = []
        };

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceService!.CreateInterface(invalidInterface));
    }

    [TestMethod]
    public void CreateInterface_ShouldThrowException_WhenInterfaceHasNullMethods()
    {
        var invalidInterface = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "ITestInterface",
            InterfaceMethods = null
        };

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceService!.CreateInterface(invalidInterface));
    }

    [TestMethod]
    public void CreateInterface_ShouldHandleException_WhenRepositoryThrowsException()
    {
        var interfaceToCreate = _interface;

        _interfaceRepository!.Setup(x => x.Add(interfaceToCreate!)).Throws(new Exception("Repository error"));

        Assert.ThrowsException<InvalidOperationException>(() => _interfaceService!.CreateInterface(interfaceToCreate!));
    }

    [TestMethod]
    public void CheckIfInterfaceAlreadyExists_ShouldCallRepository()
    {
        var interfaceToCheck = _interface;

        _interfaceRepository!.Setup(x => x.CheckIfInterfaceAlreadyExists(interfaceToCheck!)).Verifiable();
        _interfaceService!.CheckIfInterfaceAlreadyExists(interfaceToCheck!);

        _interfaceRepository.Verify(x => x.CheckIfInterfaceAlreadyExists(interfaceToCheck!), Times.Once);
    }

    [TestMethod]
    public void CheckIfInterfaceAlreadyExists_ShouldThrowException_WhenRepositoryThrowsException()
    {
        var interfaceToCheck = _interface;

        _interfaceRepository!.Setup(x => x.CheckIfInterfaceAlreadyExists(interfaceToCheck!))
                            .Throws(new InvalidInterfaceException("Interface already exists"));

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceService!.CheckIfInterfaceAlreadyExists(interfaceToCheck!));
    }

    [TestMethod]
    public void CreateInterface_ShouldValidateInterface_BeforeAddingToRepository()
    {
        var interfaceToCreate = _interface;

        if(interfaceToCreate == null)
        {
            throw new ArgumentNullException(nameof(interfaceToCreate));
        }

        _interfaceRepository!.Setup(x => x.Add(interfaceToCreate!)).Verifiable();

        _interfaceRepository.Setup(x => x.CheckIfInterfaceAlreadyExists(interfaceToCreate!)).Verifiable();

        _interfaceService!.CreateInterface(interfaceToCreate!);

        _interfaceRepository.Verify(x => x.Add(interfaceToCreate!), Times.Once);
    }

    [TestMethod]
    public void CreateInterface_ShouldCheckIfInterfaceExists_BeforeAddingToRepository()
    {
        var interfaceToCreate = _interface;
        var checkExists = false;

        _interfaceRepository!.Setup(x => x.CheckIfInterfaceAlreadyExists(interfaceToCreate!))
                            .Callback(() => checkExists = true)
                            .Verifiable();

        _interfaceRepository.Setup(x => x.Add(interfaceToCreate!)).Verifiable();

        _interfaceService!.CreateInterface(interfaceToCreate!);

        _interfaceRepository.Verify(x => x.CheckIfInterfaceAlreadyExists(interfaceToCreate!), Times.Once);
        _interfaceRepository.Verify(x => x.Add(interfaceToCreate!), Times.Once);
        Assert.IsTrue(checkExists, "Check if interface exists was not called");
    }

    [TestMethod]
    public void DeleteInterface_ShouldThrowException_WhenIdIsInvalid()
    {
        var invalidId = Guid.Empty;

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceService!.DeleteInterface(invalidId));
    }

    [TestMethod]
    public void DeleteInterface_ShouldCallRepository_WhenIdIsValid()
    {
        var validId = _id;
        var interfaceToDelete = new Interface
        {
            Id = validId,
            Name = "ITestInterface"
        };

        _interfaceRepository!.Setup(repo => repo.GetInterfaceById(validId)).Returns(interfaceToDelete);
        _classService!.Setup(service => service.GetAllClasses()).Returns([]);
        _interfaceRepository!.Setup(x => x.DeleteInterface(validId)).Verifiable();

        _interfaceService!.DeleteInterface(validId);

        _interfaceRepository.Verify(x => x.DeleteInterface(validId), Times.Once);
    }

    [TestMethod]
    public void DeleteInterface_ShouldThrowException_WhenRepositoryThrowsException()
    {
        var validId = _id;
        var interfaceToDelete = new Interface
        {
            Id = validId,
            Name = "ITestInterface"
        };

        _interfaceRepository!.Setup(repo => repo.GetInterfaceById(validId)).Returns(interfaceToDelete);
        _classService!.Setup(service => service.GetAllClasses()).Returns([]);
        _interfaceRepository!.Setup(x => x.DeleteInterface(validId)).Throws(new InvalidInterfaceException("Interface not found"));

        var exception = Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceService!.DeleteInterface(validId));
        Assert.AreEqual("Failed to delete interface: Interface not found", exception.Message);
    }

    [TestMethod]
    public void DeleteInterface_WhenInterfaceIsBeingUsed_ShouldThrowInvalidInterfaceException()
    {
        var interfaceId = Guid.NewGuid();
        var interfaceToDelete = new Interface
        {
            Id = interfaceId,
            Name = "ITestInterface"
        };

        var classUsingInterface = new Class
        {
            Name = "TestClass",
            Interfaces = [interfaceToDelete]
        };

        _interfaceRepository!.Setup(repo => repo.GetInterfaceById(interfaceId)).Returns(interfaceToDelete);
        _classService!.Setup(service => service.GetAllClasses()).Returns([classUsingInterface]);

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceService!.DeleteInterface(interfaceId));
    }

    [TestMethod]
    public void DeleteInterface_WhenInterfaceIsNotBeingUsed_ShouldDeleteSuccessfully()
    {
        var interfaceId = Guid.NewGuid();
        var interfaceToDelete = new Interface
        {
            Id = interfaceId,
            Name = "ITestInterface"
        };

        _interfaceRepository!.Setup(repo => repo.GetInterfaceById(interfaceId)).Returns(interfaceToDelete);
        _classService!.Setup(service => service.GetAllClasses()).Returns([]);

        _interfaceService!.DeleteInterface(interfaceId);

        _interfaceRepository.Verify(repo => repo.DeleteInterface(interfaceId), Times.Once);
    }

    [TestMethod]
    public void GetAllInterfaces_ShouldReturnAllInterfaces_WhenInterfacesExist()
    {
        var interfaces = new List<Interface>
        {
            new Interface { Id = Guid.NewGuid(), Name = "IInterface1", InterfaceMethods = [new Method("Method1", "void", null)] },
            new Interface { Id = Guid.NewGuid(), Name = "IInterface2", InterfaceMethods = [new Method("Method2", "string", null)] }
        };

        _interfaceRepository!.Setup(x => x.GetAllInterfaces()).Returns(interfaces);

        var result = _interfaceService!.GetAllInterfaces();

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count());
        CollectionAssert.AreEqual(interfaces, result.ToList());
    }

    [TestMethod]
    public void GetAllInterfaces_ShouldReturnEmptyList_WhenNoInterfacesExist()
    {
        var emptyInterfaces = new List<Interface>();
        _interfaceRepository!.Setup(x => x.GetAllInterfaces()).Returns(emptyInterfaces);

        var result = _interfaceService!.GetAllInterfaces();

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetAllInterfaces_ShouldThrowException_WhenRepositoryThrowsException()
    {
        _interfaceRepository!.Setup(x => x.GetAllInterfaces()).Throws(new Exception("Repository error"));

        Assert.ThrowsException<InvalidOperationException>(() => _interfaceService!.GetAllInterfaces());
    }

    [TestMethod]
    public void GetInterfaceById_ShouldReturnInterface_WhenIdExists()
    {
        var existingId = _id;
        var expectedInterface = _interface;

        _interfaceRepository!.Setup(x => x.GetInterfaceById(existingId)).Returns(expectedInterface!);

        var result = _interfaceService!.GetInterfaceById(existingId);

        Assert.AreEqual(expectedInterface, result);
    }

    [TestMethod]
    public void GetInterfaceById_ShouldThrowException_WhenIdDoesNotExist()
    {
        var nonExistentId = Guid.NewGuid();

        _interfaceRepository!.Setup(x => x.GetInterfaceById(nonExistentId)).Returns((Interface?)null);

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceService!.GetInterfaceById(nonExistentId));
    }

    [TestMethod]
    public void GetInterfaceById_ShouldThrowException_WhenRepositoryThrowsException()
    {
        var existingId = _id;

        _interfaceRepository!.Setup(x => x.GetInterfaceById(existingId))
                           .Throws(new Exception("Repository error"));

        Assert.ThrowsException<InvalidOperationException>(() => _interfaceService!.GetInterfaceById(existingId));
    }

    [TestMethod]
    public void GetInterfaceByName_ValidName_ShouldReturnInterface()
    {
        var interfaceName = "ITestInterface";
        var expectedInterface = new Interface { Name = interfaceName };
        _interfaceRepository!.Setup(repo => repo.GetInterfaceByName(interfaceName))
            .Returns(expectedInterface);

        var result = _interfaceService!.GetInterfaceByName(interfaceName);

        Assert.IsNotNull(result);
        Assert.AreEqual(interfaceName, result.Name);
    }

    [TestMethod]
    public void GetInterfaceByName_NullOrEmptyName_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => _interfaceService!.GetInterfaceByName(null!));
        Assert.ThrowsException<ArgumentException>(() => _interfaceService!.GetInterfaceByName(string.Empty));
    }

    [TestMethod]
    public void GetInterfaceByName_NonExistingName_ShouldThrowObjectNotFoundException()
    {
        var nonExistingName = "NonExistingInterface";
        _interfaceRepository!.Setup(repo => repo.GetInterfaceByName(nonExistingName))
            .Returns((Interface?)null);

        Assert.ThrowsException<ObjectNotFoundException>(() =>
            _interfaceService!.GetInterfaceByName(nonExistingName));
    }

    [TestMethod]
    public void GetInterfaceByName_RepositoryThrowsException_ShouldThrowUnknownServiceException()
    {
        var interfaceName = "ITestInterface";
        _interfaceRepository!.Setup(repo => repo.GetInterfaceByName(interfaceName))
            .Throws(new Exception("Repository error"));

        Assert.ThrowsException<UnknownServiceException>(() =>
            _interfaceService!.GetInterfaceByName(interfaceName));
    }

    [TestMethod]
    public void DeleteInterface_WhenInterfaceIsBeingUsed_ShouldThrownInvalidInterfaceException()
    {
        var interfaceId = Guid.NewGuid();
        var interfaceToDelete = new Interface
        {
            Id = interfaceId,
            Name = "ITestInterface"
        };

        var classUsingInterface = new Class
        {
            Name = "TestClass",
            Interfaces = [interfaceToDelete]
        };

        _interfaceRepository!.Setup(repo => repo.GetInterfaceById(interfaceId)).Returns(interfaceToDelete);
        _classService!.Setup(service => service.GetAllClasses()).Returns([classUsingInterface]);

        var exception = Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceService!.DeleteInterface(interfaceId));
        Assert.AreEqual($"Failed to delete interface: No se puede eliminar la interfaz '{interfaceToDelete.Name}' porque está siendo utilizada por las siguientes clases: TestClass", exception.Message);
    }

    [TestMethod]
    public void DeleteInterface_WhenInterfaceIsNotBeingUsed_ShouldDeleteSuccessfully_()
    {
        var interfaceId = Guid.NewGuid();
        var interfaceToDelete = new Interface
        {
            Id = interfaceId,
            Name = "ITestInterface"
        };

        _interfaceRepository!.Setup(repo => repo.GetInterfaceById(interfaceId)).Returns(interfaceToDelete);
        _classService!.Setup(service => service.GetAllClasses()).Returns([]);

        _interfaceService!.DeleteInterface(interfaceId);

        _interfaceRepository.Verify(repo => repo.DeleteInterface(interfaceId), Times.Once);
    }

    [TestMethod]
    public void ValidateInterfaceMethods_WhenAllMethodsAreAbstract_ShouldNotThrowException()
    {
        var interfaceMethods = new List<Method>
        {
            new Method { Name = "Method1", IsAbstract = true },
            new Method { Name = "Method2", IsAbstract = true }
        };
        var testInterface = new Interface { Name = "TestInterface", InterfaceMethods = interfaceMethods };

        var interfaceRepositoryMock = new Mock<IInterfaceRepository>();
        var classServiceMock = new Mock<IClassService>();
        var interfaceService = new InterfaceService(interfaceRepositoryMock.Object, classServiceMock.Object);

        interfaceService.ValidateInterfaceMethods(testInterface);
    }

    [TestMethod]
    public void ValidateInterfaceMethods_WhenAnyMethodIsNotAbstract_ShouldThrowInvalidInterfaceException()
    {
        var interfaceMethods = new List<Method>
        {
            new Method { Name = "Method1", IsAbstract = true },
            new Method { Name = "Method2", IsAbstract = false }
        };
        var testInterface = new Interface { Name = "TestInterface", InterfaceMethods = interfaceMethods };

        var interfaceRepositoryMock = new Mock<IInterfaceRepository>();
        var classServiceMock = new Mock<IClassService>();
        var interfaceService = new InterfaceService(interfaceRepositoryMock.Object, classServiceMock.Object);

        var exception = Assert.ThrowsException<InvalidInterfaceException>(() =>
            interfaceService.ValidateInterfaceMethods(testInterface));

        Assert.AreEqual("Method Method2 in interface TestInterface must be abstract.", exception.Message);
    }
}
