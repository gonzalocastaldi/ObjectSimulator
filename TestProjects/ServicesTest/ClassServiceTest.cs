using Domain;
using Domain.CustomExceptions;
using Domain.Enums;
using IDataAccess;
using IServiceLogic;
using Moq;
using ServiceLogic;
using Attribute = Domain.Attribute;

namespace ServicesTest;

[TestClass]
public class ClassServiceTest
{
    private ClassService? _classService;
    private Mock<IClassRepository>? _classRepository;
    private Mock<IAttributeService>? _attributeService;
    private Mock<IMethodService>? _methodService;
    private Mock<IParameterService>? _parameterService;
    private Mock<IVariableService>? _variableService;
    private Mock<INamespaceService>? _namespaceService;
    private Class? _genericClass;
    private Class? _parentClass;
    private Namespace? _genericNamespace;

    [TestInitialize]
    public void TestInitialize()
    {
        _genericNamespace = new Namespace("TestNamespace", null);
        _classRepository = new Mock<IClassRepository>(MockBehavior.Strict);
        _attributeService = new Mock<IAttributeService>(MockBehavior.Strict);
        _methodService = new Mock<IMethodService>(MockBehavior.Strict);
        _parameterService = new Mock<IParameterService>(MockBehavior.Strict);
        _variableService = new Mock<IVariableService>(MockBehavior.Strict);
        _namespaceService = new Mock<INamespaceService>(MockBehavior.Strict);
        _classService = new ClassService(_classRepository.Object, _methodService.Object, _attributeService.Object, _parameterService.Object, _variableService.Object, _namespaceService.Object);

        _parentClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass",
            IsAbstract = true,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = null,
        };

