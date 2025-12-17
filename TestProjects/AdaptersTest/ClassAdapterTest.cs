using Adapter;
using Domain;
using Domain.CustomExceptions;
using Domain.Enums;
using IAdapter;
using IServiceLogic;
using Models.Requests.ClassRequests;
using Models.Responses.ClassResponses;
using Models.Responses.MethodResponses;
using Moq;
using Attribute = Domain.Attribute;

namespace AdaptersTest;

[TestClass]
public class ClassAdapterTest
{
    private Mock<IClassService>? _classService;
    private Mock<IObjectAdapter>? _objectAdapter;
    private ClassAdapter? _classAdapter;

    [TestInitialize]
    public void Initialize()
    {
        _classService = new Mock<IClassService>(MockBehavior.Strict);
        _objectAdapter = new Mock<IObjectAdapter>(MockBehavior.Strict);
        _classAdapter = new ClassAdapter(_classService.Object, _objectAdapter.Object);
    }

    [TestMethod]
    public void GetAllClasses_ReturnsAllClassesCorrectly()
    {
        var classId = Guid.NewGuid();
        var classesInDb = new List<Class>
        {
            new Class
            {
                Id = classId,
                Name = "TestClass",
                IsAbstract = false,
                IsSealed = false,
                ParentClass = null,
                Attributes = [],
                Methods = []
            }
        };

        var expectedResponse = new List<GetClassResponse>
        {
            new GetClassResponse
            {
                Id = classId,
                Name = "TestClass",
                IsAbstract = false,
                IsSealed = false,
                ParentClass = null,
                Attributes = [],
                Methods = [],
                Namespace = "TestNamespace"
            }
        };

        _classService?.Setup(service => service.GetAllClasses()).Returns(classesInDb);
        _objectAdapter?.Setup(adapter => adapter.ConvertClassToGetClassResponse(It.IsAny<Class>()))
            .Returns((Class c) => new GetClassResponse
            {
                Id = c.Id,
                Name = c.Name,
                IsAbstract = c.IsAbstract,
                IsSealed = c.IsSealed,
                ParentClass = null,
                Attributes = [],
                Methods = [],
                Namespace = "TestNamespace"
            });
        _classAdapter = new ClassAdapter(_classService.Object, _objectAdapter.Object);

        var result = _classAdapter.GetAllClasses();

        Assert.AreEqual(expectedResponse.Count, result.Count);
        Assert.IsTrue(expectedResponse[0].AreEquivalent(expectedResponse[0], result[0]));
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidClassException))]
    public void GetAllClasses_WhenInvalidClassExceptionIsThrown_ShouldPropagateException()
    {
        _classService!.Setup(service => service.GetAllClasses())
            .Throws(new InvalidClassException("Invalid class"));

        _classAdapter!.GetAllClasses();
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void GetAllClasses_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        _classService!.Setup(service => service.GetAllClasses())
            .Throws(new ObjectNotFoundException("Object not found"));

        _classAdapter!.GetAllClasses();
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void GetAllClasses_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        _classService!.Setup(service => service.GetAllClasses())
            .Throws(new Exception("Generic error"));

        _classAdapter!.GetAllClasses();
    }

    [TestMethod]
    public void GetClassById_WhenInfoIsCorrect_ReturnsCorrectClass()
    {
        var classId = Guid.NewGuid();
        var classInDb = new Class
        {
            Id = classId,
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = []
        };

        var expectedResponse = new GetClassResponse
        {
            Id = classId,
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            Namespace = "TestNamespace"
        };

        _classService?.Setup(service => service.GetClassById(classId)).Returns(classInDb);
        _objectAdapter?.Setup(adapter => adapter.ConvertClassToGetClassResponse(It.IsAny<Class>()))
            .Returns((Class c) => new GetClassResponse
            {
                Id = c.Id,
                Name = c.Name,
                IsAbstract = c.IsAbstract,
                IsSealed = c.IsSealed,
                ParentClass = null,
                Attributes = [],
                Methods = [],
                Namespace = "TestNamespace"
            });
        _classAdapter = new ClassAdapter(_classService.Object, _objectAdapter.Object);

        var result = _classAdapter.GetClassById(classId);

        Assert.IsTrue(expectedResponse.AreEquivalent(expectedResponse, result));

        _classService.Verify(service => service.GetClassById(classId), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidClassException))]
    public void GetClassById_WhenInvalidClassExceptionIsThrown_ShouldPropagateException()
    {
        var classId = Guid.NewGuid();
        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new InvalidClassException("Invalid Class"));
        _classAdapter!.GetClassById(classId);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void GetClassById_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var classId = Guid.NewGuid();
        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new ObjectNotFoundException("Object not found"));
        _classAdapter!.GetClassById(classId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void GetClassById_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var classId = Guid.NewGuid();
        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new Exception("Generic error"));
        _classAdapter!.GetClassById(classId);
    }

    [TestMethod]
    public void CreateClass_WhenRequestIsValid_ShouldReturnCorrectResponse()
    {
        var createClassRequest = new CreateClassRequest
        {
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = null,
            Methods = null,
            Namespace = "TestNamespace"
        };

        var createdClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = createClassRequest.Name,
            IsAbstract = createClassRequest.IsAbstract,
            IsSealed = createClassRequest.IsSealed,
            ParentClass = null,
            Attributes = [],
            Methods = []
        };

        _objectAdapter?.Setup(adapter => adapter.ConvertCreateClassRequestToClass(createClassRequest))
            .Returns(createdClass);

        _classService?.Setup(service => service.CreateClass(It.IsAny<Class>()));
        _classService?.Setup(service => service.GetClassById(createdClass.Id)).Returns(createdClass);

        var result = _classAdapter?.CreateClass(createClassRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(createdClass.Id, result?.Id);
        _classService?.Verify(service => service.CreateClass(It.Is<Class>(c => c.Name == createClassRequest.Name)), Times.Once);
    }

    [TestMethod]
    public void CreateClass_WhenConversionFails_ThrowsUnknownAdapterException()
    {
        _classService?.Setup(classService => classService.CreateClass(It.IsAny<Class>())).Throws(new Exception("Service error"));
        _objectAdapter?.Setup(adapter => adapter.ConvertCreateClassRequestToClass(It.IsAny<CreateClassRequest>())).Throws(new UnknownAdapterException("Conversion error"));
        var dummyCreateRequest = new CreateClassRequest { Name = "TestClass", IsAbstract = false, IsSealed = true, ParentClass = null, Attributes = null, Methods = null, Namespace = "TestNamespace" };

        Assert.ThrowsException<UnknownAdapterException>(() => _classAdapter?.CreateClass(dummyCreateRequest));
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidClassException))]
    public void CreateClass_WhenInvalidClassExceptionIsThrown_ShouldPropagateException()
    {
        var classRequest = new CreateClassRequest
        {
            Name = "TestRequestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Namespace = "TestNamespace"
        };
        _objectAdapter!.Setup(adapter => adapter.ConvertCreateClassRequestToClass(classRequest))
            .Throws(new InvalidClassException("Invalid class"));
        _classAdapter!.CreateClass(classRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(RepeatedObjectException))]
    public void CreateClass_WhenRepeatedObjectExceptionIsThrown_ShouldPropagateException()
    {
        var classRequest = new CreateClassRequest
        {
            Name = "TestRequestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Namespace = "TestNamespace"
        };
        var classToCreate = new Class();
        _objectAdapter!.Setup(adapter => adapter.ConvertCreateClassRequestToClass(classRequest))
            .Returns(classToCreate);
        _classService!.Setup(service => service.CreateClass(classToCreate))
            .Throws(new RepeatedObjectException());
        _classAdapter!.CreateClass(classRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void CreateClass_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var classRequest = new CreateClassRequest
        {
            Name = "TestRequestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Namespace = "TestNamespace"
        };
        var classToCreate = new Class();
        _objectAdapter!.Setup(adapter => adapter.ConvertCreateClassRequestToClass(classRequest))
            .Returns(classToCreate);
        _classService!.Setup(service => service.CreateClass(classToCreate))
            .Throws(new Exception("Generic error"));
        _classAdapter!.CreateClass(classRequest);
    }

    [TestMethod]
    public void DeleteClass_WhenClassExists_ShouldDeleteClass()
    {
        var classId = Guid.NewGuid();
        var classToDelete = new Class { Id = classId, Name = "TestClass", IsAbstract = false, IsSealed = false };

        _classService?.Setup(service => service.GetClassById(classId)).Returns(classToDelete);
        _classService?.Setup(service => service.DeleteClass(classToDelete));

        _classAdapter?.DeleteClass(classId);

        _classService?.Verify(service => service.GetClassById(classId), Times.Once);
        _classService?.Verify(service => service.DeleteClass(classToDelete), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidClassException))]
    public void DeleteClass_WhenInvalidClassExceptionIsThrown_ShouldPropagateException()
    {
        var classId = Guid.NewGuid();
        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new InvalidClassException("Invalid class"));
        _classAdapter!.DeleteClass(classId);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void DeleteClass_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var classId = Guid.NewGuid();
        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new ObjectNotFoundException("Object not found"));
        _classAdapter!.DeleteClass(classId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void DeleteClass_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var classId = Guid.NewGuid();
        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new Exception("Generic error"));
        _classAdapter!.DeleteClass(classId);
    }

    [TestMethod]
    public void UpdateClass_WhenRequestIsValid_ShouldUpdateClassSuccessfully()
    {
        var classId = Guid.NewGuid();
        var updateRequest = new CreateClassRequest
        {
            Name = "UpdatedClass",
            IsAbstract = true,
            IsSealed = false,
            Namespace = "UpdatedNamespace"
        };

        var existingClass = new Class
        {
            Id = classId,
            Name = "OldClass",
            IsAbstract = false,
            IsSealed = true
        };

        var updatedClass = new Class
        {
            Id = classId,
            Name = updateRequest.Name,
            IsAbstract = updateRequest.IsAbstract,
            IsSealed = updateRequest.IsSealed
        };

        _classService?.Setup(service => service.GetClassById(classId)).Returns(existingClass);
        _objectAdapter?.Setup(adapter => adapter.ConvertCreateClassRequestToClass(updateRequest))
            .Returns(updatedClass);
        _classService?.Setup(service => service.UpdateClass(It.IsAny<Class>(), classId));

        _classAdapter?.UpdateClass(updateRequest, classId);

        _classService?.Verify(service => service.UpdateClass(It.Is<Class>(c => c.Name == updateRequest.Name), classId), Times.Once);
    }

    [TestMethod]
    public void UpdateClass_WhenConversionFails_ShouldThrowUnknownAdapterException()
    {
        var classId = Guid.NewGuid();
        var updateRequest = new CreateClassRequest { Name = "UpdatedClass", IsAbstract = false, IsSealed = false, Namespace = "DefaultNamespace" };

        _objectAdapter?.Setup(adapter => adapter.ConvertCreateClassRequestToClass(updateRequest))
            .Throws(new UnknownAdapterException("Conversion failed"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _classAdapter?.UpdateClass(updateRequest, classId));
        StringAssert.Contains(exception.Message, "Conversion failed");

        _objectAdapter?.Verify(adapter => adapter.ConvertCreateClassRequestToClass(updateRequest), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidClassException))]
    public void UpdateClass_WhenInvalidClassExceptionIsThrown_ShouldPropagateException()
    {
        var updateRequest = new CreateClassRequest
        {
            Name = "DefaultName",
            IsAbstract = false,
            IsSealed = false,
            Namespace = "DefaultNamespace"
        };
        var classId = Guid.NewGuid();

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateClassRequestToClass(updateRequest))
            .Throws(new InvalidClassException("Invalid class"));

        _classAdapter!.UpdateClass(updateRequest, classId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void UpdateClass_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var classToUpdateId = Guid.NewGuid();
        var updateRequest = new CreateClassRequest
        {
            Name = "DefaultName",
            IsAbstract = false,
            IsSealed = false,
            Namespace = "DefaultNamespace"
        };
        _classService!.Setup(service => service.GetClassById(classToUpdateId))
            .Throws(new Exception("Generic error"));

        _classAdapter!.UpdateClass(updateRequest, classToUpdateId);
    }

    [TestMethod]
    public void AreEquivalent_WhenAllPropertiesAreEqual_ShouldReturnTrue()
    {
        var class1 = new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            Namespace = "TestNamespace"
        };

        var class2 = new GetClassResponse
        {
            Id = class1.Id,
            Name = class1.Name,
            IsAbstract = class1.IsAbstract,
            IsSealed = class1.IsSealed,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            Namespace = "TestNamespace"
        };

        var result = class1.AreEquivalent(class1, class2);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void AreEquivalent_WhenParentClassIsDifferent_ShouldReturnFalse()
    {
        var class1 = new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = new GetClassResponse { Id = Guid.NewGuid(), Name = "ParentClass", IsAbstract = false, IsSealed = false, Namespace = "TestNamespace" },
            Attributes = null,
            Methods = null,
            Namespace = "TestNamespace"
        };

        var class2 = new GetClassResponse
        {
            Id = class1.Id,
            Name = class1.Name,
            IsAbstract = class1.IsAbstract,
            IsSealed = class1.IsSealed,
            ParentClass = new GetClassResponse { Id = Guid.NewGuid(), Name = "DifferentParentClass", IsAbstract = false, IsSealed = false, Namespace = "TestNamespace" },
            Attributes = null,
            Methods = null,
            Namespace = "TestNamespace"
        };

        var result = class1.AreEquivalent(class1, class2);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreEquivalent_WhenAttributesAreNullInOneClass_ShouldReturnFalse()
    {
        var class1 = new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = null,
            Methods = [],
            Namespace = "TestNamespace"
        };

        var class2 = new GetClassResponse
        {
            Id = class1.Id,
            Name = class1.Name,
            IsAbstract = class1.IsAbstract,
            IsSealed = class1.IsSealed,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            Namespace = "TestNamespace"
        };

        var result = class1.AreEquivalent(class1, class2);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreEquivalent_WhenMethodsAreDifferent_ShouldReturnFalse()
    {
        var class1 = new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = [],
            Methods = [
                new GetMethodResponse { Id = Guid.NewGuid(), Name = "Method1", ReturnType = "void", IsAbstract = false, IsSealed = false, AccessModifier = AccessType.Public }
            ],
            Namespace = "TestNamespace"
        };

        var class2 = new GetClassResponse
        {
            Id = class1.Id,
            Name = class1.Name,
            IsAbstract = class1.IsAbstract,
            IsSealed = class1.IsSealed,
            ParentClass = null,
            Attributes = [],
            Methods = [
                new GetMethodResponse { Id = Guid.NewGuid(), Name = "DifferentMethod", ReturnType = "void", IsAbstract = false, IsSealed = false, AccessModifier = AccessType.Public }
            ],
            Namespace = "TestNamespace"
        };

        var result = class1.AreEquivalent(class1, class2);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreEquivalent_WhenAllCollectionsAreEmpty_ShouldReturnTrue()
    {
        var class1 = new GetClassResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            Namespace = "TestNamespace"
        };

        var class2 = new GetClassResponse
        {
            Id = class1.Id,
            Name = class1.Name,
            IsAbstract = class1.IsAbstract,
            IsSealed = class1.IsSealed,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            Namespace = "TestNamespace"
        };

        var result = class1.AreEquivalent(class1, class2);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void AddAttribute_WhenClassIdIsValid_ShouldAddAttribute()
    {
        var classId = Guid.NewGuid();

        var classInDb = new Class
        {
            Id = classId,
            Name = "TestClass"
        };
        var attribute = new Attribute()
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            Type = classInDb
        };

        _classService!.Setup(service => service.GetClassById(classId)).Returns(classInDb);
        _classService.Setup(service => service.AddAttribute(classId, attribute));

        _classAdapter!.AddAttribute(classId, attribute);

        Assert.AreEqual(classInDb, attribute.Class);
        _classService.Verify(service => service.GetClassById(classId), Times.Once);
        _classService.Verify(service => service.AddAttribute(classId, attribute), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddAttribute_WhenClassIdDoesNotExist_ShouldThrowUnknownAdapterException()
    {
        var classId = Guid.NewGuid();
        var attribute = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            Type = new Class(),
        };

        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new UnknownAdapterException("Class not found"));

        _classAdapter!.AddAttribute(classId, attribute);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddAttribute_WhenAttributeIsNull_ShouldThrowUnknownAdapterException()
    {
        var classId = Guid.NewGuid();

        _classAdapter!.AddAttribute(classId, null!);
    }

    [TestMethod]
    public void AddMethod_WhenClassIdIsValid_ShouldAddMethod()
    {
        var classId = Guid.NewGuid();
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void"
        };
        var classInDb = new Class
        {
            Id = classId,
            Name = "TestClass"
        };

        _classService!.Setup(service => service.GetClassById(classId)).Returns(classInDb);
        _classService.Setup(service => service.AddMethod(classId, method));

        _classAdapter!.AddMethod(classId, method);

        Assert.AreEqual(classInDb, method.Class);
        _classService.Verify(service => service.GetClassById(classId), Times.Once);
        _classService.Verify(service => service.AddMethod(classId, method), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddMethod_WhenClassIdDoesNotExist_ShouldThrowUnknownAdapterException()
    {
        var classId = Guid.NewGuid();
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void"
        };

        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new KeyNotFoundException("Class not found"));

        _classAdapter!.AddMethod(classId, method);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddMethod_WhenMethodIsNull_ShouldThrowUnknownAdapterException()
    {
        var classId = Guid.NewGuid();

        _classAdapter!.AddMethod(classId, null!);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidClassException))]
    public void AddAttribute_WhenInvalidClassExceptionIsThrown_ShouldPropagateException()
    {
        var classId = Guid.NewGuid();
        var attribute = new Attribute { Id = Guid.NewGuid(), Name = "TestAttribute" };

        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new InvalidClassException("Invalid class"));

        _classAdapter!.AddAttribute(classId, attribute);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttributeException))]
    public void AddAttribute_WhenInvalidAttributeExceptionIsThrown_ShouldPropagateException()
    {
        var classId = Guid.NewGuid();
        var classInDb = new Class { Id = classId, Name = "TestClass" };
        var attribute = new Attribute { Id = Guid.NewGuid(), Name = "TestAttribute" };

        _classService!.Setup(service => service.GetClassById(classId))
            .Returns(classInDb);
        _classService.Setup(service => service.AddAttribute(classInDb.Id, attribute))
            .Throws(new InvalidAttributeException("Invalid class"));

        _classAdapter!.AddAttribute(classId, attribute);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void AddAttribute_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var classId = Guid.NewGuid();
        var attribute = new Attribute { Id = Guid.NewGuid(), Name = "TestAttribute" };

        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new ObjectNotFoundException("Object not found"));

        _classAdapter!.AddAttribute(classId, attribute);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddAttribute_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var classId = Guid.NewGuid();
        var classInDb = new Class { Id = classId, Name = "TestClass" };
        var attribute = new Attribute { Id = Guid.NewGuid(), Name = "TestAttribute" };

        _classService!.Setup(service => service.GetClassById(classId))
            .Returns(classInDb);
        _classService.Setup(service => service.AddAttribute(classInDb.Id, attribute))
            .Throws(new Exception("Generic error"));

        _classAdapter!.AddAttribute(classId, attribute);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidClassException))]
    public void AddMethod_WhenInvalidClassExceptionIsThrown_ShouldPropagateException()
    {
        var classId = Guid.NewGuid();
        var method = new Method { Id = Guid.NewGuid(), Name = "TestMethod" };

        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new InvalidClassException("Invalid class"));

        _classAdapter!.AddMethod(classId, method);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void AddMethod_WhenInvalidMethodExceptionIsThrown_ShouldPropagateException()
    {
        var classId = Guid.NewGuid();
        var classInDb = new Class { Id = classId, Name = "TestClass" };
        var method = new Method { Id = Guid.NewGuid(), Name = "TestMethod" };

        _classService!.Setup(service => service.GetClassById(classId))
            .Returns(classInDb);
        _classService.Setup(service => service.AddMethod(classInDb.Id, method))
            .Throws(new InvalidMethodException("Invalid class"));

        _classAdapter!.AddMethod(classId, method);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void AddMethod_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var classId = Guid.NewGuid();
        var method = new Method { Id = Guid.NewGuid(), Name = "TestMethod" };

        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new ObjectNotFoundException("Object not found"));

        _classAdapter!.AddMethod(classId, method);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddMethod_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var classId = Guid.NewGuid();
        var classInDb = new Class { Id = classId, Name = "TestClass" };
        var method = new Method { Id = Guid.NewGuid(), Name = "TestMethod" };

        _classService!.Setup(service => service.GetClassById(classId))
            .Returns(classInDb);
        _classService.Setup(service => service.AddMethod(classInDb.Id, method))
            .Throws(new Exception("Generic error"));

        _classAdapter!.AddMethod(classId, method);
    }

    [TestMethod]
    public void GetClassById_WhenClassIdIsEmpty_ShouldThrowInvalidClassException()
    {
        var classId = Guid.Empty;

        _classService!.Setup(service => service.GetClassById(classId))
            .Throws(new InvalidClassException("The class ID cannot be empty."));

        var exception = Assert.ThrowsException<InvalidClassException>(() => _classAdapter!.GetClassById(classId));
        Assert.AreEqual("The class ID cannot be empty.", exception.Message);
    }
}
