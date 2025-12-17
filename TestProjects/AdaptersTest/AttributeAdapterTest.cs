using Adapter;
using Domain;
using Domain.CustomExceptions;
using Domain.Enums;
using IAdapter;
using IServiceLogic;
using Models.Requests.AttributeRequests;
using Models.Responses.AttributeResponses;
using Models.Responses.ClassResponses;
using Moq;
using Attribute = Domain.Attribute;

namespace AdaptersTest;

[TestClass]
public class AttributeAdapterTest
{
    private Mock<IAttributeService>? _attributeService;
    private Mock<IObjectAdapter>? _objectAdapter;
    private Mock<IClassAdapter>? _classAdapter;
    private AttributeAdapter? _attributeAdapter;

    [TestInitialize]
    public void Initialize()
    {
        _attributeService = new Mock<IAttributeService>(MockBehavior.Strict);
        _objectAdapter = new Mock<IObjectAdapter>(MockBehavior.Strict);
        _classAdapter = new Mock<IClassAdapter>(MockBehavior.Strict);
        _attributeAdapter = new AttributeAdapter(_attributeService.Object, _objectAdapter.Object, _classAdapter.Object);
    }

    [TestMethod]
    public void GetAllAttributes_WhenInfoIsCorrect_ShouldReturAllAttributesCorrectly()
    {
        var attributeId = Guid.NewGuid();
        var typeId = Guid.NewGuid();
        var attributesInDb = new List<Attribute>
        {
            new Attribute
            {
                Id = attributeId,
                Name = "TestAttribute",
                Type = new Class { Id = typeId, Name = "TestClass" },
                AccessModifier = AccessType.Public
            }
        };

        var expectedResponse = new List<GetAttributeResponse>
        {
            new GetAttributeResponse
            {
                Id = attributeId,
                Name = "TestAttribute",
                Type = "TesClass",
                Instance = "InstanceClass",
                AccessModifier = AccessType.Public
            }
        };

        _attributeService.Setup(x => x.GetAllAttributes()).Returns(attributesInDb);
        _objectAdapter.Setup(x => x.ConvertAttributeToGetAttributeResponse(It.IsAny<Attribute>()))
            .Returns((Attribute attribute) => new GetAttributeResponse
            {
                Id = attribute.Id,
                Name = attribute.Name,
                Type = "TesClass",
                Instance = "InstanceClass",
                AccessModifier = attribute.AccessModifier
            });

        var result = _attributeAdapter.GetAllAttributes();

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedResponse.Count, result.Count);
        Assert.IsTrue(expectedResponse[0].Id == result[0].Id &&
                      expectedResponse[0].Name == result[0].Name &&
                      expectedResponse[0].Type == result[0].Type &&
                      expectedResponse[0].AccessModifier == result[0].AccessModifier);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttributeException))]
    public void GetAllAttributes_WhenInvalidAttributeExceptionIsThrown_ShouldPropagateException()
    {
        _attributeService!.Setup(service => service.GetAllAttributes())
            .Throws(new InvalidAttributeException("Invalid attribute"));

        _attributeAdapter!.GetAllAttributes();
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void GetAllAttributes_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        _attributeService!.Setup(service => service.GetAllAttributes())
            .Throws(new ObjectNotFoundException("Object not found"));

        _attributeAdapter!.GetAllAttributes();
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void GetAllAttributes_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        _attributeService!.Setup(service => service.GetAllAttributes())
            .Throws(new Exception("Generic error"));

        _attributeAdapter!.GetAllAttributes();
    }

    [TestMethod]
    public void GetAttributeById_WhenInfoIsCorrect_ReturnsCorrectAttribute()
    {
        var attributeId = Guid.NewGuid();
        var typeId = Guid.NewGuid();
        var attributeInDb = new Attribute
        {
            Id = attributeId,
            Name = "TestAttribute",
            Type = new Domain.Class
            {
                Id = typeId,
                Name = "TestClass"
            },
            AccessModifier = AccessType.Public
        };

        var expectedResponse = new GetAttributeResponse
        {
            Id = attributeId,
            Name = "TestAttribute",
            Type = "TesClass",
            Instance = "InstanceClass",
            AccessModifier = AccessType.Public
        };

        _attributeService.Setup(x => x.GetAttributeById(attributeId)).Returns(attributeInDb);

        _objectAdapter.Setup(x => x.ConvertAttributeToGetAttributeResponse(It.IsAny<Attribute>()))
            .Returns((Attribute attribute) => new GetAttributeResponse
            {
                Id = attribute.Id,
                Name = attribute.Name,
                Type = "TesClass",
                Instance = "InstanceClass",
                AccessModifier = attribute.AccessModifier
            });

        var result = _attributeAdapter.GetAttributeById(attributeId);

        Assert.IsNotNull(result);
        Assert.IsTrue(expectedResponse.Id == result.Id &&
                        expectedResponse.Name == result.Name &&
                        expectedResponse.Type == result.Type &&
                        expectedResponse.AccessModifier == result.AccessModifier);

        _attributeService.Verify(service => service.GetAttributeById(attributeId), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttributeException))]
    public void GetAttributeById_WhenInvalidAttributeExceptionIsThrown_ShouldPropagateException()
    {
        var attributeId = Guid.NewGuid();

        _attributeService!.Setup(service => service.GetAttributeById(attributeId))
            .Throws(new InvalidAttributeException("Invalid attribute"));

        _attributeAdapter!.GetAttributeById(attributeId);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void GetAttributeById_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var attributeId = Guid.NewGuid();

        _attributeService!.Setup(service => service.GetAttributeById(attributeId))
            .Throws(new ObjectNotFoundException("Object not found"));

        _attributeAdapter!.GetAttributeById(attributeId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void GetAttributeById_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var attributeId = Guid.NewGuid();

        _attributeService!.Setup(service => service.GetAttributeById(attributeId))
            .Throws(new Exception("Generic error"));

        _attributeAdapter!.GetAttributeById(attributeId);
    }

    [TestMethod]
    public void CreateAttribute_WhenRequestIsValid_ShouldReturnCorrectResponse()
    {
        var createAttributeRequest = new CreateAttributeRequest
        {
            Name = "TestAttribute",
            Type = "TestClass",
            AccessModifier = "public",
            Instance = "InstanceClass",
        };

        var attributeToCreate = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = createAttributeRequest.Name,
            Type = new Class
            {
                Id = Guid.NewGuid(),
                Name = "TestClass"
            },
            AccessModifier = AccessType.Public,
            Class = new Class(),
        };

        _objectAdapter.Setup(x => x.ConvertCreateAttributeRequestToAttribute(createAttributeRequest)).Returns(attributeToCreate);

        _attributeService?.Setup(service => service.CreateAttribute(It.IsAny<Attribute>()));
        _attributeService?.Setup(service => service.GetAttributeById(attributeToCreate.Id)).Returns(attributeToCreate);

        // Setup for AddAttribute method in _classAdapter mock
        _classAdapter?.Setup(adapter => adapter.AddAttribute(attributeToCreate.Class.Id, attributeToCreate));
        _classAdapter?.Setup(adapter => adapter.GetClassById(It.IsAny<Guid>())).Returns(new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            Namespace = "TestNamespace"
        });
        _attributeService?.Setup(service => service.ValidateAttributeNameUniquenessInClassWithClass(It.IsAny<Attribute>(), It.IsAny<GetClassResponse>()));

        var result = _attributeAdapter.CreateAttribute(createAttributeRequest, attributeToCreate.Class.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(attributeToCreate.Id, result.Id);
        _attributeService?.Verify(service => service.CreateAttribute(It.Is<Attribute>(m => m.Name == createAttributeRequest.Name)), Times.Once);
        _classAdapter?.Verify(adapter => adapter.AddAttribute(attributeToCreate.Class.Id, attributeToCreate), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttributeException))]
    public void CreateAttribute_WhenInvalidAttributeExceptionIsThrown_ShouldPropagateException()
    {
        var attributeRequest = new CreateAttributeRequest
        {
            Name = "TestAttribute",
            Type = null,
            Instance = "InstanceClass",
            AccessModifier = "public",
        };
        var classId = Guid.NewGuid();

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateAttributeRequestToAttribute(attributeRequest))
            .Throws(new InvalidAttributeException("Invalid attribute"));

        _attributeAdapter!.CreateAttribute(attributeRequest, classId);
    }

    [TestMethod]
    [ExpectedException(typeof(RepeatedObjectException))]
    public void CreateAttribute_WhenRepeatedObjectExceptionIsThrown_ShouldPropagateException()
    {
        var attributeRequest = new CreateAttributeRequest
        {
            Name = "TestAttribute",
            Type = null,
            Instance = "InstanceClass",
            AccessModifier = "public",
        };
        var classId = Guid.NewGuid();
        var attribute = new Attribute();

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateAttributeRequestToAttribute(attributeRequest))
            .Returns(attribute);
        _attributeService!.Setup(service => service.CreateAttribute(attribute))
            .Throws(new RepeatedObjectException());
        _classAdapter!.Setup(adapter => adapter.GetClassById(It.IsAny<Guid>())).Returns(new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            Namespace = "TestNamespace"
        });

        // Configuración del mock para ValidateAttributeNameUniquenessInClassWithClass
        _attributeService!.Setup(service => service.ValidateAttributeNameUniquenessInClassWithClass(attribute, It.IsAny<GetClassResponse>()));

        _attributeAdapter!.CreateAttribute(attributeRequest, classId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void CreateAttribute_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var attributeRequest = new CreateAttributeRequest
        {
            Name = "TestAttribute",
            Type = null,
            Instance = "InstanceClass",
            AccessModifier = "public",
        };
        var classId = Guid.NewGuid();
        var attribute = new Attribute();

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateAttributeRequestToAttribute(attributeRequest))
            .Returns(attribute);
        _attributeService!.Setup(service => service.CreateAttribute(attribute))
            .Throws(new Exception("Generic error"));
        _classAdapter!.Setup(adapter => adapter.GetClassById(It.IsAny<Guid>())).Returns(new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            Namespace = "TestNamespace"
        });

        _attributeService!.Setup(service => service.CreateAttribute(attribute))
            .Throws(new RepeatedObjectException());

        _attributeAdapter!.CreateAttribute(attributeRequest, classId);
    }

    [TestMethod]
    public void DeleteAttribute_WhenAttributeExists_ShouldDeleteSuccessfully()
    {
        _attributeService.Setup(service => service.DeleteAttribute(It.IsAny<Guid>()));

        _attributeAdapter.DeleteAttribute(Guid.NewGuid());
        _attributeService.Verify(service => service.DeleteAttribute(It.IsAny<Guid>()), Times.Once);
    }

    [TestMethod]
    public void DeleteAttribute_ThrowsInvalidAdapterException()
    {
        var attributeId = Guid.NewGuid();
        _attributeService?.Setup(service => service.DeleteAttribute(attributeId)).Throws(new InvalidAttributeException("Invalid attribute"));

        var exception = Assert.ThrowsException<InvalidAttributeException>(() => _attributeAdapter.DeleteAttribute(attributeId));
        Assert.AreEqual("Invalid attribute", exception.Message);

        _attributeService.Verify(service => service.DeleteAttribute(attributeId), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttributeException))]
    public void DeleteAttribute_WhenInvalidAttributeExceptionIsThrown_ShouldPropagateException()
    {
        var attributeId = Guid.NewGuid();

        _attributeService!.Setup(service => service.DeleteAttribute(attributeId))
            .Throws(new InvalidAttributeException("Invalid attribute"));

        _attributeAdapter!.DeleteAttribute(attributeId);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void DeleteAttribute_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var attributeId = Guid.NewGuid();

        _attributeService!.Setup(service => service.DeleteAttribute(attributeId))
            .Throws(new ObjectNotFoundException("Object not found"));

        _attributeAdapter!.DeleteAttribute(attributeId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void DeleteAttribute_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var attributeId = Guid.NewGuid();

        _attributeService!.Setup(service => service.DeleteAttribute(attributeId))
            .Throws(new Exception("Generic error"));

        _attributeAdapter!.DeleteAttribute(attributeId);
    }

    [TestMethod]
    public void UpdateAttribute_WhenRequestIsValid_ShouldUpdateAttributeSuccessfully()
    {
        // Arrange
        var attributeId = Guid.NewGuid();
        var updateAttributeRequest = new UpdateAttributeRequest
        {
            Name = "UpdatedAttribute",
            Type = "UpdatedClass",
            AccessModifier = "public",
        };

        var attributeInDb = new Attribute
        {
            Id = attributeId,
            Name = "OriginalAttribute",
            Type = new Class
            {
                Id = Guid.NewGuid(),
                Name = "OriginalClass"
            },
            AccessModifier = AccessType.Public
        };

        var updatedAttribute = new Attribute
        {
            Id = attributeId,
            Name = updateAttributeRequest.Name,
            Type = new Class
            {
                Id = Guid.NewGuid(),
                Name = updateAttributeRequest.Type
            },
            AccessModifier = AccessType.Public,
        };

        _attributeService!.Setup(service => service.GetAttributeById(attributeId)).Returns(attributeInDb);
        _objectAdapter!.Setup(adapter => adapter.ConvertUpdateAttributeRequestToAttribute(updateAttributeRequest, attributeInDb))
            .Returns(updatedAttribute);
        _attributeService!.Setup(service => service.UpdateAttribute(updatedAttribute));

        // Act
        _attributeAdapter!.UpdateAttribute(updateAttributeRequest, attributeId);

        // Assert
        _attributeService.Verify(service => service.GetAttributeById(attributeId), Times.Once);
        _objectAdapter.Verify(adapter => adapter.ConvertUpdateAttributeRequestToAttribute(updateAttributeRequest, attributeInDb), Times.Once);
        _attributeService.Verify(service => service.UpdateAttribute(updatedAttribute), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttributeException))]
    public void UpdateAttribute_WhenInvalidAttributeExceptionIsThrown_ShouldPropagateException()
    {
        var updateRequest = new UpdateAttributeRequest();
        var attributeId = Guid.NewGuid();
        var attribute = new Attribute { Id = attributeId };

        _attributeService!.Setup(service => service.GetAttributeById(attributeId)).Returns(attribute);

        _objectAdapter!.Setup(adapter => adapter.ConvertUpdateAttributeRequestToAttribute(updateRequest, attribute))
            .Throws(new InvalidAttributeException("Invalid attribute"));

        _attributeAdapter!.UpdateAttribute(updateRequest, attributeId);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void UpdateAttribute_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var updateRequest = new UpdateAttributeRequest();
        var attributeId = Guid.NewGuid();
        var attribute = new Attribute { Id = attributeId };
        var updatedAttribute = new Attribute();

        _attributeService!.Setup(service => service.GetAttributeById(attributeId)).Returns(attribute);

        _objectAdapter!.Setup(adapter => adapter.ConvertUpdateAttributeRequestToAttribute(updateRequest, attribute))
            .Returns(updatedAttribute);

        _attributeService!.Setup(service => service.UpdateAttribute(updatedAttribute))
            .Throws(new ObjectNotFoundException("Object not found"));

        _attributeAdapter!.UpdateAttribute(updateRequest, attributeId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void UpdateAttribute_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var updateRequest = new UpdateAttributeRequest();
        var attributeId = Guid.NewGuid();
        var attribute = new Attribute { Id = attributeId };
        var updatedAttribute = new Attribute();

        _attributeService!.Setup(service => service.GetAttributeById(attributeId)).Returns(attribute);

        _objectAdapter!.Setup(adapter => adapter.ConvertUpdateAttributeRequestToAttribute(updateRequest, attribute))
            .Returns(updatedAttribute);

        _attributeService!.Setup(service => service.UpdateAttribute(updatedAttribute))
            .Throws(new Exception("Generic error"));

        _attributeAdapter!.UpdateAttribute(updateRequest, attributeId);
    }
}