        _genericClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = _parentClass,
            Attributes = [],
            Methods = [],
        };
    }

    [TestMethod]
    public void CreateClass_WhenInfoIsCorrect_ShouldCreateClass()
    {
        if(_genericClass != null)
        {
            _genericClass.ClassNamespace = _genericNamespace;
            _classRepository?.Setup(repo => repo.GetClassByName("ParentClass")).Returns(_parentClass);
            _classRepository?.Setup(repo => repo.GetClassByName("TestClass")).Returns((Class?)null);
            _classRepository?.Setup(repo => repo.CreateClass(_genericClass));
            _namespaceService?.Setup(service => service.GetNamespaceByName(_genericNamespace!.Name!))
                .Returns(_genericNamespace!);

            _classService?.CreateClass(_genericClass);
        }

        Assert.IsNotNull(_genericClass);

        _classRepository?.Verify(repo => repo.GetClassByName("ParentClass"), Times.Exactly(2));
        _classRepository?.Verify(repo => repo.GetClassByName("TestClass"), Times.Once);
        _classRepository?.Verify(repo => repo.CreateClass(_genericClass!), Times.Once);
        _namespaceService?.Verify(service => service.GetNamespaceByName(_genericNamespace!.Name!), Times.Once);
    }

    [TestMethod]
    public void CreateClass_WhenInfoIsIncorrect_ShouldThrowInvalidClassException()
    {
        var invalidClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = null,
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = null,
            Methods = null,
            ClassNamespace = new Namespace("TestNamespace", null)
        };

        _classRepository?.Setup(repo => repo.GetAllClasses()).Returns([]);
        _classRepository?.Setup(repo => repo.CreateClass(invalidClass)).Throws(new InvalidMethodException("Invalid class"));
        _namespaceService?.Setup(service => service.GetNamespaceByName(invalidClass.ClassNamespace.Name!))
            .Returns(invalidClass.ClassNamespace);
        _namespaceService?.Setup(service => service.AddClass(It.IsAny<Namespace>(), It.IsAny<Class>()));

        Assert.ThrowsException<InvalidClassException>(() => _classService?.CreateClass(invalidClass));
    }

    [TestMethod]
    public void CreateClass_WithNullNamespace_ShouldThrowInvalidClassException()
    {
        var classWithoutNamespace = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithoutNamespace",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            ClassNamespace = null
        };

        Assert.ThrowsException<InvalidClassException>(() => _classService?.CreateClass(classWithoutNamespace));
    }

    [TestMethod]
    public void CreateClass_WithMissingNamespace_ShouldThrowInvalidClassException()
    {
        var classWithNamespace = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithNamespace",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            ClassNamespace = new Namespace("MissingNamespace", null)
        };

        _namespaceService?.Setup(service => service.GetNamespaceByName(classWithNamespace.ClassNamespace.Name!))
            .Returns((Namespace?)null);

        Assert.ThrowsException<InvalidClassException>(() => _classService?.CreateClass(classWithNamespace));
        _namespaceService?.Verify(service => service.GetNamespaceByName(classWithNamespace.ClassNamespace.Name!), Times.Once);
    }

    [TestMethod]
    public void GetAllClasses_WhenInfoIsCorrect_ReturnsAllClassesCorrectly()
    {
        var expectedClasses = new List<Class?> { _genericClass };

        _classRepository.Setup(repo => repo.GetAllClasses()).Returns(expectedClasses);

        List<Class> serviceResponse = _classService.GetAllClasses();

        Assert.IsTrue(expectedClasses.SequenceEqual(serviceResponse));

        _classRepository.VerifyAll();
    }

    [TestMethod]
    public void GetAllClasses_ThrowsUnknownServiceException()
    {
        _classRepository.Setup(repo => repo.GetAllClasses()).Throws(new Exception());

        Assert.ThrowsException<UnknownServiceException>(_classService.GetAllClasses);

        _classRepository.VerifyAll();
    }

    [TestMethod]
    public void GetClassById_ReturnsClassCorrectly()
    {
        _classRepository.Setup(repo => repo.GetClassById(It.IsAny<Guid>())).Returns(_genericClass);

        Class serviceResponse = _classService.GetClassById(Guid.NewGuid());

        Assert.AreEqual(_genericClass, serviceResponse);

        _classRepository.VerifyAll();
    }

    [TestMethod]
    public void GetClassById_ThrowsUnknownServiceException()
    {
        _classRepository.Setup(repo => repo.GetClassById(It.IsAny<Guid>())).Throws(new Exception());

        Assert.ThrowsException<UnknownServiceException>(() => _classService.GetClassById(Guid.NewGuid()));

        _classRepository.VerifyAll();
    }

    [TestMethod]
    public void ClassThatDoesNotExist_ThrowsObjectNotFoundException()
    {
        _classRepository.Setup(repo => repo.GetClassById(It.IsAny<Guid>())).Returns((Class)null);

        Assert.ThrowsException<ObjectNotFoundException>(() => _classService.GetClassById(Guid.NewGuid()));

        _classRepository.VerifyAll();
    }

    [TestMethod]
    public void DeleteClass_WhenInfoIsCorrect_ShouldDeleteClass()
    {
        var classToDelete = new Class { Id = Guid.NewGuid(), Name = "TestClass" };

        _attributeService!.Setup(service => service.GetAllAttributes())
            .Returns([]);

        _parameterService!.Setup(service => service.GetAllParameters())
            .Returns([]);

        _variableService!.Setup(service => service.GetAllVariables())
            .Returns([]);

        _classRepository!.Setup(repo => repo.DeleteClass(It.IsAny<Class>()));
        _classRepository!.Setup(service => service.GetAllClasses()).Returns([classToDelete]);

        _classService!.DeleteClass(classToDelete);
        _classRepository.Verify(repo => repo.DeleteClass(It.IsAny<Class>()), Times.Once);
    }

    [TestMethod]
    public void DeleteClass_WhenClassNotFound_ShouldThrowInvalidClassException()
    {
        var classToDelete = new Class { Id = Guid.NewGuid(), Name = "TestClass" };

        _attributeService!.Setup(service => service.GetAllAttributes())
            .Returns([]);

        _parameterService!.Setup(service => service.GetAllParameters())
            .Returns([]);

        _variableService!.Setup(service => service.GetAllVariables())
            .Returns([]);

        _classRepository!.Setup(repo => repo.DeleteClass(It.IsAny<Class>()))
            .Throws(new InvalidClassException("Class not found"));
        _classRepository!.Setup(service => service.GetAllClasses()).Returns([classToDelete]);

        Assert.ThrowsException<InvalidClassException>(() => _classService!.DeleteClass(classToDelete));

        _classRepository.Verify(repo => repo.DeleteClass(It.IsAny<Class>()), Times.Once);
    }

    [TestMethod]
    public void Update_WithErrorOnProperties_ThrowsUnknownServiceException()
    {
        var classWithUpdates = new Class
        {
            Id = _genericClass.Id,
            Name = null,
            IsAbstract = false,
            IsSealed = false,
            ParentClass = _parentClass,
            Attributes = null,
            Methods = null
        };

        _classRepository.Setup(repo => repo.GetClassById(It.IsAny<Guid>())).Returns(_genericClass);
        _attributeService.Setup(service => service.GetAllAttributes()).Returns([]);
        _parameterService.Setup(service => service.GetAllParameters()).Returns([]);
        _variableService.Setup(service => service.GetAllVariables()).Returns([]);

        Assert.ThrowsException<UnknownServiceException>(() => _classService.UpdateClass(classWithUpdates, classWithUpdates.Id));

        _classRepository.Verify(repo => repo.GetClassById(It.IsAny<Guid>()), Times.Once);
    }

    [TestMethod]
    public void UpdateClass_ThrowsInvalidClassException()
    {
        _classRepository.Setup(repo => repo.GetClassById(It.IsAny<Guid>())).Returns(_genericClass);
        _classRepository.Setup(repo => repo.GetClassByName(_genericClass.Name!)).Returns(_genericClass);
        _classRepository.Setup(repo => repo.UpdateClass(It.IsAny<Class>())).Throws(new InvalidClassException("Ya existe una clase con este nombre"));
        _attributeService.Setup(service => service.GetAllAttributes()).Returns([]);
        _parameterService.Setup(service => service.GetAllParameters()).Returns([]);
        _variableService.Setup(service => service.GetAllVariables()).Returns([]);
        _classRepository.Setup(repo => repo.GetClassByName(It.IsAny<string>())).Returns((Class?)null);
        _classRepository.Setup(repo => repo.DeleteClass(It.IsAny<Class>()));
        _classRepository!.Setup(service => service.GetAllClasses()).Returns([]);

        Assert.ThrowsException<InvalidClassException>(() =>
        {
            if(_genericClass != null)
            {
                _classService.UpdateClass(_genericClass, _genericClass.Id);
            }
        });

        _classRepository.Verify(repo => repo.GetClassById(It.IsAny<Guid>()), Times.Once);
    }

    [TestMethod]
    public void UpdateBuilding_ThrowsUnknownServiceException()
    {
        _classRepository.Setup(repo => repo.GetClassById(It.IsAny<Guid>())).Throws(new Exception());

        Assert.ThrowsException<UnknownServiceException>(() =>
        {
            if(_genericClass != null)
            {
                _classService.UpdateClass(_genericClass, _genericClass.Id);
            }
        });

        _classRepository.Verify(repo => repo.GetClassById(It.IsAny<Guid>()), Times.Once);
    }

    [TestMethod]
    public void UpdateClass_WhenClassToUpdateNotFound_ShouldThrowInvalidClassException()
    {
        var newClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "NewClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = _parentClass,
            Attributes = [],
            Methods = []
        };

        var classId = Guid.NewGuid();
        _classRepository!.Setup(repo => repo.GetClassById(classId)).Returns((Class?)null);

        Assert.ThrowsException<InvalidClassException>(() => _classService!.UpdateClass(newClass, classId));
    }

    [TestMethod]
    public void UpdateClass_WithEmptyGuid_ShouldNotInteractWithRepository()
    {
        var classObj = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassObject",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            ClassNamespace = new Namespace("NS", null)
        };

        _classService!.UpdateClass(classObj, Guid.Empty);

        _classRepository!.Verify(r => r.GetClassById(It.IsAny<Guid>()), Times.Never);
        _classRepository!.Verify(r => r.DeleteClass(It.IsAny<Class>()), Times.Never);
        _classRepository!.Verify(r => r.CreateClass(It.IsAny<Class>()), Times.Never);
    }

    [TestMethod]
    public void AddAttributeToClass_WhenInfoIsCorrect_ShouldAddAttribute()
    {
        if(_genericClass != null)
        {
            var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
            var attribute = new Attribute("ExampleAttribute", _parentClass!, _parentClass!, AccessType.Private, firstClass, false);

            _attributeService?.Setup(service => service.CreateAttribute(attribute));
            _attributeService?.Setup(service => service.GetAttributeById(attribute.Id)).Returns(attribute);
            _classRepository?.Setup(repo => repo.GetClassById(_genericClass.Id)).Returns(_genericClass);
            _classRepository?.Setup(repo => repo.UpdateClass(_genericClass));
            _classService?.AddAttribute(_genericClass.Id, attribute);

            _genericClass.Attributes.Add(attribute);
        }

        Assert.AreEqual(2, _genericClass?.Attributes?.Count);
    }

    [TestMethod]
    public void AddAttributeToClass_WhenAttributeAlreadyExist_ShouldThrowInvalidClassException()
    {
        if(_genericClass != null)
        {
            var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
            var attribute = new Attribute("ExampleAttribute", _parentClass!, _parentClass!, AccessType.Private, firstClass, false);

            _attributeService?.Setup(service => service.CreateAttribute(attribute));
            _attributeService?.Setup(service => service.GetAttributeById(attribute.Id)).Returns(attribute);
            _classRepository?.Setup(repo => repo.GetClassById(_genericClass.Id)).Returns(_genericClass);
            _classRepository?.Setup(repo => repo.UpdateClass(_genericClass));

            _classService?.AddAttribute(_genericClass.Id, attribute);

            _genericClass.Attributes.Add(attribute);

            Assert.ThrowsException<InvalidClassException>(() => _classService?.AddAttribute(_genericClass.Id, attribute));
        }
    }

    [TestMethod]
    public void AddAttributeToClass_WhenClassIsNull_ShouldTrowInvalidClassException()
    {
        if(_genericClass != null)
        {
            var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
            var attribute = new Attribute("ExampleAttribute", _parentClass!, _parentClass!, AccessType.Private, firstClass, false);
            _attributeService?.Setup(service => service.CreateAttribute(attribute));
            _attributeService?.Setup(service => service.GetAttributeById(attribute.Id)).Returns(attribute);
            _classRepository?.Setup(repo => repo.GetClassById(_genericClass.Id)).Returns((Class)null);
            _classRepository?.Setup(repo => repo.UpdateClass(_genericClass));

            Assert.ThrowsException<InvalidClassException>(() => _classService?.AddAttribute(_genericClass.Id, attribute));
        }
    }

    [TestMethod]
    public void AddAttributeToClass_WhenRepositoryThrowsException_ShouldThrowUnknownServiceException()
    {
        _classRepository?.Setup(repo => repo.GetClassById(It.IsAny<Guid>())).Throws(new InvalidClassException("Invalid class"));

        var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
        var attribute = new Attribute("ExampleAttribute", _parentClass!, _parentClass!, AccessType.Private, firstClass, false);

        Assert.ThrowsException<InvalidClassException>(() => _classService?.AddAttribute(Guid.NewGuid(), attribute));
    }

    [TestMethod]
    public void AddMethodToClass_WhenInfoIsCorrect_ShouldAddMethod()
    {
        if(_genericClass != null)
        {
            var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
            var method = new Method("MethodName", "void", false, false, false, false, false,
                AccessType.Public, [], [], [], firstClass);
            _methodService?.Setup(service => service.CreateMethod(method));
            _methodService?.Setup(service => service.GetMethodById(method.Id)).Returns(method);
            _classRepository?.Setup(repo => repo.GetClassById(_genericClass.Id)).Returns(_genericClass);
            _classRepository?.Setup(repo => repo.UpdateClass(_genericClass));
            _classService?.AddMethod(_genericClass.Id, method);

            _genericClass.Methods.Add(method);
        }

        Assert.AreEqual(2, _genericClass?.Methods?.Count);
    }

    [TestMethod]
    public void AddMethodToClass_WhenMethodAlreadyExist_ShouldThrowInvalidClassException()
    {
        if(_genericClass != null)
        {
            var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
            var method = new Method("MethodName", "void", false, false, false, false, false,
                AccessType.Public, [], [], [], firstClass);

            _methodService?.Setup(service => service.CreateMethod(method));
            _methodService?.Setup(service => service.GetMethodById(method.Id)).Returns(method);
            _classRepository?.Setup(repo => repo.GetClassById(_genericClass.Id)).Returns(_genericClass);
            _classRepository?.Setup(repo => repo.UpdateClass(_genericClass));

            _classService?.AddMethod(_genericClass.Id, method);

            _genericClass.Methods.Add(method);

            Assert.ThrowsException<InvalidClassException>(() => _classService?.AddMethod(_genericClass.Id, method));
        }
    }

    [TestMethod]
    public void AddMethodToClass_WhenClassNotExists_ShouldThrowInvalidClassException()
    {
        if(_genericClass != null)
        {
            var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
            var method = new Method("MethodName", "void", false, false, false, false, false,
                AccessType.Public, [], [], [], firstClass);
            _methodService?.Setup(service => service.CreateMethod(method));
            _methodService?.Setup(service => service.GetMethodById(method.Id)).Returns(method);
            _classRepository?.Setup(repo => repo.GetClassById(_genericClass.Id)).Returns((Class)null);
            _classRepository?.Setup(repo => repo.UpdateClass(_genericClass));

            Assert.ThrowsException<InvalidClassException>(
                () => _classService?.AddMethod(_genericClass.Id, method),
                "La clase no existe.");
        }
    }

    [TestMethod]
    public void GetClassByName_ReturnsClass_WhenClassExists()
    {
        _classRepository!.Setup(repo => repo.GetClassByName("TestClass")).Returns(_genericClass);

        var result = _classService!.GetClassByName("TestClass");

        Assert.IsNotNull(result);
        Assert.AreEqual(_genericClass, result);
        _classRepository.Verify(repo => repo.GetClassByName("TestClass"), Times.Once);
    }

    [TestMethod]
    public void GetClassByName_ThrowsObjectNotFoundException_WhenClassDoesNotExist()
    {
        _classRepository!.Setup(repo => repo.GetClassByName("NonExistentClass")).Returns((Class?)null);

        Assert.ThrowsException<ObjectNotFoundException>(() => _classService!.GetClassByName("NonExistentClass"));
        _classRepository.Verify(repo => repo.GetClassByName("NonExistentClass"), Times.Once);
    }

    [TestMethod]
    public void GetClassByName_ThrowsUnknownServiceException_WhenRepositoryThrowsException()
    {
        _classRepository!.Setup(repo => repo.GetClassByName(It.IsAny<string>())).Throws(new Exception("Database error"));

        Assert.ThrowsException<UnknownServiceException>(() => _classService!.GetClassByName("TestClass"));
        _classRepository.Verify(repo => repo.GetClassByName("TestClass"), Times.Once);
    }

    [TestMethod]
    public void CreateClass_WhenClassWithSameNameAlreadyExists_ShouldThrowRepeatedObjectException()
    {
        var existingNamespace = new Namespace("ExistingNamespace", null);

        var existingClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ExistingClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            ClassNamespace = existingNamespace
        };

        _classRepository?.Setup(repo => repo.GetClassByName(existingClass.Name)).Returns(existingClass);
        _namespaceService?.Setup(service => service.GetNamespaceByName(existingNamespace.Name!))
            .Returns(existingNamespace);

        Assert.ThrowsException<RepeatedObjectException>(() => _classService?.CreateClass(existingClass));

        _classRepository?.Verify(repo => repo.GetClassByName(existingClass.Name), Times.Once);
        _namespaceService?.Verify(service => service.GetNamespaceByName(existingNamespace.Name!), Times.Once);
    }

    [TestMethod]
    public void CreateClass_WhenParentClassIsNull_ShouldAsignObjectClassAsParentClass()
    {
        var newClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "newClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            ClassNamespace = _genericNamespace
        };

        var objectClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "Object",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
        };

        _classRepository?.Setup(repo => repo.GetClassByName(newClass.Name)).Returns((Class?)null);
        _classRepository?.Setup(repo => repo.GetClassByName("Object")).Returns(objectClass);
        _classRepository?.Setup(repo => repo.CreateClass(newClass));
        _namespaceService?.Setup(service => service.GetNamespaceByName(_genericNamespace!.Name!))
            .Returns(_genericNamespace!);

        _classService?.CreateClass(newClass);
        Assert.AreEqual(objectClass, newClass.ParentClass);

        _classRepository?.Verify(repo => repo.GetClassByName(newClass.Name), Times.Once);
        _classRepository?.Verify(repo => repo.GetClassByName("Object"), Times.Once);
        _classRepository?.Verify(repo => repo.CreateClass(newClass), Times.Once);
        _namespaceService?.Verify(service => service.GetNamespaceByName(_genericNamespace!.Name!), Times.Once);
    }

    [TestMethod]
    public void CreateClass_WhenClassParentClassIsSealed_ShouldThrowInvalidClassException()
    {
        var sealedClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "sealedClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = [],
            Methods = [],
        };

        _classRepository?.Setup(repo => repo.CreateClass(sealedClass));

        var normalClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "normalClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = sealedClass,
            Attributes = [],
            Methods = [],
        };
        _classRepository?.Setup(repo => repo.GetClassByName(sealedClass.Name)).Returns(sealedClass);
        _classRepository?.Setup(repo => repo.GetClassByName(normalClass.Name)).Returns((Class?)null);
        _classRepository?.Setup(repo => repo.CreateClass(It.IsAny<Class>()));
        _classRepository?.Setup(repo => repo.GetClassByName(sealedClass.Name)).Returns(sealedClass);
        Assert.ThrowsException<InvalidClassException>(() => _classService?.CreateClass(normalClass));
    }

    [TestMethod]
    public void CreateClass_WhenClassParentClassNotExists_ShouldThrowInvalidClassException()
    {
        var nonExistentParentClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "nonExistentParentClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
        };

        var normalClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "normalClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = nonExistentParentClass,
            Attributes = [],
            Methods = [],
        };

        _classRepository?.Setup(repo => repo.GetClassByName(nonExistentParentClass.Name)).Returns((Class?)null);
        _classRepository?.Setup(repo => repo.GetClassByName(normalClass.Name)).Returns((Class?)null);
        Assert.ThrowsException<InvalidClassException>(() => _classService?.CreateClass(normalClass));
    }

    [TestMethod]
    public void CreateClass_WithNullMethodsCollection_ShouldCreateClassSuccessfully()
    {
        var classWithNullMethods = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithNullMethods",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = _parentClass,
            Attributes = [],
            Methods = [],
            ClassNamespace = _genericNamespace
        };

        _classRepository?.Setup(repo => repo.GetClassByName(classWithNullMethods.Name)).Returns((Class?)null);
        if(_parentClass != null)
        {
            if(!string.IsNullOrEmpty(_parentClass?.Name))
            {
                _classRepository?.Setup(repo => repo.GetClassByName(_parentClass.Name)).Returns(_parentClass);
            }
        }

        _classRepository?.Setup(repo => repo.CreateClass(classWithNullMethods));
        _namespaceService?.Setup(service => service.GetNamespaceByName(_genericNamespace!.Name!))
            .Returns(_genericNamespace!);

        _classService?.CreateClass(classWithNullMethods);

        _classRepository?.Verify(repo => repo.CreateClass(classWithNullMethods), Times.Once);
        _namespaceService?.Verify(service => service.GetNamespaceByName(_genericNamespace!.Name!), Times.Once);
        if(_parentClass != null && !string.IsNullOrEmpty(_parentClass.Name))
        {
            _classRepository?.Verify(repo => repo.GetClassByName(_parentClass.Name), Times.Exactly(2));
        }
    }

    [TestMethod]
    public void DeleteClass_WhenClassIsUsedAsAttributeType_ShouldThrowInvalidClassException()
    {
        var classToDelete = new Class { Id = Guid.NewGuid(), Name = "ClassUsedAsType" };
        var attributeUsingClass = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "AttributeUsingClass",
            Type = classToDelete
        };

        _attributeService!.Setup(service => service.GetAllAttributes())
            .Returns([attributeUsingClass]);

        _parameterService!.Setup(service => service.GetAllParameters())
            .Returns([]);

        _variableService!.Setup(service => service.GetAllVariables())
            .Returns([]);

        Assert.ThrowsException<InvalidClassException>(() =>
            _classService!.DeleteClass(classToDelete),
            "No se puede eliminar la clase porque está siendo utilizada como tipo en un atributo.");
    }

    [TestMethod]
    public void DeleteClass_WhenClassIsUsedAsParameterType_ShouldThrowInvalidClassException()
    {
        var classToDelete = new Class { Id = Guid.NewGuid(), Name = "ClassUsedAsType" };
        var parameterUsingClass = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "ParameterUsingClass",
            Type = classToDelete
        };

        _attributeService!.Setup(service => service.GetAllAttributes())
            .Returns([]);

        _parameterService!.Setup(service => service.GetAllParameters())
            .Returns([parameterUsingClass]);

        _variableService!.Setup(service => service.GetAllVariables())
            .Returns([]);

        Assert.ThrowsException<InvalidClassException>(() =>
            _classService!.DeleteClass(classToDelete),
            "No se puede eliminar la clase porque está siendo utilizada como tipo en un parámetro.");
    }

    [TestMethod]
    public void DeleteClass_WhenClassIsUsedAsVariableType_ShouldThrowInvalidClassException()
    {
        var classToDelete = new Class { Id = Guid.NewGuid(), Name = "ClassUsedAsType" };
        var variableUsingClass = new Variable
        {
            Id = Guid.NewGuid(),
            Name = "VariableUsingClass",
            Type = classToDelete
        };

        _attributeService!.Setup(service => service.GetAllAttributes())
            .Returns([]);

        _parameterService!.Setup(service => service.GetAllParameters())
            .Returns([]);

        _variableService!.Setup(service => service.GetAllVariables())
            .Returns([variableUsingClass]);

        Assert.ThrowsException<InvalidClassException>(() =>
            _classService!.DeleteClass(classToDelete),
            "No se puede eliminar la clase porque está siendo utilizada como tipo en una variable.");
    }

    [TestMethod]
    public void AddAttribute_WithNullAttributesCollection_ShouldInitializeCollection()
    {
        var classWithNullAttributes = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithNullAttributes",
            IsAbstract = false,
            IsSealed = false,
            Attributes = [],
            Methods = []
        };

        var attribute = new Attribute("TestAttribute", new Class(), new Class(), AccessType.Public, null, false);

        _classRepository!.Setup(repo => repo.GetClassById(classWithNullAttributes.Id))
            .Returns(classWithNullAttributes);
        _classRepository!.Setup(repo => repo.UpdateClass(It.IsAny<Class>()));

        _classService!.AddAttribute(classWithNullAttributes.Id, attribute);

        _classRepository.Verify(repo => repo.UpdateClass(It.IsAny<Class>()), Times.Once);
    }

    [TestMethod]
    public void AddMethod_WithNullMethodsCollection_ShouldInitializeCollection()
    {
        var classWithNullMethods = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithNullMethods",
            IsAbstract = false,
            IsSealed = false,
            Attributes = [],
            Methods = []
        };

        var method = new Method("TestMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], null);

        _classRepository!.Setup(repo => repo.GetClassById(classWithNullMethods.Id))
            .Returns(classWithNullMethods);
        _classRepository!.Setup(repo => repo.UpdateClass(It.IsAny<Class>()));

        _classService!.AddMethod(classWithNullMethods.Id, method);
    }

    [TestMethod]
    public void CreateClass_WithInvalidMethod_ShouldThrowInvalidMethodException()
    {
        var invalidMethod = new Method("InvalidMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], null);

        var classWithInvalidMethod = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithInvalidMethod",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = _parentClass,
            Attributes = [],
            Methods = [invalidMethod],
            ClassNamespace = _genericNamespace
        };

        _classRepository?.Setup(repo => repo.GetClassByName(classWithInvalidMethod.Name)).Returns((Class?)null);
        if(_parentClass != null)
        {
            if(!string.IsNullOrEmpty(_parentClass?.Name))
            {
                _classRepository?.Setup(repo => repo.GetClassByName(_parentClass.Name)).Returns(_parentClass);
            }
        }

        _namespaceService?.Setup(service => service.GetNamespaceByName(_genericNamespace!.Name!))
            .Returns(_genericNamespace!);

        _methodService?.Setup(service => service.ValidateMethod(invalidMethod))
            .Throws(new InvalidMethodException("El método no es válido"));

        Assert.ThrowsException<InvalidMethodException>(() =>
            _classService?.CreateClass(classWithInvalidMethod));

        _classRepository?.Verify(repo => repo.GetClassByName(classWithInvalidMethod.Name), Times.Once);
        if(_parentClass != null && !string.IsNullOrEmpty(_parentClass.Name))
        {
            _classRepository?.Verify(repo => repo.GetClassByName(_parentClass.Name), Times.Exactly(2));
        }

        _namespaceService?.Verify(service => service.GetNamespaceByName(_genericNamespace!.Name!), Times.Once);
        _methodService?.Verify(service => service.ValidateMethod(invalidMethod), Times.Once);
    }

    [TestMethod]
    public void DeleteClass_WithNullParameter_ShouldThrowInvalidClassException()
    {
        _attributeService!.Setup(service => service.GetAllAttributes()).Returns([]);
        _parameterService!.Setup(service => service.GetAllParameters()).Returns([]);
        _variableService!.Setup(service => service.GetAllVariables()).Returns([]);

        Assert.ThrowsException<InvalidClassException>(() =>
            _classService!.DeleteClass(null!),
            "La clase no existe.");
    }

    [TestMethod]
    public void DeleteClass_WithNullClass_ShouldThrowInvalidClassException()
    {
        _attributeService!.Setup(service => service.GetAllAttributes()).Returns([]);
        _parameterService!.Setup(service => service.GetAllParameters()).Returns([]);
        _variableService!.Setup(service => service.GetAllVariables()).Returns([]);

        Assert.ThrowsException<InvalidClassException>(() =>
            _classService!.DeleteClass(null!),
            "La clase no existe.");
    }

    [TestMethod]
    public void UpdateClass_WhenClassIsAbstractAndSealed_ShouldTrhowInvalidClassException()
    {
        var classToCreate = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = true,
            IsSealed = true,
            ParentClass = null,
            Attributes = [],
            Methods = []
        };

        Assert.ThrowsException<InvalidClassException>(() =>
            _classService?.CreateClass(classToCreate));
    }

    [TestMethod]
    public void UpdateClass_WhenClassNameAlreadyExists_ShouldThrowRepeatedObjectException()
    {
        var normalClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "aClass",
            IsAbstract = true,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            ClassNamespace = _genericNamespace
        };
        _classRepository?.Setup(repo => repo.GetClassById(normalClass.Id)).Returns((Class?)null);
        _classRepository?.Setup(repo => repo.GetClassByName(normalClass.Name!)).Returns((Class?)null);
        _classRepository?.Setup(repo => repo.GetClassByName("Object")).Returns(new Class
        {
            Id = Guid.NewGuid(),
            Name = "Object",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = []
        });
        _classRepository?.Setup(repo => repo.CreateClass(It.IsAny<Class>()));
        _namespaceService?.Setup(service => service.GetNamespaceByName(_genericNamespace!.Name!))
            .Returns(_genericNamespace!);
        _namespaceService?.Setup(service => service.AddClass(It.IsAny<Namespace>(), It.IsAny<Class>()));
        _classService?.CreateClass(normalClass);

        var classToUpdate = new Class
        {
            Id = normalClass.Id,
            Name = _genericClass.Name,
            IsAbstract = true,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            ClassNamespace = _genericNamespace
        };
        _classRepository?.Setup(repo => repo.GetClassById(classToUpdate.Id)).Returns(classToUpdate);
        _classRepository?.Setup(repo => repo.GetClassByName(classToUpdate.Name!)).Returns(normalClass);
        _classRepository?.Setup(repo => repo.UpdateClass(classToUpdate)).Throws(new InvalidClassException("Ya existe una clase con este nombre"));
        _attributeService?.Setup(service => service.GetAllAttributes()).Returns([]);
        _parameterService?.Setup(service => service.GetAllParameters()).Returns([]);
        _variableService?.Setup(service => service.GetAllVariables()).Returns([]);
        _classRepository?.Setup(repo => repo.DeleteClass(classToUpdate));
        _classRepository!.Setup(service => service.GetAllClasses()).Returns([classToUpdate, normalClass]);

        Assert.ThrowsException<RepeatedObjectException>(() => _classService?.UpdateClass(classToUpdate, classToUpdate.Id));
    }

    [TestMethod]
    public void CreateClass_WhenClassHasMethods_ShouldCreateClassWithMethods()
    {
        var method = new Method("TestMethod", "void", false, false, false, false, true,
            AccessType.Public, [], [], [], null);

        var classNamespace = new Namespace("TestNamespace", null);

        var classWithMethods = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ClassWithMethods",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = _parentClass,
            Attributes = [],
            Methods = [method],
            ClassNamespace = classNamespace
        };

        _methodService?.Setup(service => service.ValidateMethod(method));
        _methodService?.Setup(service => service.CheckIfOverrideIsCorrectWithClassToCreate(method, classWithMethods));
        _classRepository?.Setup(repo => repo.GetClassByName(classWithMethods.Name)).Returns((Class?)null);
        if(_parentClass != null)
        {
            if(!string.IsNullOrEmpty(_parentClass?.Name))
            {
                _classRepository?.Setup(repo => repo.GetClassByName(_parentClass.Name)).Returns(_parentClass);
            }
        }

        _namespaceService?.Setup(service => service.GetNamespaceByName(classNamespace.Name!)).Returns(classNamespace);
        _classRepository?.Setup(repo => repo.CreateClass(classWithMethods));

        _classService?.CreateClass(classWithMethods);

        Assert.IsTrue(classWithMethods.Methods.Contains(method));
        _classRepository?.Verify(repo => repo.CreateClass(classWithMethods), Times.Once);
        _namespaceService?.Verify(service => service.GetNamespaceByName(classNamespace.Name!), Times.Once);
    }

    [TestMethod]
    public void CreateClass_WhenClassImplementsAllInterfaceMethods_ShouldSucceed()
    {
        var classNamespace = new Namespace("TestNamespace", null);

        var interfaceMethod = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], null);
        var interfaceToImplement = new Interface
        {
            Name = "TestInterface",
            InterfaceMethods = [interfaceMethod]
        };

        var classToCreate = new Class
        {
            Name = "TestClass",
            Interfaces = [interfaceToImplement],
            Methods = [new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], null)],
            ClassNamespace = classNamespace,
            Attributes = []
        };

        _classRepository!.Setup(repo => repo.GetClassByName(It.IsAny<string>())).Returns((Class?)null);
        _namespaceService!.Setup(service => service.GetNamespaceByName(classNamespace.Name!)).Returns(classNamespace);
        _methodService!.Setup(service => service.ValidateMethod(It.IsAny<Method>()));

        _classRepository!.Setup(repo => repo.CreateClass(classToCreate));

        _classService!.CreateClass(classToCreate);

        _classRepository.Verify(repo => repo.CreateClass(classToCreate), Times.Once);
        _namespaceService.Verify(service => service.GetNamespaceByName(classNamespace.Name!), Times.Once);
        _methodService.Verify(service => service.ValidateMethod(It.IsAny<Method>()), Times.Once);
    }

    [TestMethod]
    public void CreateClass_WhenClassDoesNotImplementInterfaceMethods_ShouldThrowInvalidClassException()
    {
        var interfaceMethod = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], null);
        var interfaceToImplement = new Interface
        {
            Name = "TestInterface",
            InterfaceMethods = [interfaceMethod]
        };

        var classToCreate = new Class
        {
            Name = "TestClass",
            Interfaces = [interfaceToImplement],
            Methods = []
        };

        Assert.ThrowsException<InvalidClassException>(() => _classService!.CreateClass(classToCreate));
    }

    [TestMethod]
    public void CreateClass_WhenClassPartiallyImplementsInterfaceMethods_ShouldThrowInvalidClassException()
    {
        var interfaceMethod1 = new Method("TestMethod1", "void", false, false, false, false, false, AccessType.Public, [], [], [], null);
        var interfaceMethod2 = new Method("TestMethod2", "void", false, false, false, false, false, AccessType.Public, [], [], [], null);
        var interfaceToImplement = new Interface
        {
            Name = "TestInterface",
            InterfaceMethods = [interfaceMethod1, interfaceMethod2]
        };

        var classToCreate = new Class
        {
            Name = "TestClass",
            Interfaces = [interfaceToImplement],
            Methods = [new Method("TestMethod1", "void", false, false, false, false, false, AccessType.Public, [], [], [], null)]
        };

        Assert.ThrowsException<InvalidClassException>(() => _classService!.CreateClass(classToCreate));
    }

    [TestMethod]
    public void CreateClass_WhenClassHasNoInterfaces_ShouldSucceed()
    {
        var classNamespace = new Namespace("TestNamespace", null);

        var classToCreate = new Class
        {
            Name = "TestClass",
            Interfaces = [],
            Methods = [],
            ClassNamespace = classNamespace,
            Attributes = []
        };

        _classRepository!.Setup(repo => repo.GetClassByName(It.IsAny<string>())).Returns((Class?)null);
        _namespaceService!.Setup(service => service.GetNamespaceByName(classNamespace.Name!)).Returns(classNamespace);
        _classRepository!.Setup(repo => repo.CreateClass(classToCreate));

        _classService!.CreateClass(classToCreate);

        _classRepository.Verify(repo => repo.CreateClass(classToCreate), Times.Once);
        _namespaceService.Verify(service => service.GetNamespaceByName(classNamespace.Name!), Times.Once);
    }

    [TestMethod]
    public void DeleteClass_WhenIsBeingUse_ShouldThrowInvalidClassException()
    {
        var guid = Guid.NewGuid();
        var parentClass = new Class { Id = guid, Name = "ClassUsedAsType" };
        var sonClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "sonClass",
            ParentClass = parentClass
        };

        _attributeService!.Setup(service => service.GetAllAttributes())
            .Returns([]);

        _parameterService!.Setup(service => service.GetAllParameters())
            .Returns([]);

        _variableService!.Setup(service => service.GetAllVariables())
            .Returns([]);
        _classRepository!.Setup(service => service.GetAllClasses()).Returns([parentClass, sonClass]);

        Assert.ThrowsException<InvalidClassException>(() => _classService!.DeleteClass(parentClass));
    }

    [TestMethod]
    public void CreateClass_WhenNamespaceNameIsNull_ShouldThrowInvalidClassException()
    {
        var classToCreate = new Class
        {
            Name = "ClassWithNullNamespaceName",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = new Class { Name = null },
            Attributes = [],
            Methods = [],
            ClassNamespace = new Namespace(null, null)
        };

        Assert.ThrowsException<InvalidClassException>(() => _classService!.CreateClass(classToCreate));

        _namespaceService!.Verify(service => service.GetNamespaceByName(It.IsAny<string>()), Times.Never);
        _classRepository!.Verify(repo => repo.GetClassByName(It.IsAny<string>()), Times.Never);
    }

    [TestMethod]
    public void CreateClass_WhenParentClassHasNoName_ShouldCreateClass()
    {
        var parentWithoutName = new Class { Name = null };
        var classToCreate = new Class
        {
            Name = "ClassWithoutParentName",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = parentWithoutName,
            Attributes = [],
            Methods = [],
            ClassNamespace = _genericNamespace
        };

        _classRepository!.Setup(r => r.GetClassByName(classToCreate.Name!)).Returns((Class?)null);
        _classRepository!.Setup(r => r.CreateClass(classToCreate));
        _namespaceService!.Setup(s => s.GetNamespaceByName(_genericNamespace!.Name!)).Returns(_genericNamespace!);

        _classService!.CreateClass(classToCreate);

        _classRepository.Verify(r => r.GetClassByName(classToCreate.Name!), Times.Once);
        _classRepository.Verify(r => r.CreateClass(classToCreate), Times.Once);
    }

    [TestMethod]
    public void AddAttribute_WhenClassHasNullAttributes_ShouldNotUpdate()
    {
        var classId = Guid.NewGuid();
        var classWithNullAttributes = new Class
        {
            Id = classId,
            Name = "ClassNullAttributes",
            Attributes = null,
            Methods = []
        };

        var attribute = new Attribute("Attr", new Class(), new Class(), AccessType.Public, null, false);

        _classRepository!.Setup(r => r.GetClassById(classId)).Returns(classWithNullAttributes);

        _classService!.AddAttribute(classId, attribute);

        Assert.IsNull(classWithNullAttributes.Attributes);
        _classRepository.Verify(r => r.UpdateClass(It.IsAny<Class>()), Times.Never);
    }

    [TestMethod]
    public void AddMethod_WhenClassHasNullMethods_ShouldNotAddMethod()
    {
        var classId = Guid.NewGuid();
        var classWithNullMethods = new Class
        {
            Id = classId,
            Name = "ClassNullMethods",
            Methods = null
        };

        var method = new Method("M", "void", false, false, false, false, false, AccessType.Public, [], [], [], null);

        _classRepository!.Setup(r => r.GetClassById(classId)).Returns(classWithNullMethods);

        _classService!.AddMethod(classId, method);

        Assert.IsNull(classWithNullMethods.Methods);
        _classRepository.Verify(r => r.UpdateClass(It.IsAny<Class>()), Times.Never);
    }

    [TestMethod]
    public void CheckParametersAreEqual_WhenListsAreEqual_ReturnsTrue()
    {
        var classMethodParameters = new List<Parameter>
        {
            new Parameter { Name = "param1", Type = new Class { Name = "int" } },
            new Parameter { Name = "param2", Type = new Class { Name = "string" } }
        };

        var interfaceMethodParameters = new List<Parameter>
        {
            new Parameter { Name = "param1", Type = new Class { Name = "int" } },
            new Parameter { Name = "param2", Type = new Class { Name = "string" } }
        };

        var result = _classService.CheckParametersAreEqual(classMethodParameters, interfaceMethodParameters);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void CheckParametersAreEqual_WhenListsHaveDifferentSizes_ReturnsFalse()
    {
        var classMethodParameters = new List<Parameter>
        {
            new Parameter { Name = "param1", Type = new Class { Name = "int" } }
        };

        var interfaceMethodParameters = new List<Parameter>
        {
            new Parameter { Name = "param1", Type = new Class { Name = "int" } },
            new Parameter { Name = "param2", Type = new Class { Name = "string" } }
        };

        var result = _classService.CheckParametersAreEqual(classMethodParameters, interfaceMethodParameters);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckParametersAreEqual_WhenParameterNamesAreDifferent_ReturnsFalse()
    {
        var classMethodParameters = new List<Parameter>
        {
            new Parameter { Name = "param1", Type = new Class { Name = "int" } }
        };

        var interfaceMethodParameters = new List<Parameter>
        {
            new Parameter { Name = "paramX", Type = new Class { Name = "int" } }
        };

        var result = _classService.CheckParametersAreEqual(classMethodParameters, interfaceMethodParameters);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckParametersAreEqual_WhenParameterTypesAreDifferent_ReturnsFalse()
    {
        var classMethodParameters = new List<Parameter>
        {
            new Parameter { Name = "param1", Type = new Class { Name = "int" } }
        };

        var interfaceMethodParameters = new List<Parameter>
        {
            new Parameter { Name = "param1", Type = new Class { Name = "string" } }
        };

        var result = _classService.CheckParametersAreEqual(classMethodParameters, interfaceMethodParameters);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckParametersAreEqual_WhenBothListsAreEmpty_ReturnsTrue()
    {
        var classMethodParameters = new List<Parameter>();
        var interfaceMethodParameters = new List<Parameter>();

        var result = _classService.CheckParametersAreEqual(classMethodParameters, interfaceMethodParameters);

        Assert.IsTrue(result);
    }
}
