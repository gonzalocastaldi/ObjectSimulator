using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;
using Models.Responses.AttributeResponses;
using Models.Responses.ClassResponses;
using Moq;
using ServiceLogic;
using Attribute = Domain.Attribute;

namespace ServicesTest;

[TestClass]
public class AttributeServiceTest
{
    private IAttributeService? _attributeService;
    private Mock<IAttributeRepository>? _attributeRepository;
    private Attribute? _attribute;
    private Guid _id;

    [TestInitialize]
    public void Initialize()
    {
        _id = Guid.NewGuid();
        _attribute = new Attribute
        {
            Id = _id,
            Name = "TestAttribute",
            Type = new Domain.Class { Name = "string" },
            AccessModifier = Domain.Enums.AccessType.Public,
            Class = new Domain.Class { Name = "TestClass" }
        };
        _attributeRepository = new Mock<IAttributeRepository>();
        _attributeService = new AttributeService(_attributeRepository.Object);
    }

    [TestMethod]
    public void CreateAttribute_ShouldAddNewAttribute_WhenDataIsValid()
    {
        var parentClass = new Domain.Class { Name = "ParentClass" };
        var typeClass = new Domain.Class { Name = "string", ParentClass = parentClass };
        var instanceClass = typeClass; // Instance is set to the same type as the Type

        var attributeToCreate = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            Type = typeClass,
            Instance = instanceClass, // Ensure Instance is valid
            AccessModifier = Domain.Enums.AccessType.Public,
            Class = new Domain.Class { Name = "TestClass" }
        };

        _attributeRepository.Setup(x => x.Add(attributeToCreate)).Verifiable();
        _attributeService.CreateAttribute(attributeToCreate);

