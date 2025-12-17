using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.NamespaceRequests;
using Models.Responses.NamespaceResponses;
using Moq;
using ObjectSimulator.Controllers;

namespace WebApiTest.Controllers;

[TestClass]
public class NamespaceControllerTest
{
    private NamespaceController? _namespaceController;
    private Mock<INamespaceAdapter>? _namespaceAdapterMock;

    [TestInitialize]
    public void Initialize()
    {
        _namespaceAdapterMock = new Mock<INamespaceAdapter>(MockBehavior.Strict);
        _namespaceController = new NamespaceController(_namespaceAdapterMock.Object);
    }

    [TestMethod]
    public void CreateNamespace_WhenRequestIsValid_ShouldReturnCreatedAtAction()
    {
        var request = new CreateNamespaceRequest
        {
            Name = "TestNamespace",
            Parent = null,
        };

        var response = new CreateNamespaceResponse
        {
            Id = Guid.NewGuid(),
        };

        _namespaceAdapterMock!.Setup(adapter => adapter.CreateNamespace(request)).Returns(response);

        var result = _namespaceController!.CreateNamespace(request);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var createdResult = result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
        Assert.AreEqual(nameof(_namespaceController.CreateNamespace), createdResult.ActionName);
        Assert.AreEqual(response.Id, ((CreateNamespaceResponse)createdResult.Value!).Id);

        _namespaceAdapterMock.Verify(adapter => adapter.CreateNamespace(request), Times.Once);
    }

    [TestMethod]
    public void GetAllNamespaces_WhenCalled_ShouldReturnOkWithNamespaces()
    {
        var expectedNamespaces = new List<GetNamespaceResponse>
        {
            new GetNamespaceResponse
            {
                Id = Guid.NewGuid(),
                Name = "Namespace1",
                Parent = null,
            },
            new GetNamespaceResponse
            {
                Id = Guid.NewGuid(),
                Name = "Namespace2",
                Parent = null,
            }
        };

        _namespaceAdapterMock!.Setup(adapter => adapter.GetAllNamespaces()).Returns(expectedNamespaces);

        var result = _namespaceController!.GetAllNamespaces();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedNamespaces, okResult.Value);

        _namespaceAdapterMock.Verify(adapter => adapter.GetAllNamespaces(), Times.Once);
    }

    [TestMethod]
    public void GetNamespaceById_WhenNamespaceExists_ShouldReturnOkWithNamespace()
    {
        var namespaceId = Guid.NewGuid();
        var expectedNamespace = new GetNamespaceResponse
        {
            Id = namespaceId,
            Name = "TestNamespace",
            Parent = null,
        };

        _namespaceAdapterMock!.Setup(adapter => adapter.GetNamespaceById(namespaceId)).Returns(expectedNamespace);

        var result = _namespaceController!.GetNamespaceById(namespaceId);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedNamespace, okResult.Value);

        _namespaceAdapterMock.Verify(adapter => adapter.GetNamespaceById(namespaceId), Times.Once);
    }

    [TestMethod]
    public void GetNamespaceById_WhenNamespaceDoesNotExist_ShouldThrowException()
    {
        var namespaceId = Guid.NewGuid();

        _namespaceAdapterMock!.Setup(adapter => adapter.GetNamespaceById(namespaceId))
            .Throws(new KeyNotFoundException("Namespace not found"));

        var exception = Assert.ThrowsException<KeyNotFoundException>(() => _namespaceController!.GetNamespaceById(namespaceId));
        Assert.AreEqual("Namespace not found", exception.Message);

        _namespaceAdapterMock.Verify(adapter => adapter.GetNamespaceById(namespaceId), Times.Once);
    }
}
