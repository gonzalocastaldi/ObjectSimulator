using DataAccess.Repositories;
using Domain;
using Domain.CustomExceptions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace RepositoriesTest;

[TestClass]
public class InterfaceRepositoryTest
{
    private Guid _id;
    private IQueryable<Interface>? _data;
    private Mock<DbSet<Interface>>? _mockSet;
    private Mock<DbContext>? _interfaceContextMock;
    private InterfaceRepository? _interfaceRepository;
    private Interface? _interface;

    [TestInitialize]
    public void Initialize()
    {
        _id = Guid.NewGuid();
        _interface = new Interface
        {
            Id = _id,
            Name = "ITestInterface",
            InterfaceMethods = [new Method()]
        };
        _data = new List<Interface?>
        {
            _interface
        }.AsQueryable();
        _mockSet = new Mock<DbSet<Interface>>();
        _mockSet.As<IQueryable<Interface>>().Setup(m => m.Provider).Returns(_data.Provider);
        _mockSet.As<IQueryable<Interface>>().Setup(m => m.Expression).Returns(_data.Expression);
        _mockSet.As<IQueryable<Interface>>().Setup(m => m.ElementType).Returns(_data.ElementType);
        _mockSet.As<IQueryable<Interface>>().Setup(m => m.GetEnumerator()).Returns(() => _data.GetEnumerator());
        _interfaceContextMock = new Mock<DbContext>();
        _interfaceRepository = new InterfaceRepository(_interfaceContextMock.Object);
        _interfaceContextMock.Setup(x => x.Set<Interface>()).Returns(_mockSet.Object);
    }

    [TestMethod]
    public void Add_ValidInterface_ShouldAddSuccessfully()
    {
        var interfaceToCreate = new Interface()
        {
            Id = Guid.NewGuid(),
            Name = "INewInterface",
            InterfaceMethods = [new Method()]
        };

        _mockSet?.Setup(x => x.Find(interfaceToCreate.Id)).Returns(interfaceToCreate);
        _interfaceContextMock?.Setup(x => x.SaveChanges()).Returns(1);

        _interfaceRepository?.Add(interfaceToCreate);
        var interfaceInDb = _interfaceContextMock?.Object.Set<Interface>().Find(interfaceToCreate.Id);

        Assert.AreEqual(interfaceToCreate, interfaceInDb);
    }

    [TestMethod]
    public void AddInterface_ThrowsUnknownException()
    {
        var interfaceToCreate = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "ITestInterface",
            InterfaceMethods = [new Method()]
        };

        _mockSet?.Setup(x => x.Add(It.IsAny<Interface>())).Throws(new Exception("Unknown exception"));

