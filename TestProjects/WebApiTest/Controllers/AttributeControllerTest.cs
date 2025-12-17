using Domain.Enums;
using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.AttributeRequests;
using Models.Responses.AttributeResponses;
using Moq;
using ObjectSimulator.Controllers;

namespace WebApiTest.Controllers;

[TestClass]
public class AttributeControllerTest
{
    private AttributeController? _attributeController;
    private Mock<IAttributeAdapter>? _attributeAdapterMock;

    [TestInitialize]
    public void Initialize()
    {
        _attributeAdapterMock = new Mock<IAttributeAdapter>(MockBehavior.Strict);
        _attributeController = new AttributeController(_attributeAdapterMock.Object);
    }

    [TestMethod]
    public void GetAllAttributes_WhenAttributesExist_ShouldReturnOkWithAttributes()
    {
        var expectedAttributes = new List<GetAttributeResponse>
        {
            new GetAttributeResponse
            {
                Id = Guid.NewGuid(),
                Name = "Attribute1",
                Type = "TesClass",
                Instance = "TestInstance",
                AccessModifier = AccessType.Public
            },
            new GetAttributeResponse
            {
                Id = Guid.NewGuid(),
                Name = "Attribute2",
                Type = "TesClass",
                Instance = "TestInstance",
                AccessModifier = AccessType.Public
            }
        };

        _attributeAdapterMock!.Setup(adapter => adapter.GetAllAttributes()).Returns(expectedAttributes);

        var result = _attributeController!.GetAllAttributes();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedAttributes, okResult.Value);

        _attributeAdapterMock.Verify(adapter => adapter.GetAllAttributes(), Times.Once);
    }

    [TestMethod]
    public void GetAllAttributes_WhenNoAttributesExist_ShouldReturnOkWithEmptyList()
    {
        var expectedAttributes = new List<GetAttributeResponse>();

        _attributeAdapterMock!.Setup(adapter => adapter.GetAllAttributes()).Returns(expectedAttributes);

        var result = _attributeController!.GetAllAttributes();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedAttributes, okResult.Value);

        _attributeAdapterMock.Verify(adapter => adapter.GetAllAttributes(), Times.Once);
    }

    [TestMethod]
    public void GetAttributeById_WhenAttributeExists_ShouldReturnOkWithAttribute()
    {
        var attributeId = Guid.NewGuid();
        var expectedAttribute = new GetAttributeResponse
        {
            Id = attributeId,
            Name = "TestAttribute",
            Type = "TesClass",
            Instance = "TestInstance",
            AccessModifier = AccessType.Public
        };

        _attributeAdapterMock!.Setup(adapter => adapter.GetAttributeById(attributeId)).Returns(expectedAttribute);

        var result = _attributeController!.GetAttributeById(attributeId);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedAttribute, okResult.Value);

        _attributeAdapterMock.Verify(adapter => adapter.GetAttributeById(attributeId), Times.Once);
    }

    [TestMethod]
    public void GetAttributeById_WhenAttributeDoesNotExist_ShouldThrowKeyNotFoundException()
    {
        var attributeId = Guid.NewGuid();

        _attributeAdapterMock!.Setup(adapter => adapter.GetAttributeById(attributeId))
            .Throws(new KeyNotFoundException("Attribute not found"));

        var exception = Assert.ThrowsException<KeyNotFoundException>(() => _attributeController!.GetAttributeById(attributeId));
        Assert.AreEqual("Attribute not found", exception.Message);

        _attributeAdapterMock.Verify(adapter => adapter.GetAttributeById(attributeId), Times.Once);
    }

    [TestMethod]
    public void CreateAttribute_WhenRequestIsValid_ShouldReturnCreatedAtActionWithResponse()
    {
        var classId = Guid.NewGuid();
        var request = new CreateAttributeRequest
        {
            Name = "NewAttribute",
            Type = "string",
            Instance = "TestInstance",
            AccessModifier = "public",
        };
        var expectedResponse = new CreateAttributeResponse
        {
            Id = Guid.NewGuid(),
        };

        _attributeAdapterMock!.Setup(adapter => adapter.CreateAttribute(request, classId)).Returns(expectedResponse);

        var result = _attributeController!.CreateAttribute(request, classId);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var createdResult = result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
        Assert.AreEqual(nameof(_attributeController.CreateAttribute), createdResult!.ActionName);
        Assert.AreEqual(expectedResponse, createdResult.Value);
        Assert.AreEqual(expectedResponse.Id, createdResult.RouteValues!["id"]);

        _attributeAdapterMock.Verify(adapter => adapter.CreateAttribute(request, classId), Times.Once);
    }

    [TestMethod]
    public void CreateMethod_WhenAdapterThrowsException_ShouldThrowException()
    {
        var attributeId = Guid.NewGuid();
        var request = new CreateAttributeRequest
        {
            Name = "NewAttribute",
            Type = "string",
            Instance = "TestInstance",
            AccessModifier = "public",
        };

        _attributeAdapterMock!.Setup(adapter => adapter.CreateAttribute(request, attributeId))
            .Throws(new InvalidOperationException("Error creating attribute"));

        var exception = Assert.ThrowsException<InvalidOperationException>(() => _attributeController!.CreateAttribute(request, attributeId));
        Assert.AreEqual("Error creating attribute", exception.Message);

        _attributeAdapterMock.Verify(adapter => adapter.CreateAttribute(request, attributeId), Times.Once);
    }

    [TestMethod]
    public void UpdateAttribute_WhenRequestIsValid_ShouldReturnOkMessage()
    {
        var attributeId = Guid.NewGuid();
        var updateAttributeRequest = new UpdateAttributeRequest
        {
            Name = "UpdatedAttribute",
            Type = "TestClass",
            AccessModifier = "private",
        };

        _attributeAdapterMock!.Setup(adapter => adapter.UpdateAttribute(updateAttributeRequest, attributeId));

        var result = _attributeController?.UpdateAttribute(attributeId, updateAttributeRequest);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual("Attribute updated correctly.", okResult.Value);
        _attributeAdapterMock.Verify(adapter => adapter.UpdateAttribute(updateAttributeRequest, attributeId), Times.Once);
    }

    [TestMethod]
    public void DeleteAttribute_WhenRequestIsValid_ShouldOkMessage()
    {
        var attributeId = Guid.NewGuid();
        _attributeAdapterMock!.Setup(adapter => adapter.DeleteAttribute(attributeId));

        var result = _attributeController?.DeleteAttribute(attributeId);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual("Attribute deleted correctly.", okResult.Value);
        _attributeAdapterMock.Verify(adapter => adapter.DeleteAttribute(attributeId), Times.Once);
    }
}
