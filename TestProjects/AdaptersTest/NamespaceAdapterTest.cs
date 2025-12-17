using Adapter;
using Domain;
using Domain.CustomExceptions;
using IAdapter;
using IServiceLogic;
using Models.Requests.NamespaceRequests;
using Models.Responses.NamespaceResponses;
using Moq;

namespace AdaptersTest;

[TestClass]
public class NamespaceAdapterTest
{
    private INamespaceAdapter? _namespaceAdapter;
    private Mock<INamespaceService>? _namespaceService;
    private Mock<IObjectAdapter>? _objectAdapter;
    private Guid _id;

    [TestInitialize]
    public void Initialize()
    {
        _id = Guid.NewGuid();
        _namespaceService = new Mock<INamespaceService>();
        _objectAdapter = new Mock<IObjectAdapter>();
        _namespaceAdapter = new NamespaceAdapter(_namespaceService.Object, _objectAdapter.Object);
    }

    [TestMethod]
    public void GetAllNamespaces_WhenNamespacesExist_ShouldReturnListOfNamespaces()
    {
        var namespacesInDb = new List<Namespace>
        {
            new() { Id = Guid.NewGuid(), Name = "Namespace1" },
            new() { Id = Guid.NewGuid(), Name = "Namespace2" }
        };

        var expectedResponses = new List<GetNamespaceResponse>
        {
            new()
            {
                Id = namespacesInDb[0].Id,
                Name = "Namespace1",
                Parent = null
            },
            new()
            {
                Id = namespacesInDb[1].Id,
                Name = "Namespace2",
                Parent = null
            }
        };

        _namespaceService!.Setup(service => service.GetAllNamespaces()).Returns(namespacesInDb);
        _objectAdapter!.Setup(adapter => adapter.ConvertNamespaceToGetNamespaceResponse(It.IsAny<Namespace>()))
            .Returns((Namespace ns) => new GetNamespaceResponse
            {
                Id = ns.Id,
                Name = ns.Name,
                Parent = null
            });

        var result = _namespaceAdapter!.GetAllNamespaces();

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);