        Assert.ThrowsException<UnknownRepositoryException>(() => _interfaceRepository?.Add(interfaceToCreate));
    }

    [TestMethod]
    public void Add_NullInterface_ShouldThrowArgumentNullException()
    {
        Interface? anInterface = null;

        Assert.ThrowsException<ArgumentNullException>(() => _interfaceRepository?.Add(anInterface!));
    }

    [TestMethod]
    public void Add_InterfaceWithMissingRequiredFieldName_ShouldThrowValidationException()
    {
        var anInterface = new Interface
        {
            Id = Guid.NewGuid(),
            Name = null,
            InterfaceMethods = [new Method()]
        };

        Assert.ThrowsException<InvalidInterfaceException>(() => _interfaceRepository?.Add(anInterface));
    }

    [TestMethod]
    public void InterfaceWithSameNameAlreadyExists_ShouldThrowValidationException()
    {
        var anInterface = new Interface
        {
            Id = new Guid("00000000-0000-0000-0000-000000000001"),
            Name = "ITestInterface",
            InterfaceMethods = [new Method()]
        };

        _mockSet?.Setup(x => x.Find(anInterface.Id)).Returns(anInterface);

        Assert.ThrowsException<InvalidInterfaceException>(() =>
            _interfaceRepository?.CheckIfInterfaceAlreadyExists(anInterface));
    }

    [TestMethod]
    public void CheckIfInterfaceWithSameIdAlreadyExists_ShouldThrowInvalidInterfaceException()
    {
        var anInterface = new Interface
        {
            Id = _interface!.Id,
            Name = "ITestInterface",
            InterfaceMethods = [new Method()]
        };

        _mockSet?.Setup(x => x.Find(anInterface.Id)).Returns(anInterface);

        Assert.ThrowsException<InvalidInterfaceException>(() =>
            _interfaceRepository?.CheckIfInterfaceAlreadyExists(anInterface));
    }

    [TestMethod]
    public void CheckIfInterfaceAlreadyExists_NewInterface_ShouldNotThrowException()
    {
        var anInterface = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "INewInterface",
            InterfaceMethods = [new Method()]
        };

        _mockSet?.Setup(x => x.Find(anInterface.Id)).Returns(anInterface);

        try
        {
            _interfaceRepository?.CheckIfInterfaceAlreadyExists(anInterface);
            Assert.IsTrue(true);
        }
        catch
        {
            Assert.Fail("Exception was thrown when it shouldn't have been.");
        }
    }

    [TestMethod]
    public void Delete_ExistingInterface_ShouldDeleteSuccessfully()
    {
        _mockSet?.Setup(x => x.Find(_interface!.Id)).Returns(_interface);
        _interfaceContextMock?.Setup(x => x.SaveChanges()).Returns(1);

        _interfaceRepository?.DeleteInterface(_interface.Id);
        _mockSet?.Verify(m => m.Remove(It.IsAny<Interface>()), Times.Once);
    }

    [TestMethod]
    public void DeleteInterface_ThrowsUnknownRepositoryException()
    {
        _mockSet?.Setup(x => x.Find(_interface!.Id)).Returns(_interface);
        _interfaceContextMock?.Setup(x => x.SaveChanges()).Throws(new Exception("Database error"));

        Assert.ThrowsException<UnknownRepositoryException>(() =>
            _interfaceRepository?.DeleteInterface(_interface.Id));
    }

    [TestMethod]
    public void GetAllInterfaces_WhenInterfacesExist_ShouldReturnListOfInterfaces()
    {
        var result = _interfaceRepository?.GetAllInterfaces();
        Assert.IsTrue(_interface != null && result != null && result.Contains(_interface));
    }

    [TestMethod]
    public void GetAllInterfaces_WhenNoInterfacesExist_ShouldReturnEmptyList()
    {
        _data = new List<Interface>().AsQueryable();
        var mockDbSet = new Mock<DbSet<Interface>>();
        mockDbSet.As<IQueryable<Interface>>().Setup(m => m.Provider).Returns(_data.Provider);
        mockDbSet.As<IQueryable<Interface>>().Setup(m => m.Expression).Returns(_data.Expression);
        mockDbSet.As<IQueryable<Interface>>().Setup(m => m.ElementType).Returns(_data.ElementType);
        mockDbSet.As<IQueryable<Interface>>().Setup(m => m.GetEnumerator()).Returns(_data.GetEnumerator);

        var result = _interfaceRepository?.GetAllInterfaces();
        Assert.IsTrue(result != null && !result.Any());
    }

    [TestMethod]
    public void GetInterfaceById_ExistingId_ShouldReturnCorrectInterface()
    {
        _mockSet?.Setup(x => x.Find(_interface!.Id)).Returns(_interface);

        var result = _interfaceRepository?.GetInterfaceById(_interface!.Id);
        Assert.AreEqual(_interface, result);
    }

    [TestMethod]
    public void GetInterfaceById_NonExistingId_ShouldThrowNotFoundException()
    {
        var nonExistingId = Guid.NewGuid();

        _mockSet?.Setup(x => x.Find(nonExistingId)).Returns((Interface?)null);

        Assert.ThrowsException<InvalidInterfaceException>(() =>
            _interfaceRepository?.GetInterfaceById(nonExistingId));
    }

    [TestMethod]
    public void GetInterfaceById_InvalidId_ShouldThrowArgumentException()
    {
        var invalidId = Guid.Empty;
        Assert.ThrowsException<ArgumentException>(() =>
            _interfaceRepository?.GetInterfaceById(invalidId));
    }

    [TestMethod]
    public void Delete_WithEmptyGuid_ShouldThrowInvalidInterfaceException()
    {
        var emptyGuid = Guid.Empty;
        _mockSet!.Setup(x => x.Find(emptyGuid)).Returns((Interface?)null);

        Assert.ThrowsException<InvalidInterfaceException>(() =>
            _interfaceRepository!.DeleteInterface(emptyGuid));
    }

    [TestMethod]
    public void Delete_NonExistingInterface_ShouldThrowInvalidInterfaceException()
    {
        var nonExistingId = Guid.NewGuid();
        _mockSet!.Setup(x => x.Find(nonExistingId)).Returns((Interface?)null);

        Assert.ThrowsException<InvalidInterfaceException>(() =>
            _interfaceRepository!.DeleteInterface(nonExistingId));
    }

    [TestMethod]
    public void GetAllInterfaces_WithDatabaseException_ShouldThrowUnknownRepositoryException()
    {
        _mockSet!.As<IQueryable<Interface>>().Setup(m => m.Provider)
            .Throws(new Exception("Database connection error"));

        Assert.ThrowsException<UnknownRepositoryException>(() =>
            _interfaceRepository!.GetAllInterfaces());
    }

    [TestMethod]
    public void GetInterfaceById_WithDatabaseException_ShouldThrowUnknownRepositoryException()
    {
        _mockSet!.As<IQueryable<Interface>>().Setup(m => m.Provider)
            .Throws(new Exception("Database connection error"));

        Assert.ThrowsException<UnknownRepositoryException>(() =>
            _interfaceRepository!.GetInterfaceById(Guid.NewGuid()));
    }

    [TestMethod]
    public void Add_VeryLongInterfaceName_ShouldAddSuccessfully()
    {
        var longName = new string('I', 255);
        var interfaceWithLongName = new Interface
        {
            Id = Guid.NewGuid(),
            Name = longName,
            InterfaceMethods = [new Method()]
        };

        _mockSet!.Setup(x => x.Find(interfaceWithLongName.Id)).Returns(interfaceWithLongName);
        _interfaceContextMock!.Setup(x => x.SaveChanges()).Returns(1);

        _interfaceRepository!.Add(interfaceWithLongName);
        var interfaceInDb = _interfaceContextMock.Object.Set<Interface>().Find(interfaceWithLongName.Id);

        Assert.AreEqual(longName, interfaceInDb?.Name);
    }

    [TestMethod]
    public void GetInterfaceByName_ValidName_ShouldReturnCorrectInterface()
    {
        var interfaceName = "ITestInterface";
        var interfaceMethods = new List<Method> { new Method { Name = "TestMethod" } };
        var data = new List<Interface>
    {
        new Interface
        {
            Id = Guid.NewGuid(),
            Name = interfaceName,
            InterfaceMethods = interfaceMethods
        }
    }.AsQueryable();

        _mockSet?.As<IQueryable<Interface>>().Setup(m => m.Provider).Returns(data.Provider);
        _mockSet?.As<IQueryable<Interface>>().Setup(m => m.Expression).Returns(data.Expression);
        _mockSet?.As<IQueryable<Interface>>().Setup(m => m.ElementType).Returns(data.ElementType);
        _mockSet?.As<IQueryable<Interface>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        var result = _interfaceRepository?.GetInterfaceByName(interfaceName);

        Assert.IsNotNull(result);
        Assert.AreEqual(interfaceName, result?.Name);
        Assert.IsNotNull(result?.InterfaceMethods);
        Assert.AreEqual(1, result?.InterfaceMethods.Count);
        Assert.AreEqual("TestMethod", result?.InterfaceMethods.First().Name);
    }

    [TestMethod]
    public void GetInterfaceByName_NonExistingName_ShouldThrowInvalidInterfaceException()
    {
        var nonExistingName = "NonExistingInterface";
        var data = new List<Interface>().AsQueryable(); // Empty dataset to simulate no matching interface

        _mockSet?.As<IQueryable<Interface>>().Setup(m => m.Provider).Returns(data.Provider);
        _mockSet?.As<IQueryable<Interface>>().Setup(m => m.Expression).Returns(data.Expression);
        _mockSet?.As<IQueryable<Interface>>().Setup(m => m.ElementType).Returns(data.ElementType);
        _mockSet?.As<IQueryable<Interface>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator);

        Assert.ThrowsException<InvalidInterfaceException>(() =>
            _interfaceRepository?.GetInterfaceByName(nonExistingName));
    }

    [TestMethod]
    public void GetInterfaceByName_NullName_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            _interfaceRepository?.GetInterfaceByName(null!));
    }

    [TestMethod]
    public void GetInterfaceByName_EmptyName_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            _interfaceRepository?.GetInterfaceByName(string.Empty));
    }

    [TestMethod]
    public void GetInterfaceByName_WithDatabaseException_ShouldThrowUnknownRepositoryException()
    {
        _mockSet?.As<IQueryable<Interface>>().Setup(m => m.Provider)
            .Throws(new Exception("Database connection error"));

        Assert.ThrowsException<UnknownRepositoryException>(() =>
            _interfaceRepository?.GetInterfaceByName("ITestInterface"));
    }
}