        _attributeRepository.Verify(x => x.Add(attributeToCreate), Times.Once);
    }

    [TestMethod]
    public void CreateAttribute_ShouldThrowException_WhenAttributeIsNull()
    {
        _attribute = null;

        Assert.ThrowsException<ArgumentNullException>(() => _attributeService.CreateAttribute(_attribute!));
    }

    [TestMethod]
    public void CreateAttribute_ShouldThrowException_WhenAttributeHasInvalidName()
    {
        var invalidAttribute = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = null,
            Type = new Domain.Class { Name = "string" },
            AccessModifier = Domain.Enums.AccessType.Public
        };

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeService.CreateAttribute(invalidAttribute));
    }

    [TestMethod]
    public void CreateAttribute_ShouldThrowException_WhenAttributeHasInvalidType()
    {
        var invalidAttribute = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            Type = null,
            AccessModifier = Domain.Enums.AccessType.Public,
        };

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeService.CreateAttribute(invalidAttribute));
    }

    [TestMethod]
    public void CreateAttribute_ShouldHandleException_WhenRepositoryThrowsException()
    {
        var parentClass = new Domain.Class { Name = "ParentClass" };
        var typeClass = new Domain.Class { Name = "string", ParentClass = parentClass };
        var instanceClass = typeClass; // Instance is set to the same type as the Type

        var attributeToCreate = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            Type = typeClass,
            Instance = instanceClass, // Ensure Instance is valid
            AccessModifier = Domain.Enums.AccessType.Public,
            Class = new Domain.Class { Name = "TestClass" }
        };

        _attributeRepository.Setup(x => x.Add(attributeToCreate)).Throws(new Exception("Repository error"));

        Assert.ThrowsException<InvalidOperationException>(() => _attributeService.CreateAttribute(attributeToCreate));
    }

    [TestMethod]
    public void CreateAttribute_ShouldThrowException_WhenInstanceTypeIsInvalid()
    {
        var typeClass = new Domain.Class { Name = "string", ParentClass = new Domain.Class { Name = "ParentClass" } };
        var instanceClass = new Domain.Class { Name = "OtherClass" };

        var attributeToCreate = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            Type = typeClass,
            Instance = instanceClass,
            AccessModifier = Domain.Enums.AccessType.Public,
            Class = new Domain.Class { Name = "TestClass" }
        };

        Assert.ThrowsException<InvalidOperationException>(() => _attributeService.CreateAttribute(attributeToCreate));
    }

    [TestMethod]
    public void UpdateAttribute_ShouldThrowException_WhenAttributeIsNull()
    {
        _attribute = null;

        Assert.ThrowsException<ArgumentNullException>(() => _attributeService.UpdateAttribute(_attribute!));
    }

    [TestMethod]
    public void UpdateAttribute_ShouldThrowException_WhenUpdatedNameIsInvalid()
    {
        var invalidAttribute = new Attribute
        {
            Id = _id,
            Name = null,
            Type = new Domain.Class { Name = "int" },
            AccessModifier = Domain.Enums.AccessType.Private
        };

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeService.UpdateAttribute(invalidAttribute));
    }

    [TestMethod]
    public void UpdateAttribute_ShouldThrowException_WhenUpdatedTypeIsInvalid()
    {
        var invalidAttribute = new Attribute
        {
            Id = _id,
            Name = "UpdatedAttribute",
            Type = null,
            AccessModifier = Domain.Enums.AccessType.Private
        };

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeService.UpdateAttribute(invalidAttribute));
    }

    [TestMethod]
    public void UpdateAttribute_ShouldThrowException_WhenInstanceIsAbstract()
    {
        var classForAttribute = new Domain.Class { Name = "TestClass", Attributes = [] };
        var typeClass = new Domain.Class { Name = "string", IsAbstract = true };

        var attributeToUpdate = new Attribute
        {
            Id = _id,
            Name = "UpdatedAttribute",
            Type = typeClass,
            Instance = typeClass,
            AccessModifier = Domain.Enums.AccessType.Private,
            Class = classForAttribute
        };

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeService.UpdateAttribute(attributeToUpdate));
    }

    [TestMethod]
    public void UpdateAttribute_ShouldHandleException_WhenOperationThrowsException()
    {
        var parentClass = new Domain.Class { Name = "ParentClass" };
        var typeClass = new Domain.Class { Name = "int", ParentClass = parentClass };
        var instanceClass = typeClass; // Instance is set to the same type as the Type

        var attributeToUpdate = new Attribute
        {
            Id = _id,
            Name = "UpdatedAttribute",
            Type = typeClass,
            Instance = instanceClass, // Ensure Instance is valid
            AccessModifier = Domain.Enums.AccessType.Private
        };

        _attributeRepository.Setup(x => x.UpdateAttribute(attributeToUpdate)).Throws(new Exception("Operation error"));

        Assert.ThrowsException<InvalidOperationException>(() => _attributeService.UpdateAttribute(attributeToUpdate));
    }

    [TestMethod]
    public void DeleteAttribute_ShouldThrowException_WhenIdIsInvalid()
    {
        _id = Guid.Empty;

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeService.DeleteAttribute(_id));
    }

    [TestMethod]
    public void DeleteAttribute_ShouldThrowException_WhenIdDoesNotExist()
    {
        var nonExistentId = Guid.NewGuid();

        _attributeRepository.Setup(x => x.DeleteAttribute(nonExistentId)).Throws(new InvalidAttributeException($"Attribute with ID {_id} not found."));

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeService.DeleteAttribute(nonExistentId));
    }

    [TestMethod]
    public void DeleteAttribute_ShouldRemoveAttribute_WhenIdExists()
    {
        _attributeRepository.Setup(x => x.DeleteAttribute(_id)).Verifiable();

        _attributeService.DeleteAttribute(_id);

        _attributeRepository.Verify(x => x.DeleteAttribute(_id), Times.Once);
    }

    [TestMethod]
    public void GetAllAttributes_ShouldReturnAllAttributes_WhenAttributesExist()
    {
        var attributes = new List<Attribute>
        {
            new Attribute { Id = Guid.NewGuid(), Name = "Attribute1", Type = new Domain.Class { Name = "string" }, AccessModifier = Domain.Enums.AccessType.Public },
            new Attribute { Id = Guid.NewGuid(), Name = "Attribute2", Type = new Domain.Class { Name = "int" }, AccessModifier = Domain.Enums.AccessType.Private }
        };

        _attributeRepository.Setup(x => x.GetAllAttributes()).Returns(attributes);

        var result = _attributeService.GetAllAttributes();

        Assert.AreEqual(2, result.Count());
    }

    [TestMethod]
    public void GetAllAttributes_ShouldReturnEmptyList_WhenNoAttributesExist()
    {
        var attributes = new List<Attribute>();

        _attributeRepository.Setup(x => x.GetAllAttributes()).Returns(attributes);

        var result = _attributeService.GetAllAttributes();

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetAllAttributes_WhenAttributesExist_ShouldReturnAllAttributes()
    {
        var attributes = new List<Attribute>
        {
            new Attribute { Id = Guid.NewGuid(), Name = "Attribute1", Type = new Domain.Class { Name = "string" }, AccessModifier = Domain.Enums.AccessType.Public },
            new Attribute { Id = Guid.NewGuid(), Name = "Attribute2", Type = new Domain.Class { Name = "int" }, AccessModifier = Domain.Enums.AccessType.Private }
        };

        _attributeRepository.Setup(repo => repo.GetAllAttributes()).Returns(attributes);

        var result = _attributeService.GetAllAttributes();

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count());
        CollectionAssert.AreEqual(attributes, result.ToList());
    }

    [TestMethod]
    public void GetAllAttributes_WhenNoAttributesExist_ShouldReturnEmptyList()
    {
        var attributes = new List<Attribute>();
        _attributeRepository.Setup(repo => repo.GetAllAttributes()).Returns(attributes);

        var result = _attributeService.GetAllAttributes();

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetAllAttributes_WhenRepositoryThrowsException_ShouldThrowInvalidOperationException()
    {
        _attributeRepository.Setup(repo => repo.GetAllAttributes()).Throws(new Exception("Repository error"));

        Assert.ThrowsException<InvalidOperationException>(_attributeService.GetAllAttributes);
    }

    [TestMethod]
    public void GetAttributeById_ShouldReturnAttribute_WhenIdExists()
    {
        _attributeRepository.Setup(x => x.GetAttributeById(_id)).Returns(_attribute!);

        var result = _attributeService.GetAttributeById(_id);

        Assert.AreEqual(_attribute, result);
    }

    [TestMethod]
    public void GetAttributeById_ShouldThrowException_WhenIdDoesNotExist()
    {
        var nonExistentId = Guid.NewGuid();

        _attributeRepository.Setup(x => x.GetAttributeById(nonExistentId)).Returns((Attribute?)null);

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeService.GetAttributeById(nonExistentId));
    }

    [TestMethod]
    public void GetAttributeById_WhenAttributeDoesNotExist_ShouldThrowInvalidAttributeException()
    {
        var nonExistentId = Guid.NewGuid();
        _attributeRepository.Setup(repo => repo.GetAttributeById(nonExistentId)).Returns((Attribute?)null);

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeService.GetAttributeById(nonExistentId));
    }

    [TestMethod]
    public void GetAttributeById_WhenRepositoryThrowsException_ShouldThrowInvalidOperationException()
    {
        var nonExistentId = Guid.NewGuid();
        _attributeRepository.Setup(repo => repo.GetAttributeById(nonExistentId)).Throws(new Exception("Repository error"));

        Assert.ThrowsException<InvalidOperationException>(() => _attributeService.GetAttributeById(nonExistentId));
    }

    [TestMethod]
    public void GetAttributeById_WhenRepositoryThrowsObjectNotFoundException_ShouldPropagate()
    {
        var nonExistentId = Guid.NewGuid();
        _attributeRepository.Setup(repo => repo.GetAttributeById(nonExistentId)).Throws(new ObjectNotFoundException($"Attribute with ID {nonExistentId} not found."));

        Assert.ThrowsException<ObjectNotFoundException>(() => _attributeService.GetAttributeById(nonExistentId));
    }

    [TestMethod]
    public void UpdateAttribute_WhenAttributeAlreadyExists_ShouldThrowInvalidAttributeException()
    {
        var attributeToUpdate = new Attribute
        {
            Id = _id,
            Name = "UpdatedAttribute",
            Type = new Domain.Class
            {
                Name = "int",
            },
            AccessModifier = Domain.Enums.AccessType.Private,
            Class = new Domain.Class
            {
                Name = "TestClass",
                Attributes = [
                    new Attribute { Id = Guid.NewGuid(), Name = "UpdatedAttribute", Type = new Domain.Class { Name = "string" }, AccessModifier = Domain.Enums.AccessType.Public }
                ]
            }
        };

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeService.UpdateAttribute(attributeToUpdate));
    }

    [TestMethod]
    public void DeleteAttribute_WhenAttributeNotExists_ShouldThrowObjectNotFoundException()
    {
        var nonExistentId = Guid.NewGuid();
        _attributeRepository.Setup(x => x.DeleteAttribute(nonExistentId)).Throws(new ObjectNotFoundException($"Attribute with ID {nonExistentId} not found."));

        Assert.ThrowsException<ObjectNotFoundException>(() => _attributeService.DeleteAttribute(nonExistentId));
    }

    [TestMethod]
    public void DeleteAttribute_WhenRepositoryThrowsUnexpectedException_ShouldThrowInvalidOperationException()
    {
        var validId = _id;
        _attributeRepository.Setup(x => x.DeleteAttribute(validId)).Throws(new Exception("Unexpected error"));

        Assert.ThrowsException<InvalidOperationException>(() => _attributeService.DeleteAttribute(validId));
    }

    [TestMethod]
    public void ValidateAttributeNameUniquenessInClass_WithNullAttribute_ShouldNotThrow()
    {
        var service = new AttributeService(_attributeRepository!.Object);

        service.ValidateAttributeNameUniquenessInClass(null!);
    }

    [TestMethod]
    public void ValidateAttributeNameUniquenessInClassWithClass_WhenAttributeToUpdateIsNull_ShouldNotThrow()
    {
        var classToCheck = new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            Namespace = "TestNamespace"
        };

        var service = new AttributeService(_attributeRepository!.Object);

        service.ValidateAttributeNameUniquenessInClassWithClass(null!, classToCheck);
    }

    [TestMethod]
    public void ValidateAttributeNameUniquenessInClassWithClass_ShouldNotThrow_WhenAttributeToUpdateIsNull()
    {
        var classToCheck = new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            Namespace = "TestNamespace",
            Attributes = []
        };

        var service = new AttributeService(_attributeRepository!.Object);

        service.ValidateAttributeNameUniquenessInClassWithClass(null!, classToCheck);
    }

    [TestMethod]
    public void ValidateAttributeNameUniquenessInClassWithClass_ShouldNotThrow_WhenClassAttributesAreEmpty()
    {
        var classToCheck = new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            Namespace = "TestNamespace",
            Attributes = []
        };

        var attributeToUpdate = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            AccessModifier = Domain.Enums.AccessType.Public
        };

        var service = new AttributeService(_attributeRepository!.Object);

        service.ValidateAttributeNameUniquenessInClassWithClass(attributeToUpdate, classToCheck);
    }

    [TestMethod]
    public void ValidateAttributeNameUniquenessInClassWithClass_ShouldNotThrow_WhenNoConflictingAttributesExist()
    {
        var classToCheck = new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            Namespace = "TestNamespace",
            Attributes = [
                new GetAttributeResponse { Id = Guid.NewGuid(), Name = "ExistingAttribute", AccessModifier = Domain.Enums.AccessType.Public, Type = "string", Instance = "string" }
            ]
        };

        var attributeToUpdate = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "NewAttribute", // Cambiar el nombre para evitar conflicto
            AccessModifier = Domain.Enums.AccessType.Public
        };

        var service = new AttributeService(_attributeRepository!.Object);

        service.ValidateAttributeNameUniquenessInClassWithClass(attributeToUpdate, classToCheck);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttributeException))]
    public void ValidateAttributeNameUniquenessInClassWithClass_ShouldThrow_WhenConflictingAttributeExists()
    {
        var conflictingAttributeId = Guid.NewGuid();

        var classToCheck = new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            Namespace = "TestNamespace",
            Attributes = [new GetAttributeResponse { Id = conflictingAttributeId, Name = "TestAttribute", AccessModifier = Domain.Enums.AccessType.Public, Type = "string", Instance = "string" }]
        };

        var attributeToUpdate = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            AccessModifier = Domain.Enums.AccessType.Public
        };

        var service = new AttributeService(_attributeRepository!.Object);

        service.ValidateAttributeNameUniquenessInClassWithClass(attributeToUpdate, classToCheck);
    }
}