        for(var i = 0; i < result.Count; i++)
        {
            Assert.AreEqual(expectedResponses[i].Id, result[i].Id);
            Assert.AreEqual(expectedResponses[i].Name, result[i].Name);
            Assert.AreEqual(expectedResponses[i].Parent, result[i].Parent);
        }
    }

    [TestMethod]
    public void GetAllNamespaces_WhenNoNamespacesExist_ShouldReturnEmptyList()
    {
        _namespaceService!.Setup(service => service.GetAllNamespaces()).Returns([]);

        var result = _namespaceAdapter!.GetAllNamespaces();

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void GetAllNamespaces_WhenInvalidNamespaceExceptionThrown_ShouldPropagate()
    {
        _namespaceService!.Setup(service => service.GetAllNamespaces())
            .Throws(new InvalidNamespaceException("Invalid namespace"));

        Assert.ThrowsException<InvalidNamespaceException>(() => _namespaceAdapter!.GetAllNamespaces());
    }

    [TestMethod]
    public void GetAllNamespaces_WhenServiceThrowsException_ShouldThrowUnknownAdapterException()
    {
        _namespaceService!.Setup(service => service.GetAllNamespaces())
            .Throws(new Exception("Service error"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _namespaceAdapter!.GetAllNamespaces());
        Assert.AreEqual("Error al obtener todos los namespaces: Service error", exception.Message);
    }

    [TestMethod]
    public void GetAllNamespaces_WhenObjectNotFoundExceptionThrown_ShouldPropagate()
    {
        _namespaceService!.Setup(service => service.GetAllNamespaces())
            .Throws(new ObjectNotFoundException("Namespace not found"));

        Assert.ThrowsException<ObjectNotFoundException>(() => _namespaceAdapter!.GetAllNamespaces());
    }

    [TestMethod]
    public void GetNamespaceById_WhenNamespaceExists_ShouldReturnNamespace()
    {
        var namespaceInDb = new Namespace { Id = _id, Name = "TestNamespace" };
        var expectedResponse = new GetNamespaceResponse
        {
            Id = _id,
            Name = "TestNamespace",
            Parent = null
        };

        _namespaceService!.Setup(service => service.GetNamespaceById(_id)).Returns(namespaceInDb);
        _objectAdapter!.Setup(adapter => adapter.ConvertNamespaceToGetNamespaceResponse(namespaceInDb))
            .Returns(expectedResponse);

        var result = _namespaceAdapter!.GetNamespaceById(_id);

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedResponse.Id, result.Id);
        Assert.AreEqual(expectedResponse.Name, result.Name);
    }

    [TestMethod]
    public void GetNamespaceById_WhenNamespaceDoesNotExist_ShouldThrowObjectNotFoundException()
    {
        _namespaceService!.Setup(service => service.GetNamespaceById(_id))
            .Throws(new ObjectNotFoundException("Namespace not found"));

        Assert.ThrowsException<ObjectNotFoundException>(() => _namespaceAdapter!.GetNamespaceById(_id));
    }

    [TestMethod]
    public void GetNamespaceById_WhenInvalidNamespaceExceptionThrown_ShouldPropagate()
    {
        _namespaceService!.Setup(service => service.GetNamespaceById(_id))
            .Throws(new InvalidNamespaceException("Invalid namespace"));

        Assert.ThrowsException<InvalidNamespaceException>(() => _namespaceAdapter!.GetNamespaceById(_id));
    }

    [TestMethod]
    public void GetNamespaceById_WhenServiceThrowsException_ShouldThrowUnknownAdapterException()
    {
        _namespaceService!.Setup(service => service.GetNamespaceById(_id))
            .Throws(new Exception("Service error"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _namespaceAdapter!.GetNamespaceById(_id));
        Assert.AreEqual($"Error al obtener el namespace con ID {_id}: Service error", exception.Message);
    }

    [TestMethod]
    public void GetNamespaceById_WhenMappingFails_ShouldThrowUnknownAdapterException()
    {
        var namespaceInDb = new Namespace { Id = _id, Name = "TestNamespace" };

        _namespaceService!.Setup(service => service.GetNamespaceById(_id)).Returns(namespaceInDb);
        _objectAdapter!.Setup(adapter => adapter.ConvertNamespaceToGetNamespaceResponse(namespaceInDb))
            .Throws(new Exception("Mapping error"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _namespaceAdapter!.GetNamespaceById(_id));
        Assert.AreEqual($"Error al obtener el namespace con ID {_id}: Mapping error", exception.Message);
    }

    [TestMethod]
    public void CreateNamespace_WhenRequestIsValid_ShouldCreateAndReturnNamespace()
    {
        var request = new CreateNamespaceRequest { Name = "NewNamespace" };
        var namespaceToCreate = new Namespace { Id = _id, Name = "NewNamespace" };
        var expectedResponse = new CreateNamespaceResponse { Id = _id };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateNamespaceRequestToNamespace(request))
            .Returns(namespaceToCreate);
        _namespaceService!.Setup(service => service.CreateNamespace(namespaceToCreate)).Verifiable();

        var result = _namespaceAdapter!.CreateNamespace(request);

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedResponse.Id, result.Id);
        _namespaceService.Verify(service => service.CreateNamespace(namespaceToCreate), Times.Once);
    }

    [TestMethod]
    public void CreateNamespace_WhenNamespaceAlreadyExists_ShouldThrowRepeatedObjectException()
    {
        var request = new CreateNamespaceRequest { Name = "ExistingNamespace" };
        var namespaceToCreate = new Namespace { Id = _id, Name = "ExistingNamespace" };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateNamespaceRequestToNamespace(request))
            .Returns(namespaceToCreate);
        _namespaceService!.Setup(service => service.CreateNamespace(namespaceToCreate))
            .Throws(new RepeatedObjectException());

        Assert.ThrowsException<RepeatedObjectException>(() => _namespaceAdapter!.CreateNamespace(request));
    }

    [TestMethod]
    public void CreateNamespace_WhenRequestConversionFails_ShouldPropagateInvalidNamespaceException()
    {
        var request = new CreateNamespaceRequest { Name = "InvalidNamespace" };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateNamespaceRequestToNamespace(request))
            .Throws(new InvalidNamespaceException("Invalid namespace"));

        Assert.ThrowsException<InvalidNamespaceException>(() => _namespaceAdapter!.CreateNamespace(request));
    }

    [TestMethod]
    public void CreateNamespace_WhenServiceThrowsException_ShouldThrowUnknownAdapterException()
    {
        var request = new CreateNamespaceRequest { Name = "NewNamespace" };
        var namespaceToCreate = new Namespace { Id = _id, Name = "NewNamespace" };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateNamespaceRequestToNamespace(request))
            .Returns(namespaceToCreate);
        _namespaceService!.Setup(service => service.CreateNamespace(namespaceToCreate))
            .Throws(new Exception("Service error"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _namespaceAdapter!.CreateNamespace(request));
        Assert.AreEqual("Error al crear el namespace: Service error", exception.Message);
    }

    [TestMethod]
    public void CreateNamespace_WhenServiceThrowsInvalidNamespaceException_ShouldPropagate()
    {
        var request = new CreateNamespaceRequest { Name = "InvalidNamespace" };
        var namespaceToCreate = new Namespace { Id = _id, Name = "InvalidNamespace" };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateNamespaceRequestToNamespace(request))
            .Returns(namespaceToCreate);
        _namespaceService!.Setup(service => service.CreateNamespace(namespaceToCreate))
            .Throws(new InvalidNamespaceException("Test exception"));

        Assert.ThrowsException<InvalidNamespaceException>(() => _namespaceAdapter!.CreateNamespace(request));
    }

    [TestMethod]
    public void CreateNamespace_WhenMappingThrowsGenericException_ShouldThrowUnknownAdapterException()
    {
        var request = new CreateNamespaceRequest { Name = "ThrowingNamespace" };
        _objectAdapter!.Setup(adapter => adapter.ConvertCreateNamespaceRequestToNamespace(request))
            .Throws(new Exception("Unexpected error during conversion"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _namespaceAdapter!.CreateNamespace(request));
        Assert.AreEqual("Error al crear el namespace: Unexpected error during conversion", exception.Message);
    }

    [TestMethod]
    public void GetAllNamespaces_WhenObjectAdapterThrowsException_ShouldThrowUnknownAdapterException()
    {
        var mockNamespace = new Namespace { Id = Guid.NewGuid(), Name = "FaultyNS" };
        _namespaceService!.Setup(service => service.GetAllNamespaces()).Returns([mockNamespace]);
        _objectAdapter!.Setup(adapter => adapter.ConvertNamespaceToGetNamespaceResponse(mockNamespace))
            .Throws(new Exception("Mapping failed"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _namespaceAdapter!.GetAllNamespaces());
        Assert.AreEqual("Error al obtener todos los namespaces: Mapping failed", exception.Message);
    }
}
