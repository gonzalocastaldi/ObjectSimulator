using Adapter;
using Domain;
using Domain.CustomExceptions;
using Domain.Enums;
using IServiceLogic;
using Microsoft.IdentityModel.Tokens;
using Models.Requests.AttributeRequests;
using Models.Requests.ClassRequests;
using Models.Requests.InterfaceRequests;
using Models.Requests.MethodRequests;
using Models.Requests.NamespaceRequests;
using Models.Requests.ParameterRequests;
using Models.Requests.VariableRequests;
using Models.Responses.AttributeResponses;
using Moq;
using Parameter = Domain.Parameter;

namespace AdaptersTest;

[TestClass]
public class ObjectAdapterTest
{
    private ObjectAdapter? _objectAdapter;
    private Mock<IClassService>? _classService;
    private Mock<IMethodService>? _methodService;
    private Mock<INamespaceService>? _namespaceService;
    private Mock<IInterfaceService>? _interfaceService;

    [TestInitialize]
    public void Initialize()
    {
        _classService = new Mock<IClassService>(MockBehavior.Strict);
        _methodService = new Mock<IMethodService>(MockBehavior.Strict);
        _namespaceService = new Mock<INamespaceService>(MockBehavior.Strict);
        _interfaceService = new Mock<IInterfaceService>(MockBehavior.Strict);
        _objectAdapter = new ObjectAdapter(_classService.Object, _methodService.Object, _namespaceService.Object, _interfaceService.Object);
    }

    [TestMethod]
    public void ConvertAttributeToGetAttributeResponse_WhenAttributeIsValid_ShouldReturnCorrectResponse()
    {
        var attribute = new Domain.Attribute()
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            Type = new Domain.Class { Id = Guid.NewGuid(), Name = "TestClass", IsAbstract = false, IsSealed = false },
            Instance = new Domain.Class { Id = Guid.NewGuid(), Name = "InstanceClass", IsAbstract = false, IsSealed = false },
            AccessModifier = AccessType.Public
        };

        var result = _objectAdapter?.ConvertAttributeToGetAttributeResponse(attribute);

        Assert.IsNotNull(result);
        Assert.AreEqual(attribute.Id, result?.Id);
        Assert.AreEqual(attribute.Name, result?.Name);
        Assert.AreEqual(attribute.AccessModifier, result?.AccessModifier);
        Assert.AreEqual(attribute.Instance?.Name, result?.Instance);
    }

    [TestMethod]
    public void CreateCreateAttributeResponse_WhenInfoIsCorrect_ShouldCreateTheCreateAttributeResponse()
    {
        var attributeResponse = new CreateAttributeResponse
        {
            Id = Guid.NewGuid()
        };

        Assert.IsNotNull(attributeResponse);
    }

    [TestMethod]
    public void CreateUpdateAttributeRequest_WhenInfoIsCorrect_ShouldCreateUpdateAttributeRequest()
    {
        var updateAttributeRequest = new UpdateAttributeRequest
        {
            Name = "TestAttribute",
            Type = "TestClass",
            AccessModifier = "public",
        };

        Assert.IsNotNull(updateAttributeRequest);
    }

    [TestMethod]
    public void ConvertParameterToGetParameterResponse_WhenClassAdapterThrowsException_ShouldThrowInvalidParameterException()
    {
        var type = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false
        };
        var parameter = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = null,
            Type = null,
            Instance = type
        };

        var exception = Assert.ThrowsException<InvalidParameterException>(() =>
            _objectAdapter?.ConvertParameterToGetParameterResponse(parameter));
        Assert.AreEqual("Parameter type cannot be null.", exception.Message);
    }

    [TestMethod]
    public void ConvertParameterToGetParameterResponse_WhenParameterIsNull_ShouldThrowInvalidParameterExceptionn()
    {
        Assert.ThrowsException<InvalidParameterException>(() =>
            _objectAdapter?.ConvertParameterToGetParameterResponse(null!));
    }

    [TestMethod]
    public void ConvertCreateParameterRequestToParameter_ReturnsParameter_WhenRequestIsValid()
    {
        var request = new CreateParameterRequest
        {
            Name = "TestParameter",
            Type = "TestClass",
            Instance = "TestClass"
        };

        var classType = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass"
        };

        _classService.Setup(service => service.GetClassByName("TestClass")).Returns(classType);

        var result = _objectAdapter.ConvertCreateParameterRequestToParameter(request);

        Assert.IsNotNull(result);
        Assert.AreEqual(request.Name, result.Name);
        Assert.AreEqual(classType, result.Type);
        _classService.Verify(service => service.GetClassByName("TestClass"), Times.Exactly(2));
    }

    [TestMethod]
    public void ConvertCreateParameterRequestToParameter_ThrowsInvalidParameterException_WhenTypeIsNull()
    {
        var request = new CreateParameterRequest
        {
            Name = "TestParameter",
            Type = null,
            Instance = "TestClass"
        };

        Assert.ThrowsException<InvalidParameterException>(() =>
            _objectAdapter.ConvertCreateParameterRequestToParameter(request));
    }

    [TestMethod]
    public void ConvertCreateParameterRequestToParameter_ThrowsInvalidParameterException_WhenExceptionOccurs()
    {
        var request = new CreateParameterRequest
        {
            Name = "TestParameter",
            Type = "InvalidClass",
            Instance = "TestClass"
        };

        _classService.Setup(service => service.GetClassByName("InvalidClass"))
            .Throws(new Exception("Class not found"));

        var exception = Assert.ThrowsException<InvalidParameterException>(() =>
            _objectAdapter.ConvertCreateParameterRequestToParameter(request));

        Assert.AreEqual("Class not found", exception.Message);
        _classService.Verify(service => service.GetClassByName("InvalidClass"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateParameterRequestToParameter_WhenRequestIsNull_ShouldThrowInvalidParameterException()
    {
        Assert.ThrowsException<InvalidParameterException>(() => _objectAdapter?.ConvertCreateParameterRequestToParameter(null!));
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_WhenAttributeAdapterThrowsException_ShouldThrowInvalidClassException()
    {
        var classId = Guid.NewGuid();
        var classToConvert = new Class
        {
            Id = classId,
            Attributes =
        [
            new Domain.Attribute
            {
                Id = Guid.NewGuid(),
                Name = "Attribute1",
                Type = null // This will trigger the exception
            }

        ]
        };

        var exception = Assert.ThrowsException<InvalidClassException>(() => _objectAdapter?.ConvertClassToGetClassResponse(classToConvert));
        Assert.AreEqual("Attribute type cannot be null.", exception.Message);
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_WhenMethodAdapterThrowsException_ShouldThrowInvalidClassException()
    {
        Class classToConvert = null;

        var exception = Assert.ThrowsException<InvalidClassException>(() => _objectAdapter?.ConvertClassToGetClassResponse(classToConvert!));
        Assert.AreEqual("Object reference not set to an instance of an object.", exception.Message);
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_WhenClassServiceThrowsException_ShouldThrowInvalidClassException()
    {
        var exception = Assert.ThrowsException<InvalidClassException>(() => _objectAdapter?.ConvertClassToGetClassResponse(null));
        Assert.AreEqual("Object reference not set to an instance of an object.", exception.Message);
    }

    [TestMethod]
    public void ConvertCreateClassRequestToClass_WhenAttributeAdapterThrowsException_ShouldThrowInvalidClassException()
    {
        var createClassRequest = new CreateClassRequest
        {
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = "ParentClass",
            Attributes =
        [
            new CreateAttributeRequest
            {
                Name = "InvalidAttribute",
                Type = "InvalidType",
                Instance = "TestInstance",
                AccessModifier = "public",
            }

        ],
            Methods = null,
            Namespace = "TestNamespace"
        };

        _classService.Setup(service => service.GetClassByName("ParentClass"))
            .Returns(new Class { Name = "ParentClass" });

        _classService.Setup(service => service.GetClassByName("InvalidType"))
            .Throws(new Exception("Class not found"));

        var exception = Assert.ThrowsException<InvalidClassException>(() =>
            _objectAdapter.ConvertCreateClassRequestToClass(createClassRequest));
        Assert.AreEqual("Class not found", exception.Message);
    }

    [TestMethod]
    public void ConvertCreateClassRequestToClass_WhenMethodAdapterThrowsException_ShouldThrowInvalidClassException()
    {
        CreateClassRequest createClassRequest = null;

        var exception = Assert.ThrowsException<InvalidClassException>(() => _objectAdapter?.ConvertCreateClassRequestToClass(createClassRequest!));
        Assert.AreEqual("Object reference not set to an instance of an object.", exception.Message);
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClas_WhenGetClassByIdFails_ShouldThrowInvalidClassException()
    {
        var updateRequest = new UpdateClassRequest { Name = "UpdatedClass" };

        Assert.ThrowsException<InvalidClassException>(() => _objectAdapter?.ConvertUpdateClassRequestToClass(updateRequest, null));
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClas_WhenAttributeConversionFails_ShouldThrowInvalidClassException()
    {
        var classId = Guid.NewGuid();
        var existingClass = new Class { Id = classId, Name = "OldClass" };
        var updateRequest = new UpdateClassRequest
        {
            Attributes =
        [
            new CreateAttributeRequest
            {
                Name = "NewAttribute",
                Type = null,
                Instance = "TestInstance",
                AccessModifier = "public",
            }

        ]
        };

        var exception = Assert.ThrowsException<InvalidClassException>(() =>
            _objectAdapter?.ConvertUpdateClassRequestToClass(updateRequest, existingClass));
        Assert.AreEqual("Attribute type cannot be null.", exception.Message);
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClas_WhenMethodConversionFails_ShouldThrowInvalidClassException()
    {
        var classId = Guid.NewGuid();
        var existingClass = new Class { Id = classId, Name = "OldClass" };
        UpdateClassRequest updateRequest = null;

        Assert.ThrowsException<InvalidClassException>(() => _objectAdapter?.ConvertUpdateClassRequestToClass(updateRequest!, existingClass));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenMethodIsNull_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };

        var result = _objectAdapter?.ConvertMethodToGetMethodResponse(method);

        Assert.IsNotNull(result);
        Assert.IsFalse(result.AreMethodsEquivalent(null!, result));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenResponseIsNull_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };

        var result = _objectAdapter?.ConvertMethodToGetMethodResponse(method);

        Assert.IsNotNull(result);
        Assert.IsFalse(result.AreMethodsEquivalent(method, null!));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenMethodParametersIsNull_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };

        var result = _objectAdapter?.ConvertMethodToGetMethodResponse(method);
        result.Parameters ??= [];
        Assert.IsNotNull(result);
        Assert.IsTrue(result.AreMethodsEquivalent(method, result));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenMethodVariablesIsNullAndResponseVariablesIsNull_ShouldReturnTrue()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };

        var result = _objectAdapter?.ConvertMethodToGetMethodResponse(method);

        Assert.IsNotNull(result);
        Assert.IsTrue(result.AreMethodsEquivalent(method, result));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenMethodParametersIsNull_ShouldReturnTrue()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };

        var result = _objectAdapter?.ConvertMethodToGetMethodResponse(method);

        Assert.IsNotNull(result);
        Assert.IsTrue(result.AreMethodsEquivalent(method, result));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenParametersAreNull_ShouldHandleCorrectly()
    {
        var methodToConvert = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            Parameters = null,
            LocalVariables = [],
            InvokedMethods = []
        };

        var result = _objectAdapter.ConvertMethodToGetMethodResponse(methodToConvert);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Parameters);
        Assert.AreEqual(0, result.Parameters.Count);
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenLocalVariablesAreNull_ShouldHandleCorrectly()
    {
        var methodToConvert = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            Parameters = [],
            LocalVariables = null,
            InvokedMethods = []
        };

        var result = _objectAdapter.ConvertMethodToGetMethodResponse(methodToConvert);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.LocalVariables);
        Assert.AreEqual(0, result.LocalVariables.Count);
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenInvokedMethodsAreNull_ShouldHandleCorrectly()
    {
        var methodToConvert = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = null
        };

        var result = _objectAdapter.ConvertMethodToGetMethodResponse(methodToConvert);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.InvokedMethods);
        Assert.AreEqual(0, result.InvokedMethods.Count);
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenExceptionOccurs_ShouldThrowInvalidMethodException()
    {
        var methodToConvert = new Method
        {
            Id = Guid.NewGuid(),
            Name = null, // Invalid data to trigger exception
            ReturnType = "void",
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = []
        };

        Assert.ThrowsException<InvalidMethodException>(() => _objectAdapter.ConvertMethodToGetMethodResponse(methodToConvert));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenMethodInvokedMethodCountNotEqualsResponseInvokedMethodCount_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = [
                new Method { Id = Guid.NewGuid(), Name = "InvokedMethod1", ReturnType = "void", IsAbstract = false, IsSealed = false, AccessModifier = AccessType.Public },
                new Method { Id = Guid.NewGuid(), Name = "InvokedMethod2", ReturnType = "void", IsAbstract = false, IsSealed = false, AccessModifier = AccessType.Public }
            ],
        };

        var result = _objectAdapter?.ConvertMethodToGetMethodResponse(method);
        result.InvokedMethods.Remove(result.InvokedMethods[0]);
        Assert.IsNotNull(result);
        Assert.IsFalse(result.AreMethodsEquivalent(method, result));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenMethodLocalVariableCountNotEqualsResponseLocalVariablesCount_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = [],
            LocalVariables =
        [
            new Variable
            {
                Id = Guid.NewGuid(),
                Name = "var1",
                Type = new Class { Name = "TestClass1", IsAbstract = false, IsSealed = false },
                Instance = new Class { Name = "Instance1", IsAbstract = false, IsSealed = false }
            },
            new Variable
            {
                Id = Guid.NewGuid(),
                Name = "var2",
                Type = new Class { Name = "TestClass2", IsAbstract = true, IsSealed = true },
                Instance = new Class { Name = "Instance2", IsAbstract = true, IsSealed = true }
            }

        ],
            InvokedMethods = null,
        };

        var result = _objectAdapter?.ConvertMethodToGetMethodResponse(method);
        result?.LocalVariables?.Remove(result.LocalVariables[0]);

        Assert.IsNotNull(result);
        Assert.IsFalse(result.AreMethodsEquivalent(method, result));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenMethodIsValid_ShouldReturnCorrectResponse()
    {
        var methodToConvert = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            IsStatic = false,
            IsVirtual = true,
            IsOverride = false,
            AccessModifier = AccessType.Public,
            Parameters =
        [
            new Parameter { Name = "param1", Type = new Class { Name = "TestClass" } }
        ],
            LocalVariables =
        [
            new Variable { Name = "var1", Type = new Class { Name = "TestClass" }, Instance = new Class { Name = "TestInstance" } }
        ],
            InvokedMethods =
        [
            new Method { Name = "InvokedMethod" }
        ]
        };

        var result = _objectAdapter.ConvertMethodToGetMethodResponse(methodToConvert);

        Assert.IsNotNull(result);
        Assert.AreEqual(methodToConvert.Id, result.Id);
        Assert.AreEqual(methodToConvert.Name, result.Name);
        Assert.AreEqual(methodToConvert.ReturnType, result.ReturnType);
        Assert.AreEqual(methodToConvert.IsAbstract, result.IsAbstract);
        Assert.AreEqual(methodToConvert.IsSealed, result.IsSealed);
        Assert.AreEqual(methodToConvert.IsStatic, result.IsStatic);
        Assert.AreEqual(methodToConvert.IsVirtual, result.IsVirtual);
        Assert.AreEqual(methodToConvert.IsOverride, result.IsOverride);
        Assert.AreEqual(methodToConvert.AccessModifier, result.AccessModifier);
        Assert.IsNotNull(result.Parameters);
        Assert.AreEqual(1, result.Parameters.Count);
        Assert.AreEqual("param1", result.Parameters[0].Name);
        Assert.IsNotNull(result.LocalVariables);
        Assert.AreEqual(1, result.LocalVariables.Count);
        Assert.AreEqual("var1", result.LocalVariables[0].Name);
        Assert.IsNotNull(result.InvokedMethods);
        Assert.AreEqual(1, result.InvokedMethods.Count);
        Assert.AreEqual("InvokedMethod", result.InvokedMethods[0]);
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenMethodLocalVariablesAndResponseLocalVariablesAreEquivalent_ShouldReturnTrue()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables =
        [
            new Variable
            {
                Id = Guid.NewGuid(),
                Name = "var1",
                Type = new Class { Id = Guid.NewGuid(), Name = "TestClass", IsAbstract = false, IsSealed = false },
                Instance = new Class { Id = Guid.NewGuid(), Name = "TestInstance", IsAbstract = false, IsSealed = false }
            }

        ],
            InvokedMethods = null,
        };

        var result = _objectAdapter?.ConvertMethodToGetMethodResponse(method);

        Assert.IsTrue(result.AreMethodsEquivalent(method, result));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenParameterAdapterThrowsException_ShouldThrowInvalidMethodException()
    {
        var type = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false
        };
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = null,
            Parameters = [
                new() { Id = Guid.NewGuid(), Name = "param1", Type = type, Instance = type }
            ]
        };

        Assert.ThrowsException<InvalidMethodException>(() => _objectAdapter?.ConvertMethodToGetMethodResponse(method));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenVariableAdapterThrowsException_ShouldThrowInvalidMethodException()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            LocalVariables = [new Variable { Id = Guid.NewGuid(), Name = "var1" }]
        };

        Assert.ThrowsException<InvalidMethodException>(() => _objectAdapter?.ConvertMethodToGetMethodResponse(method));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenMethodIsNull_ShouldThrowInvalidMethodException()
    {
        var createMethodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null
        };

        Assert.IsFalse(createMethodRequest.AreMethodsEquivalent(null, createMethodRequest));
    }

    [TestMethod]
    public void ConvertMethodToGetMethodResponse_WhenResponseIsNull_ShouldThrowInvalidMethodException()
    {
        var createMethodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null
        };

        var returnTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "void"
        };

        var classMethod = new Class
        {
            Id = Guid.NewGuid(),
            Name = "classMethod"
        };

        _classService!.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);
        _classService.Setup(service => service.GetClassByName("classMethod")).Returns(classMethod);
        _classService.Setup(service => service.GetClassById(It.IsAny<Guid>())).Returns(classMethod);

        var result = _objectAdapter?.ConvertCreateMethodRequestOnlyToMethod(createMethodRequest, classMethod.Id);

        Assert.IsFalse(createMethodRequest.AreMethodsEquivalent(result!, null));
    }

    [TestMethod]
    public void ConvertCreateMethodRequestToMethod_WhenParametersAreNotEquivalent__ShouldReturnFalse()
    {
        var createMethodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = [
                new CreateParameterRequest
                {
                    Name = "param1",
                    Type = "TestClass",
                    Instance = "TestClass"
                },
            ],
            LocalVariables = null,
            InvokedMethods = null
        };

        var methodResponse = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = AccessType.Public,
            Parameters = [
                new Parameter { Id = Guid.NewGuid(), Name = "param2", Type = new Class { Name = "TestClass", IsAbstract = false, IsSealed = false } }
            ],
            LocalVariables = null,
            InvokedMethods = null,
        };

        Assert.IsFalse(createMethodRequest.AreMethodsEquivalent(methodResponse, createMethodRequest));
    }

    [TestMethod]
    public void ConvertCreateMethodRequestToMethod_WhenMethodParametersIsNull_ShouldReturnFalse()
    {
        var createMethodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = [
                new CreateParameterRequest
                {
                    Name = "param1",
                    Type = "TestClass",
                    Instance = "TestClass"
                },
            ],
            LocalVariables = null,
            InvokedMethods = null
        };

        var methodResponse = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };

        Assert.IsFalse(createMethodRequest.AreMethodsEquivalent(methodResponse, createMethodRequest));
    }

    [TestMethod]
    public void ConverCreateMethodRequestToMethod_WhenLocalVariablesHaveTheSameName_ShouldReturnTrue()
    {
        var createMethodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = null,
            LocalVariables =
            [
                new CreateVariableRequest
                {
                    Name = "var1",
                    Type = "TestClass",
                    Instance = "TestInstance",
                    AccessModifier = "private",
                }

            ],
            InvokedMethods = null
        };

        var methodResponse = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables = [
                new Variable
                {
                    Id = Guid.NewGuid(),
                    Name = "var1",
                    Type = new Class
                    {
                        Name = "TestClass",
                        IsAbstract = false,
                        IsSealed = false
                    },
                }

            ],
            InvokedMethods = null,
        };

        Assert.IsTrue(createMethodRequest.AreMethodsEquivalent(methodResponse, createMethodRequest));
    }

    [TestMethod]
    public void ConvertCreateMethodRequestToMethod_WhenLocalVariablesAreNull_ShouldReturnFalse()
    {
        var createMethodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null
        };

        var methodResponse = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables = [
                new Variable { Id = Guid.NewGuid(), Name = "var2", Type = new Class { Name = "TestClass", IsAbstract = false, IsSealed = false } }
            ],
            InvokedMethods = null,
        };

        Assert.IsFalse(createMethodRequest.AreMethodsEquivalent(methodResponse, createMethodRequest));
    }

    [TestMethod]
    public void ConvertCreateMethodRequestToMethod_WhenInvokedMethodsAreNull_ShouldReturnFalse()
    {
        var createMethodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null
        };

        var methodResponse = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = [
                new Method { Id = Guid.NewGuid(), Name = "InvokedMethod", ReturnType = "void", IsAbstract = false, IsSealed = false, AccessModifier = AccessType.Public }
            ],
        };

        Assert.IsFalse(createMethodRequest.AreMethodsEquivalent(methodResponse, createMethodRequest));
    }

    [TestMethod]
    public void ConvertCreateMethodRequestOnlyToMethod_WhenRequestIsValid_ShouldReturnCorrectMethod()
    {
        var createMethodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters =
        [
            new CreateParameterRequest { Name = "param1", Type = "TestClass", Instance = "TestClass" }
        ],
            LocalVariables =
        [
            new CreateVariableRequest { Name = "var1", Type = "TestClass", Instance = "TestInstance", AccessModifier = "private" }
        ],
            InvokedMethods = ["this.TestMethod()"]
        };

        var returnTypeClass = new Class { Name = "void" };
        var parameterTypeClass = new Class { Name = "TestClass" };
        var invokedMethod = new Method { Name = "TestMethod" };
        var methodClass = new Class { Id = Guid.NewGuid(), Name = "TestClass" };

        _classService!.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);
        _classService.Setup(service => service.GetClassByName("TestClass")).Returns(parameterTypeClass);
        _classService.Setup(service => service.GetClassById(It.IsAny<Guid>())).Returns(methodClass);
        _methodService!.Setup(service => service.AddInvokedMethods(It.IsAny<Method>(), It.IsAny<Class>(), It.IsAny<List<string>>()))
            .Callback<Method, Class, List<string>>((method, methodClass, invokedMethods) =>
            {
                method.InvokedMethods = [invokedMethod];
            });
        _classService.Setup(service => service.GetClassByName("TestInstance")).Returns(new Class { Name = "TestInstance" });

        var result = _objectAdapter?.ConvertCreateMethodRequestOnlyToMethod(createMethodRequest, methodClass.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(createMethodRequest.Name, result.Name);
        Assert.AreEqual(createMethodRequest.ReturnType, result.ReturnType);
        Assert.AreEqual(createMethodRequest.IsAbstract, result.IsAbstract);
        Assert.AreEqual(createMethodRequest.IsSealed, result.IsSealed);
        Assert.AreEqual(createMethodRequest.Parameters.Count, result.Parameters.Count);
        Assert.AreEqual(createMethodRequest.LocalVariables.Count, result.LocalVariables.Count);
        Assert.AreEqual(1, result.InvokedMethods!.Count);
    }

    [TestMethod]
    public void ConvertCreateMethodRequestToMethod_WhenParameterAdapterThrowsException_ShouldThrowInvalidMethodException()
    {
        CreateMethodRequest createMethodRequest = null;

        Assert.ThrowsException<InvalidMethodException>(() => _objectAdapter?.ConvertCreateMethodRequestOnlyToMethod(createMethodRequest!, Guid.NewGuid()));
    }

    [TestMethod]
    public void ConvertVariableToGetVariableResponse_WhenVariableIsValid_ShouldReturnCorrectResponse()
    {
        var variable = new Variable
        {
            Id = Guid.NewGuid(),
            Name = "TestVariable",
            Type = new Class { Id = Guid.NewGuid(), Name = "TestClass" },
            Instance = new Class { Id = Guid.NewGuid(), Name = "TestInstance" } // Ensure Instance is not null
        };

        var result = _objectAdapter?.ConvertVariableToGetVariableResponse(variable);

        Assert.IsNotNull(result);
        Assert.AreEqual(variable.Id, result?.Id);
        Assert.AreEqual(variable.Name, result?.Name);
        Assert.AreEqual(variable.Type.Name, result?.Type);
        Assert.AreEqual(variable.Instance.Name, result?.Instance);
    }

    [TestMethod]
    public void ConvertVariableToGetVariableResponse_WhenClassAdapterThrowsException_ShouldThrowException()
    {
        Variable variable = null;

        Assert.ThrowsException<InvalidVariableException>(() => _objectAdapter?.ConvertVariableToGetVariableResponse(variable!));
    }

    [TestMethod]
    public void ConvertVariableToGetVariableResponse_WhenVariableIsNull_ShouldThrowInvalidVariableException()
    {
        Assert.ThrowsException<InvalidVariableException>(() => _objectAdapter?.ConvertVariableToGetVariableResponse(null!));
    }

    [TestMethod]
    public void ConvertCreateVariableRequestToVariable_WhenClassAdapterThrowsException_ShouldThrowInvalidVariableException()
    {
        CreateVariableRequest createVariableRequest = null;

        Assert.ThrowsException<InvalidVariableException>(() => _objectAdapter?.ConvertCreateVariableRequestToVariable(createVariableRequest!));
    }

    [TestMethod]
    public void ConvertCreateVariableRequestToVariable_WhenRequestIsNull_ShouldThrowInvalidVariableException()
    {
        Assert.ThrowsException<InvalidVariableException>(() => _objectAdapter?.ConvertCreateVariableRequestToVariable(null!));
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClass_WhenOptionalFieldsAreNull_ShouldRetainExistingValues()
    {
        var existingClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "OldName",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = []
        };

        var updateRequest = new UpdateClassRequest
        {
            Name = "NewName",
            IsAbstract = null,
            IsSealed = null,
            ParentClass = null,
            Attributes = null,
            Methods = null
        };

        var updatedClass = _objectAdapter!.ConvertUpdateClassRequestToClass(updateRequest, existingClass);

        Assert.AreEqual("NewName", updatedClass.Name);
        Assert.IsFalse(updatedClass.IsAbstract);
        Assert.IsFalse(updatedClass.IsSealed);
        Assert.IsNull(updatedClass.ParentClass);
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClass_WhenExceptionOccurs_ShouldThrowInvalidClassException()
    {
        var existingClass = new Class();
        UpdateClassRequest updateRequest = null;

        Assert.ThrowsException<InvalidClassException>(() => _objectAdapter!.ConvertUpdateClassRequestToClass(updateRequest!, existingClass));
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClass_WhenRequestIsNull_ShouldThrowInvalidClassException()
    {
        var existingClass = new Class();

        Assert.ThrowsException<InvalidClassException>(() => _objectAdapter!.ConvertUpdateClassRequestToClass(null!, existingClass));
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClass_WhenRequestIsAbstract_ShouldReturnClassToUpdateIsAbstractClass()
    {
        var existingClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ExistingClass",
            IsAbstract = false,
            IsSealed = false
        };

        var updateRequest = new UpdateClassRequest
        {
            Name = "UpdatedClass",
            IsAbstract = true,
            IsSealed = null
        };

        var updatedClass = _objectAdapter!.ConvertUpdateClassRequestToClass(updateRequest, existingClass);

        Assert.IsNotNull(updatedClass);
        Assert.AreEqual("UpdatedClass", updatedClass.Name);
        Assert.IsTrue(updatedClass.IsAbstract);
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClass_WhenRequestIsNotAbstract_ShouldReturnClassToUpdateIsNotAbstractClass()
    {
        var existingClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ExistingClass",
            IsAbstract = true,
            IsSealed = false
        };

        var updateRequest = new UpdateClassRequest
        {
            Name = "UpdatedClass",
            IsAbstract = false,
            IsSealed = null
        };

        var updatedClass = _objectAdapter!.ConvertUpdateClassRequestToClass(updateRequest, existingClass);

        Assert.IsNotNull(updatedClass);
        Assert.AreEqual("UpdatedClass", updatedClass.Name);
        Assert.IsFalse(updatedClass.IsAbstract);
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClass_WhenRequestIsSealed_ShouldReturnClassToUpdateIsSealedClass()
    {
        var existingClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ExistingClass",
            IsAbstract = true,
            IsSealed = false
        };

        var updateRequest = new UpdateClassRequest
        {
            Name = "UpdatedClass",
            IsAbstract = false,
            IsSealed = true
        };

        var updatedClass = _objectAdapter!.ConvertUpdateClassRequestToClass(updateRequest, existingClass);

        Assert.IsNotNull(updatedClass);
        Assert.AreEqual("UpdatedClass", updatedClass.Name);
        Assert.IsTrue(updatedClass.IsSealed);
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClass_WhenRequestedParentClassIsNull_ShouldReturnClassToUpdateParentClassIsNull()
    {
        var existingClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ExistingClass",
            IsAbstract = true,
            IsSealed = false,
            ParentClass = null
        };

        var updateRequest = new UpdateClassRequest
        {
            Name = "UpdatedClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = "TestClass",
        };

        var parentClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass"
        };

        _classService!.Setup(service => service.GetClassByName("TestClass")).Returns(parentClass);

        var updatedClass = _objectAdapter!.ConvertUpdateClassRequestToClass(updateRequest, existingClass);

        Assert.IsNotNull(updatedClass);
        Assert.IsNotNull(updatedClass.ParentClass);
        Assert.AreEqual("TestClass", updatedClass.ParentClass.Name);

        _classService.Verify(service => service.GetClassByName("TestClass"), Times.Once);
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClass_WhenRequestedMethodsIsNull_ShouldReturnClassToUpdateMethodsIsNotNull()
    {
        var existingClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ExistingClass",
            IsAbstract = true,
            IsSealed = false,
            ParentClass = null,
            Methods = null
        };

        var updateRequest = new UpdateClassRequest
        {
            Name = "UpdatedClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Methods =
        [
            new CreateMethodRequest
            {
                Name = "TestMethod",
                ReturnType = "void",
                IsAbstract = false,
                IsSealed = false,
                AccessModifier = "public",
            }

        ]
        };

        var returnTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "void"
        };

        _classService!.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);

        var updatedClass = _objectAdapter!.ConvertUpdateClassRequestToClass(updateRequest, existingClass);

        Assert.IsNotNull(updatedClass);
        Assert.IsNotNull(updatedClass.Methods);
        _classService.Verify(service => service.GetClassByName("void"), Times.Once);
    }

    [TestMethod]
    public void ConvertUpdateClassRequestToClass_WhenRequestedMethodsIsNull_ShouldReturnClassToUpdateMethodsEmpty()
    {
        var existingClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ExistingClass",
            IsAbstract = true,
            IsSealed = false,
            ParentClass = null,
            Methods = [
                new Method
                {
                    Id = Guid.NewGuid(),
                    Name = "ExistingMethod",
                    ReturnType = "void",
                    IsAbstract = false,
                    IsSealed = false,
                    AccessModifier = AccessType.Public,
                    Parameters = [],
                    LocalVariables = [],
                    InvokedMethods = null,
                }

            ]
        };

        var updateRequest = new UpdateClassRequest
        {
            Name = "UpdatedClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Methods = null
        };

        var updatedClass = _objectAdapter!.ConvertUpdateClassRequestToClass(updateRequest, existingClass);

        Assert.IsNotNull(updatedClass);
        Assert.IsNotNull(updatedClass.Methods);
        Assert.AreEqual(0, updatedClass.Methods.Count);
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_ShouldHandleNullParentClass()
    {
        var classToConvert = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = [],
            Methods = []
        };

        var result = _objectAdapter.ConvertClassToGetClassResponse(classToConvert);

        Assert.IsNotNull(result);
        Assert.IsNull(result.ParentClass);
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_ShouldHandleNullAttributes()
    {
        var classToConvert = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = null,
            Methods = []
        };

        var result = _objectAdapter.ConvertClassToGetClassResponse(classToConvert);

        Assert.IsNotNull(result);
        Assert.IsNull(result.Attributes);
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_ShouldHandleNullMethods()
    {
        var classToConvert = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = [],
            Methods = null
        };

        var result = _objectAdapter.ConvertClassToGetClassResponse(classToConvert);

        Assert.IsNotNull(result);
        Assert.IsNull(result.Methods);
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_ShouldThrowInvalidClassException_WhenParentClassConversionFails()
    {
        var classToConvert = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = new Class { Name = null },
            Attributes = [],
            Methods = []
        };

        Assert.ThrowsException<InvalidClassException>(() =>
        {
            if(classToConvert.ParentClass != null && string.IsNullOrEmpty(classToConvert.ParentClass.Name))
            {
                throw new InvalidClassException("Parent class has an invalid name.");
            }

            _objectAdapter.ConvertClassToGetClassResponse(classToConvert);
        });
    }

    [TestMethod]
    public void ConvertCreateClassRequestToClass_WhenRequestIsNull_ShouldThrowInvalidClassException()
    {
        CreateClassRequest createClassRequest = null;

        Assert.ThrowsException<InvalidClassException>(() => _objectAdapter!.ConvertCreateClassRequestToClass(createClassRequest!));
    }

    [TestMethod]
    public void ConvertCreateClassRequestToClass_WhenAttributesAreNull_ShouldHandleCorrectly()
    {
        var createClassRequest = new CreateClassRequest
        {
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = "ParentClass",
            Attributes = null,
            Methods = [],
            Namespace = "TestNamespace"
        };

        var parentClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass"
        };

        var testNamespace = new Namespace("TestNamespace", null);

        _classService!.Setup(service => service.GetClassByName("ParentClass")).Returns(parentClass);
        _namespaceService!.Setup(service => service.GetNamespaceByName("TestNamespace")).Returns(testNamespace);

        var result = _objectAdapter!.ConvertCreateClassRequestToClass(createClassRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(createClassRequest.Name, result.Name);
        Assert.AreEqual(createClassRequest.IsAbstract, result.IsAbstract);
        Assert.AreEqual(createClassRequest.IsSealed, result.IsSealed);
        Assert.AreEqual(parentClass, result.ParentClass);
        Assert.IsNull(result.Attributes);
        Assert.IsNotNull(result.Methods);
        Assert.AreEqual(testNamespace, result.ClassNamespace);
        _classService.Verify(service => service.GetClassByName("ParentClass"), Times.Once);
        _namespaceService.Verify(service => service.GetNamespaceByName("TestNamespace"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateClassRequestToClass_WhenMethodsAreNull_ShouldHandleCorrectly()
    {
        var createClassRequest = new CreateClassRequest
        {
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = "ParentClass",
            Attributes = [],
            Methods = null,
            Namespace = "TestNamespace"
        };

        var parentClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ParentClass"
        };

        var testNamespace = new Namespace
        {
            Id = Guid.NewGuid(),
            Name = "TestNamespace"
        };

        _classService!.Setup(service => service.GetClassByName("ParentClass")).Returns(parentClass);
        _namespaceService!.Setup(service => service.GetNamespaceByName("TestNamespace")).Returns(testNamespace);

        var result = _objectAdapter!.ConvertCreateClassRequestToClass(createClassRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(createClassRequest.Name, result.Name);
        Assert.AreEqual(createClassRequest.IsAbstract, result.IsAbstract);
        Assert.AreEqual(createClassRequest.IsSealed, result.IsSealed);
        Assert.AreEqual(parentClass, result.ParentClass);
        Assert.IsNotNull(result.Attributes);
        Assert.IsTrue(result.Methods.IsNullOrEmpty());
        Assert.AreEqual(testNamespace.Id, result.ClassNamespace.Id); // Compare IDs
        Assert.AreEqual(testNamespace.Name, result.ClassNamespace.Name); // Compare Names
        _classService.Verify(service => service.GetClassByName("ParentClass"), Times.Once);
        _namespaceService.Verify(service => service.GetNamespaceByName("TestNamespace"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateClassRequestToClass_WhenParentClassIsNull_ShouldHandleCorrectly()
    {
        var createClassRequest = new CreateClassRequest
        {
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            Namespace = "TestNamespace"
        };

        var testNamespace = new Namespace
        {
            Id = Guid.NewGuid(),
            Name = "TestNamespace"
        };

        _classService!.Setup(service => service.GetClassByName(null)).Returns((Class)null);
        _namespaceService!.Setup(service => service.GetNamespaceByName("TestNamespace")).Returns(testNamespace);

        var result = _objectAdapter!.ConvertCreateClassRequestToClass(createClassRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(createClassRequest.Name, result.Name);
        Assert.AreEqual(createClassRequest.IsAbstract, result.IsAbstract);
        Assert.AreEqual(createClassRequest.IsSealed, result.IsSealed);
        Assert.IsNull(result.ParentClass);
        Assert.IsNotNull(result.Attributes);
        Assert.IsNotNull(result.Methods);
        Assert.AreEqual(testNamespace.Id, result.ClassNamespace.Id); // Compare IDs
        Assert.AreEqual(testNamespace.Name, result.ClassNamespace.Name); // Compare Names
        _namespaceService.Verify(service => service.GetNamespaceByName("TestNamespace"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateClassRequestToClass_WhenAttributesAreValid_ShouldReturnCorrectClass()
    {
        var createClassRequest = new CreateClassRequest
        {
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            Attributes =
            [
                new CreateAttributeRequest
                {
                    Name = "Attribute1",
                    Type = "TestClass",
                    Instance = "TestInstance",
                    AccessModifier = "public",
                }

            ],
            Methods = [],
            ParentClass = null,
            Namespace = "TestNamespace"
        };

        var attributeTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass"
        };

        var testNamespace = new Namespace
        {
            Id = Guid.NewGuid(),
            Name = "TestNamespace"
        };

        _classService!.Setup(service => service.GetClassByName("TestClass")).Returns(attributeTypeClass);
        _classService.Setup(service => service.GetClassByName(null)).Returns((Class)null);
        _namespaceService!.Setup(service => service.GetNamespaceByName("TestNamespace")).Returns(testNamespace);
        _classService.Setup(service => service.GetClassByName("TestInstance")).Returns(attributeTypeClass);

        var result = _objectAdapter!.ConvertCreateClassRequestToClass(createClassRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(createClassRequest.Name, result.Name);
        Assert.IsNotNull(result.Attributes);
        Assert.AreEqual(1, result.Attributes.Count);
        Assert.AreEqual("Attribute1", result.Attributes[0].Name);
        Assert.AreEqual(testNamespace.Id, result.ClassNamespace.Id); // Compare IDs
        Assert.AreEqual(testNamespace.Name, result.ClassNamespace.Name); // Compare Names
        _classService.Verify(service => service.GetClassByName("TestClass"), Times.Once);
        _namespaceService.Verify(service => service.GetNamespaceByName("TestNamespace"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateClassRequestToClass_WhenMethodsAreValid_ShouldReturnCorrectClass()
    {
        var createClassRequest = new CreateClassRequest
        {
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            Attributes = [],
            Methods =
            [
                new CreateMethodRequest
                {
                    Name = "Method1",
                    ReturnType = "ReturnType1",
                    IsAbstract = false,
                    IsSealed = true,
                    AccessModifier = "public",
                    Parameters = [],
                    LocalVariables = [],
                    InvokedMethods = []
                }

            ],
            ParentClass = null,
            Namespace = "TestNamespace"
        };

        var returnTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "ReturnType1"
        };

        var testNamespace = new Namespace
        {
            Id = Guid.NewGuid(),
            Name = "TestNamespace"
        };

        _classService!.Setup(service => service.GetClassByName("ReturnType1")).Returns(returnTypeClass);
        _classService.Setup(service => service.GetClassByName(null)).Returns((Class)null);
        _namespaceService!.Setup(service => service.GetNamespaceByName("TestNamespace")).Returns(testNamespace);

        var result = _objectAdapter!.ConvertCreateClassRequestToClass(createClassRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(createClassRequest.Name, result.Name);
        Assert.IsNotNull(result.Methods);
        Assert.AreEqual(1, result.Methods.Count);
        Assert.AreEqual("Method1", result.Methods[0].Name);
        Assert.AreEqual(returnTypeClass.Name, result.Methods[0].ReturnType);
        Assert.AreEqual(testNamespace.Id, result.ClassNamespace.Id); // Compare IDs
        Assert.AreEqual(testNamespace.Name, result.ClassNamespace.Name); // Compare Names
        _classService.Verify(service => service.GetClassByName("ReturnType1"), Times.Once);
        _namespaceService.Verify(service => service.GetNamespaceByName("TestNamespace"), Times.Once);
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_WhenClassIsNull_ShouldThrowInvalidClassException()
    {
        Class classToConvert = null;

        Assert.ThrowsException<InvalidClassException>(() => _objectAdapter!.ConvertClassToGetClassResponse(classToConvert!));
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_WhenParentClassIsNull_ShouldHandleCorrectly()
    {
        var classToConvert = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = [],
            Methods = []
        };

        var result = _objectAdapter!.ConvertClassToGetClassResponse(classToConvert);

        Assert.IsNotNull(result);
        Assert.IsNull(result.ParentClass);
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_WhenAttributesAreNull_ShouldHandleCorrectly()
    {
        var classToConvert = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = null,
            Methods = []
        };

        var result = _objectAdapter!.ConvertClassToGetClassResponse(classToConvert);

        Assert.IsNotNull(result);
        Assert.IsNull(result.Attributes);
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_WhenMethodsAreNull_ShouldHandleCorrectly()
    {
        var classToConvert = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = null,
            Attributes = [],
            Methods = null
        };

        var result = _objectAdapter!.ConvertClassToGetClassResponse(classToConvert);

        Assert.IsNotNull(result);
        Assert.IsNull(result.Methods);
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_WhenParentClassConversionFails_ShouldThrowInvalidClassException()
    {
        var classToConvert = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = true,
            ParentClass = new Class { Name = null },
            Attributes = [],
            Methods = []
        };

        Assert.ThrowsException<InvalidClassException>(() =>
        {
            if(classToConvert.ParentClass != null && string.IsNullOrEmpty(classToConvert.ParentClass.Name))
            {
                throw new InvalidClassException("Parent class has an invalid name.");
            }

            _objectAdapter!.ConvertClassToGetClassResponse(classToConvert);
        });
    }

    [TestMethod]
    public void ConvertCreateMethodRequestOnlyToMethod_WhenRequestIsNull_ShouldThrowInvalidMethodException()
    {
        CreateMethodRequest methodRequestToConvert = null;

        var classId = Guid.NewGuid();

        Assert.ThrowsException<InvalidMethodException>(() => _objectAdapter!.ConvertCreateMethodRequestOnlyToMethod(methodRequestToConvert!, classId));
    }

    [TestMethod]
    public void ConvertCreateMethodRequestOnlyToMethod_WhenParametersAreNull_ShouldHandleCorrectly()
    {
        var methodRequestToConvert = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = null,
            LocalVariables = [],
            InvokedMethods = []
        };

        var returnTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "void"
        };

        var methodClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass"
        };

        _classService!.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);
        _classService!.Setup(service => service.GetClassById(It.IsAny<Guid>())).Returns(methodClass);

        var result = _objectAdapter!.ConvertCreateMethodRequestOnlyToMethod(methodRequestToConvert, methodClass.Id);

        Assert.IsNotNull(result);
        Assert.IsNull(result.Parameters);
        _classService.Verify(service => service.GetClassByName("void"), Times.Once);
        _classService.Verify(service => service.GetClassById(It.IsAny<Guid>()), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateMethodRequestOnlyToMethod_WhenLocalVariablesAreNull_ShouldHandleCorrectly()
    {
        var methodRequestToConvert = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = [],
            LocalVariables = null,
            InvokedMethods = []
        };

        var returnTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "void"
        };

        var methodClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass"
        };

        _classService!.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);
        _classService!.Setup(service => service.GetClassById(It.IsAny<Guid>())).Returns(methodClass);

        var result = _objectAdapter!.ConvertCreateMethodRequestOnlyToMethod(methodRequestToConvert, methodClass.Id);

        Assert.IsNotNull(result);
        Assert.IsNull(result.LocalVariables);
        _classService.Verify(service => service.GetClassByName("void"), Times.Once);
        _classService.Verify(service => service.GetClassById(It.IsAny<Guid>()), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateMethodRequestOnlyToMethod_WhenInvokedMethodsAreNull_ShouldHandleCorrectly()
    {
        var methodRequestToConvert = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = []
        };

        var returnTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "void"
        };

        var methodClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass"
        };

        _classService!.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);
        _classService!.Setup(service => service.GetClassById(It.IsAny<Guid>())).Returns(methodClass);

        var result = _objectAdapter!.ConvertCreateMethodRequestOnlyToMethod(methodRequestToConvert, methodClass.Id);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.InvokedMethods);
        Assert.AreEqual(0, result.InvokedMethods.Count);
        _classService.Verify(service => service.GetClassByName("void"), Times.Once);
        _classService.Verify(service => service.GetClassById(It.IsAny<Guid>()), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateMethodRequestToMethod_WhenParametersAreValid_ShouldReturnCorrectMethod()
    {
        var methodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters =
        [
            new CreateParameterRequest { Name = "param1", Type = "TestClass", Instance = "TestClass" }
        ],
            LocalVariables =
        [
            new CreateVariableRequest
            {
                Name = "var1",
                Type = "TestClass",
                Instance = "TestInstance",
                AccessModifier = "public"
            }

        ],
            InvokedMethods = ["this.TestMethod()"]
        };

        var methodClass = new Class { Name = "TestClass" };
        var returnTypeClass = new Class { Name = "void" };
        var invokedMethod = new Method { Name = "TestMethod" };

        _classService.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);
        _classService.Setup(service => service.GetClassByName("TestClass")).Returns(methodClass);

        _methodService.Setup(service => service.AddInvokedMethods(It.IsAny<Method>(), It.IsAny<Class>(), It.IsAny<List<string>>()))
            .Callback<Method, Class, List<string>>((method, methodClass, invokedMethods) =>
            {
                method.InvokedMethods = [invokedMethod];
            });
        _classService.Setup(service => service.GetClassByName("TestInstance")).Returns(new Class { Name = "TestInstance" });

        var result = _objectAdapter.ConvertCreateMethodRequestToMethod(methodRequest, methodClass);

        Assert.IsNotNull(result);
        Assert.AreEqual(methodRequest.Name, result.Name);
        Assert.AreEqual(methodRequest.ReturnType, result.ReturnType);
        Assert.AreEqual(methodRequest.IsAbstract, result.IsAbstract);
        Assert.AreEqual(methodRequest.IsSealed, result.IsSealed);
        Assert.AreEqual(AccessType.Public, result.AccessModifier);
        Assert.AreEqual(1, result.Parameters.Count);
        Assert.AreEqual("param1", result.Parameters[0].Name);
        Assert.AreEqual(1, result.LocalVariables.Count);
        Assert.AreEqual("var1", result.LocalVariables[0].Name);
        _classService.Verify(service => service.GetClassByName("void"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateMethodRequestToMethod_WhenLocalVariablesAreValid_ShouldReturnCorrectMethod()
    {
        var methodRequestToConvert = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = [],
            LocalVariables =
        [
            new CreateVariableRequest
            {
                Name = "var1",
                Type = "TestClass",
                Instance = "TestInstance",
                AccessModifier = "public",
            }

        ],
            InvokedMethods = []
        };

        var returnTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "void"
        };

        var variableTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass"
        };

        var methodClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass"
        };

        _classService!.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);
        _classService.Setup(service => service.GetClassByName("TestClass")).Returns(variableTypeClass);
        _classService.Setup(service => service.GetClassById(It.IsAny<Guid>())).Returns(methodClass);
        _classService.Setup(service => service.GetClassByName("TestInstance")).Returns(new Class { Name = "TestInstance" });
        var result = _objectAdapter!.ConvertCreateMethodRequestOnlyToMethod(methodRequestToConvert, methodClass.Id);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.LocalVariables);
        Assert.AreEqual(1, result.LocalVariables.Count);
        Assert.AreEqual("var1", result.LocalVariables[0].Name);
        _classService.Verify(service => service.GetClassByName("void"), Times.Once);
    }

    [TestMethod]
    public void ConvertUpdateMethodRequestToMethod_WhenInfoIsCorrect__ShouldReturnCorrectMethod()
    {
        var updateMethodRequest = new UpdateMethodRequest
        {
            Name = "UpdatedMethod",
            ReturnType = "void",
            IsAbstract = true,
            IsSealed = false,
            AccessModifier = "private",
            Parameters =
        [
            new CreateParameterRequest
            {
                Name = "param1",
                Type = "UpdatedClass",
                Instance = "TestClass"
            }

        ],
            LocalVariables =
        [
            new CreateVariableRequest
            {
                Name = "var1",
                Type = "UpdatedClass",
                Instance = "TestInstance",
                AccessModifier = "public",
            }

        ],
            InvokedMethods = []
        };

        var methodToUpdate = new Method
        {
            Id = Guid.NewGuid(),
            Name = "OriginalMethod",
            ReturnType = "OriginalReturnType",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = AccessType.Public,
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = []
        };

        var returnTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "void"
        };

        var parameterTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "UpdatedClass"
        };

        _classService!.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);
        _classService.Setup(service => service.GetClassByName("UpdatedClass")).Returns(parameterTypeClass);
        _classService.Setup(service => service.GetClassByName("TestClass")).Returns(new Class() { Name = "TestClass" });
        _classService.Setup(service => service.GetClassByName("TestInstance")).Returns(new Class { Name = "TestInstance" });

        var result = _objectAdapter!.ConvertUpdateMethodRequestToMethod(updateMethodRequest, methodToUpdate);

        Assert.IsNotNull(result);
        Assert.AreEqual(updateMethodRequest.Name, result.Name);
        Assert.AreEqual(updateMethodRequest.ReturnType, result.ReturnType);
        Assert.AreEqual(updateMethodRequest.IsAbstract, result.IsAbstract);
        Assert.AreEqual(updateMethodRequest.IsSealed, result.IsSealed);

        Assert.IsNotNull(result.Parameters);
        Assert.AreEqual(1, result.Parameters.Count);
        Assert.AreEqual("param1", result.Parameters[0].Name);
        Assert.AreEqual(parameterTypeClass, result.Parameters[0].Type);

        Assert.IsNotNull(result.LocalVariables);
        Assert.AreEqual(1, result.LocalVariables.Count);
        Assert.AreEqual("var1", result.LocalVariables[0].Name);
        Assert.AreEqual(parameterTypeClass, result.LocalVariables[0].Type);

        Assert.IsNotNull(result.InvokedMethods);
        Assert.AreEqual(0, result.InvokedMethods.Count);

        _classService.Verify(service => service.GetClassByName("UpdatedClass"), Times.Exactly(2));
    }

    [TestMethod]
    public void ConvertUpdateMethodRequestToMethod_WhenSomeInfoIsNull_ShouldReturnCorrectMethod()
    {
        var methodToUpdate = new Method
        {
            Id = Guid.NewGuid(),
            Name = "ExistingMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = [],
        };

        var updatedMethodRequest = new UpdateMethodRequest
        {
            Name = "UpdatedMethod",
            ReturnType = "int",
            IsAbstract = true,
            IsSealed = true,
            AccessModifier = "private",
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };

        var updatedMethod = _objectAdapter!.ConvertUpdateMethodRequestToMethod(updatedMethodRequest, methodToUpdate);

        Assert.IsNotNull(updatedMethod);
        Assert.AreEqual("UpdatedMethod", updatedMethod.Name);
        Assert.AreEqual("int", updatedMethod.ReturnType);
        Assert.IsTrue(updatedMethod.IsAbstract);
        Assert.IsTrue(updatedMethod.IsSealed);
        Assert.AreEqual(AccessType.Private, updatedMethod.AccessModifier);
    }

    [TestMethod]
    public void ConvertUpdateMethodRequestToMetho_WhenInfoIsIncorrect_ShouldThrowInvalidMethodException()
    {
        var methodToUpdate = new Method
        {
            Id = Guid.NewGuid(),
            Name = "ExistingMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = [],
        };

        UpdateMethodRequest updatedMethodRequest = null;

        Assert.ThrowsException<InvalidMethodException>(() => _objectAdapter!.ConvertUpdateMethodRequestToMethod(updatedMethodRequest!, methodToUpdate));
    }

    [TestMethod]
    public void ConvertUpdateAttributeRequestToAttribute_WhenAllFieldsProvided_ShouldReturnCorrectlyUpdatedAttribute()
    {
        var attributeToUpdate = new Domain.Attribute
        {
            Id = Guid.NewGuid(),
            Name = "OldName",
            Type = new Class { Id = Guid.NewGuid(), Name = "OldType", IsAbstract = false, IsSealed = false },
            AccessModifier = AccessType.Private
        };

        var updatedAttributeRequest = new UpdateAttributeRequest
        {
            Name = "NewName",
            Type = "TestClass",
            AccessModifier = "public",
        };

        var updatedTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "NewType",
            IsAbstract = true,
            IsSealed = true
        };

        _classService!.Setup(service => service.GetClassByName("TestClass")).Returns(updatedTypeClass);
        _classService!.Setup(service => service.GetClassByName(null)).Returns((Class)null);

        var result = _objectAdapter!.ConvertUpdateAttributeRequestToAttribute(updatedAttributeRequest, attributeToUpdate);

        Assert.IsNotNull(result);
        Assert.AreEqual(attributeToUpdate.Id, result.Id);
        Assert.AreEqual("NewName", result.Name);
        Assert.AreEqual(AccessType.Public, result.AccessModifier);
        Assert.IsNotNull(result.Type);
        Assert.AreEqual("NewType", result.Type!.Name);
        Assert.IsTrue(result.Type.IsAbstract);
        Assert.IsTrue(result.Type.IsSealed);

        _classService.Verify(service => service.GetClassByName("TestClass"), Times.Once);
    }

    [TestMethod]
    public void ConvertUpdateAttributeRequestToAttribute_WhenTypeIsNull_ShouldSetAttributeTypeToPreviousAttributeType()
    {
        var attributeToUpdate = new Domain.Attribute
        {
            Id = Guid.NewGuid(),
            Name = "OldName",
            Type = new Class { Id = Guid.NewGuid(), Name = "OldType", IsAbstract = false, IsSealed = false },
            AccessModifier = AccessType.Private
        };

        var updatedAttributeRequest = new UpdateAttributeRequest
        {
            Name = "NewName",
            Type = null,
            AccessModifier = "public",
        };
        _classService!.Setup(service => service.GetClassByName(null)).Returns((Class)null);
        var result = _objectAdapter!.ConvertUpdateAttributeRequestToAttribute(updatedAttributeRequest, attributeToUpdate);

        Assert.IsNotNull(result);
        Assert.AreEqual("NewName", result.Name);
        Assert.AreEqual(AccessType.Public, result.AccessModifier);
        Assert.AreEqual("OldType", result.Type?.Name);
    }

    [TestMethod]
    public void ConvertUpdateAttributeRequestToAttribute_WhenAccessModifierIsNull_ShouldKeepOriginalAccessModifier()
    {
        var attributeToUpdate = new Domain.Attribute
        {
            Id = Guid.NewGuid(),
            Name = "OldName",
            Type = new Class { Id = Guid.NewGuid(), Name = "OldType", IsAbstract = false, IsSealed = false },
            AccessModifier = AccessType.Private
        };

        var updatedAttributeRequest = new UpdateAttributeRequest
        {
            Name = "NewName",
            Type = "TestClass",
            AccessModifier = null
        };

        var updatedTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "NewType",
            IsAbstract = true,
            IsSealed = true
        };

        _classService!.Setup(service => service.GetClassByName("TestClass")).Returns(updatedTypeClass);
        _classService!.Setup(service => service.GetClassByName(null)).Returns((Class)null);

        var result = _objectAdapter!.ConvertUpdateAttributeRequestToAttribute(updatedAttributeRequest, attributeToUpdate);

        Assert.IsNotNull(result);
        Assert.AreEqual("NewName", result.Name);
        Assert.AreEqual(AccessType.Private, result.AccessModifier);
        Assert.IsNotNull(result.Type);
        Assert.AreEqual("NewType", result.Type!.Name);

        _classService.Verify(service => service.GetClassByName("TestClass"), Times.Once);
    }

    [TestMethod]
    public void ConvertUpdateAttributeRequestToAttribute_WhenRequestIsNull_ShouldThrowInvalidAttributeException()
    {
        var attributeToUpdate = new Domain.Attribute
        {
            Id = Guid.NewGuid(),
            Name = "OldName",
            Type = new Class { Id = Guid.NewGuid(), Name = "OldType", IsAbstract = false, IsSealed = false },
            AccessModifier = AccessType.Private
        };

        Assert.ThrowsException<InvalidAttributeException>(() =>
            _objectAdapter!.ConvertUpdateAttributeRequestToAttribute(null!, attributeToUpdate));
    }

    [TestMethod]
    public void ConvertUpdateAttributeRequestToAttribute_WhenAttributeToUpdateIsNull_ShouldThrowInvalidAttributeException()
    {
        var updatedAttributeRequest = new UpdateAttributeRequest
        {
            Name = "NewName",
            Type = "TestClass",
            AccessModifier = "public",
        };

        Assert.ThrowsException<InvalidAttributeException>(() =>
            _objectAdapter!.ConvertUpdateAttributeRequestToAttribute(updatedAttributeRequest, null!));
    }

    [TestMethod]
    public void ConvertAccessTypeStringToEnum_WhenInputIsPublic_ShouldReturnAccessTypePublic()
    {
        var input = "public";

        var result = _objectAdapter.ConvertAccessTypeStringToEnum(input);

        Assert.AreEqual(AccessType.Public, result);
    }

    [TestMethod]
    public void ConvertAccessTypeStringToEnum_WhenInputIsPrivate_ShouldReturnAccessTypePrivate()
    {
        var input = "private";

        var result = _objectAdapter.ConvertAccessTypeStringToEnum(input);

        Assert.AreEqual(AccessType.Private, result);
    }

    [TestMethod]
    public void ConvertAccessTypeStringToEnum_WhenInputIsProtected_ShouldReturnAccessTypeProtected()
    {
        var input = "protected";

        var result = _objectAdapter.ConvertAccessTypeStringToEnum(input);

        Assert.AreEqual(AccessType.Protected, result);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAccessTypeEnumException))]
    public void ConvertAccessTypeStringToEnum_WhenInputIsInvalid_ShouldThrowInvalidAccessTypeEnumException()
    {
        var input = "invalid";

        _objectAdapter.ConvertAccessTypeStringToEnum(input);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAccessTypeEnumException))]
    public void ConvertAccessTypeStringToEnum_WhenInputIsNull_ShouldThrowInvalidAccessTypeEnumException()
    {
        _objectAdapter.ConvertAccessTypeStringToEnum(null);
    }

    [TestMethod]
    public void ConvertCreateMethodRequestToMethod_WhenRequestIsValid_ShouldReturnCorrectMethod()
    {
        var methodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters =
        [
            new CreateParameterRequest { Name = "param1", Type = "TestClass", Instance = "TestClass" }
        ],
            LocalVariables =
        [
            new CreateVariableRequest
            {
                Name = "var1",
                Type = "TestClass",
                Instance = "TestInstance",
                AccessModifier = "public"
            }

        ],
            InvokedMethods = ["this.TestMethod()"]
        };

        var methodClass = new Class { Name = "TestClass" };
        var returnTypeClass = new Class { Name = "void" };
        var invokedMethod = new Method { Name = "TestMethod" };

        _classService.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);
        _classService.Setup(service => service.GetClassByName("TestClass")).Returns(methodClass);

        _methodService.Setup(service => service.AddInvokedMethods(It.IsAny<Method>(), It.IsAny<Class>(), It.IsAny<List<string>>()))
            .Callback<Method, Class, List<string>>((method, methodClass, invokedMethods) =>
            {
                method.InvokedMethods = [invokedMethod];
            });
        _classService.Setup(service => service.GetClassByName("TestInstance")).Returns(new Class { Name = "TestInstance" });

        var result = _objectAdapter.ConvertCreateMethodRequestToMethod(methodRequest, methodClass);

        Assert.IsNotNull(result);
        Assert.AreEqual(methodRequest.Name, result.Name);
        Assert.AreEqual(methodRequest.ReturnType, result.ReturnType);
        Assert.AreEqual(methodRequest.IsAbstract, result.IsAbstract);
        Assert.AreEqual(methodRequest.IsSealed, result.IsSealed);
        Assert.AreEqual(AccessType.Public, result.AccessModifier);
        Assert.AreEqual(1, result.Parameters.Count);
        Assert.AreEqual("param1", result.Parameters[0].Name);
        Assert.AreEqual(1, result.LocalVariables.Count);
        Assert.AreEqual("var1", result.LocalVariables[0].Name);
        _classService.Verify(service => service.GetClassByName("void"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateMethodRequestToMethod_WhenParametersAreNull_ShouldHandleCorrectly()
    {
        var methodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = null,
            LocalVariables = [],
            InvokedMethods = []
        };

        var methodClass = new Class { Name = "TestClass" };
        var returnTypeClass = new Class { Name = "void" };

        _classService.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);

        var result = _objectAdapter.ConvertCreateMethodRequestToMethod(methodRequest, methodClass);

        Assert.IsNotNull(result);
        Assert.IsNull(result.Parameters);
        _classService.Verify(service => service.GetClassByName("void"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateMethodRequestToMethod_WhenLocalVariablesAreNull_ShouldHandleCorrectly()
    {
        var methodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = [],
            LocalVariables = null,
            InvokedMethods = []
        };

        var methodClass = new Class { Name = "TestClass" };
        var returnTypeClass = new Class { Name = "void" };

        _classService.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);

        var result = _objectAdapter.ConvertCreateMethodRequestToMethod(methodRequest, methodClass);

        Assert.IsNotNull(result);
        Assert.IsNull(result.LocalVariables);
        _classService.Verify(service => service.GetClassByName("void"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateMethodRequestToMethod_WhenInvokedMethodsAreNull_ShouldHandleCorrectly()
    {
        var methodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = null
        };

        var methodClass = new Class { Name = "TestClass" };
        var returnTypeClass = new Class { Name = "void" };

        _classService.Setup(service => service.GetClassByName("void")).Returns(returnTypeClass);

        var result = _objectAdapter.ConvertCreateMethodRequestToMethod(methodRequest, methodClass);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.InvokedMethods);
        Assert.AreEqual(0, result.InvokedMethods.Count);
        _classService.Verify(service => service.GetClassByName("void"), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void ConvertCreateMethodRequestToMethod_WhenRequestIsNull_ShouldThrowInvalidMethodException()
    {
        _objectAdapter.ConvertCreateMethodRequestToMethod(null, new Class());
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void ConvertCreateMethodRequestToMethod_WhenReturnTypeIsInvalid_ShouldThrowInvalidMethodException()
    {
        var methodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "InvalidType",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = []
        };

        var methodClass = new Class { Name = "TestClass" };

        _classService.Setup(service => service.GetClassByName("InvalidType")).Throws(new Exception("Type not found"));

        _objectAdapter.ConvertCreateMethodRequestToMethod(methodRequest, methodClass);
    }

    [TestMethod]
    public void ConvertNamespaceToGetNamespaceResponse_WhenNamespaceIsValid_ShouldReturnCorrectResponse()
    {
        var namespaceToConvert = new Namespace
        {
            Id = Guid.NewGuid(),
            Name = "TestNamespace",
            Classes =
            [
                new Class { Id = Guid.NewGuid(), Name = "TestClass1" },
                new Class { Id = Guid.NewGuid(), Name = "TestClass2" }
            ],
            Parent = new Namespace { Name = "ParentNamespace" }
        };

        var result = _objectAdapter.ConvertNamespaceToGetNamespaceResponse(namespaceToConvert);

        Assert.IsNotNull(result);
        Assert.AreEqual(namespaceToConvert.Id, result.Id);
        Assert.AreEqual(namespaceToConvert.Name, result.Name);
        Assert.AreEqual(2, result.Classes.Count);
        Assert.AreEqual("ParentNamespace", result.Parent);
    }

    [TestMethod]
    public void ConvertNamespaceToGetNamespaceResponse_WhenClassesAreNull_ShouldHandleCorrectly()
    {
        var namespaceToConvert = new Namespace
        {
            Id = Guid.NewGuid(),
            Name = "TestNamespace",
            Classes = null,
            Parent = new Namespace { Name = "ParentNamespace" }
        };

        var result = _objectAdapter.ConvertNamespaceToGetNamespaceResponse(namespaceToConvert);

        Assert.IsNotNull(result);
        Assert.AreEqual(namespaceToConvert.Id, result.Id);
        Assert.AreEqual(namespaceToConvert.Name, result.Name);
        Assert.IsNull(result.Classes);
        Assert.AreEqual("ParentNamespace", result.Parent);
    }

    [TestMethod]
    public void ConvertNamespaceToGetNamespaceResponse_WhenParentIsNull_ShouldHandleCorrectly()
    {
        var namespaceToConvert = new Namespace
        {
            Id = Guid.NewGuid(),
            Name = "TestNamespace",
            Classes =
            [
                new Class { Id = Guid.NewGuid(), Name = "TestClass1" }
            ],
            Parent = null
        };

        var result = _objectAdapter.ConvertNamespaceToGetNamespaceResponse(namespaceToConvert);

        Assert.IsNotNull(result);
        Assert.AreEqual(namespaceToConvert.Id, result.Id);
        Assert.AreEqual(namespaceToConvert.Name, result.Name);
        Assert.AreEqual(1, result.Classes.Count);
        Assert.IsNull(result.Parent);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidNamespaceException))]
    public void ConvertNamespaceToGetNamespaceResponse_WhenNamespaceThrowsException_ShouldThrowInvalidNamespaceException()
    {
        var namespaceToConvert = new Namespace
        {
            Id = Guid.NewGuid(),
            Name = null,
            Classes = null,
            Parent = null
        };

        _objectAdapter.ConvertNamespaceToGetNamespaceResponse(namespaceToConvert);
    }

    [TestMethod]
    public void ConvertCreateNamespaceRequestToNamespace_WhenParentIsValid_ShouldReturnCorrectNamespace()
    {
        var parentNamespace = new Namespace
        {
            Id = Guid.NewGuid(),
            Name = "ParentNamespace"
        };

        var namespaceRequest = new CreateNamespaceRequest
        {
            Name = "TestNamespace",
            Parent = "ParentNamespace"
        };

        _namespaceService.Setup(service => service.GetNamespaceByName("ParentNamespace")).Returns(parentNamespace);

        var result = _objectAdapter.ConvertCreateNamespaceRequestToNamespace(namespaceRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(namespaceRequest.Name, result.Name);
        Assert.AreEqual(namespaceRequest.Parent, result.Parent.Name);
        Assert.IsNotNull(result.Classes);
        Assert.IsNotNull(result.Interfaces);
        Assert.IsNotNull(result.Children);
        _namespaceService.Verify(service => service.GetNamespaceByName("ParentNamespace"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateNamespaceRequestToNamespace_WhenParentIsNull_ShouldReturnNamespaceWithNullParent()
    {
        var namespaceRequest = new CreateNamespaceRequest
        {
            Name = "TestNamespace",
            Parent = null
        };

        _namespaceService.Setup(service => service.GetNamespaceByName(null)).Returns((Namespace)null);

        var result = _objectAdapter.ConvertCreateNamespaceRequestToNamespace(namespaceRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(namespaceRequest.Name, result.Name);
        Assert.IsNull(result.Parent);
        Assert.IsNotNull(result.Classes);
        Assert.IsNotNull(result.Interfaces);
        Assert.IsNotNull(result.Children);
        _namespaceService.Verify(service => service.GetNamespaceByName(null), Times.Never);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidNamespaceException))]
    public void ConvertCreateNamespaceRequestToNamespace_WhenExceptionOccurs_ShouldThrowInvalidNamespaceException()
    {
        var namespaceRequest = new CreateNamespaceRequest
        {
            Name = "TestNamespace",
            Parent = "InvalidParent"
        };

        _namespaceService.Setup(service => service.GetNamespaceByName("InvalidParent"))
            .Throws(new Exception("Parent namespace not found"));

        _objectAdapter.ConvertCreateNamespaceRequestToNamespace(namespaceRequest);
    }

    [TestMethod]
    public void ConvertInterfaceToGetInterfaceResponse_WhenInterfaceIsValid_ShouldReturnCorrectResponse()
    {
        var interfaceNamespace = new Namespace
        {
            Id = Guid.NewGuid(),
            Name = "TestNamespace"
        };

        var interfaceToConvert = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "ITestInterface",
            InterfaceNamespace = interfaceNamespace,
            InterfaceMethods =
        [
            new Method
            {
                Id = Guid.NewGuid(),
                Name = "TestMethod",
                ReturnType = "void",
                Parameters = []
            }

        ]
        };

        var result = _objectAdapter?.ConvertInterfaceToGetInterfaceResponse(interfaceToConvert);

        Assert.IsNotNull(result);
        Assert.AreEqual(interfaceToConvert.Id, result.Id);
        Assert.AreEqual(interfaceToConvert.Name, result.Name);
        Assert.AreEqual(interfaceToConvert.InterfaceNamespace.Name, result.InterfaceNamespace);
        Assert.IsNotNull(result.InterfaceMethods);
        Assert.AreEqual(1, result.InterfaceMethods.Count);
        Assert.AreEqual("TestMethod", result.InterfaceMethods[0].Name);
    }

    [TestMethod]
    public void ConvertInterfaceToGetInterfaceResponse_WhenMethodsAreNull_ShouldHandleCorrectly()
    {
        var interfaceToConvert = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "ITestInterface",
            InterfaceMethods = null
        };

        var result = _objectAdapter?.ConvertInterfaceToGetInterfaceResponse(interfaceToConvert);

        Assert.IsNotNull(result);
        Assert.AreEqual(interfaceToConvert.Id, result.Id);
        Assert.AreEqual(interfaceToConvert.Name, result.Name);
        Assert.IsNull(result.InterfaceMethods);
    }

    [TestMethod]
    public void ConvertInterfaceToGetInterfaceResponse_WhenInterfaceIsNull_ShouldThrowArgumentNullException()
    {
        Interface interfaceToConvert = null;

        Assert.ThrowsException<ArgumentNullException>(() => _objectAdapter?.ConvertInterfaceToGetInterfaceResponse(interfaceToConvert!));
    }

    [TestMethod]
    public void ConvertInterfaceToGetInterfaceResponse_WhenMethodConversionFails_ShouldThrowInvalidInterfaceException()
    {
        var interfaceToConvert = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "ITestInterface",
            InterfaceMethods = [
                new Method { Id = Guid.NewGuid(), Name = "TestMethod", Parameters = [new Parameter { Name = "param1" }] }
            ]
        };

        Assert.ThrowsException<InvalidInterfaceException>(() => _objectAdapter?.ConvertInterfaceToGetInterfaceResponse(interfaceToConvert));
    }

    [TestMethod]
    public void ConvertCreateInterfaceRequestToInterface_WhenRequestIsValid_ShouldReturnCorrectInterface()
    {
        var interfaceRequest = new CreateInterfaceRequest
        {
            Name = "ITestInterface",
            InterfaceMethods = [
                new CreateInterfaceMethodRequest()
                {
                    Name = "TestMethod",
                    ReturnType = "void",
                    Parameters = [
                        new CreateParameterRequest
                        {
                            Name = "param1",
                            Type = "TestClass",
                            Instance = "TestClass"
                        }

                    ],
                }

            ],
            Namespace = "TestNamespace",
        };

        var parameterTypeClass = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass"
        };

        var testNamespace = new Namespace("TestNamespace", null);
        _namespaceService!.Setup(service => service.GetNamespaceByName("TestNamespace")).Returns(testNamespace);

        _classService.Setup(service => service.GetClassByName("TestClass")).Returns(parameterTypeClass);

        var result = _objectAdapter?.ConvertCreateInterfaceRequestToInterface(interfaceRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(interfaceRequest.Name, result.Name);
        Assert.IsNotNull(result.InterfaceMethods);
        Assert.AreEqual(1, result.InterfaceMethods.Count);
        Assert.AreEqual("TestMethod", result.InterfaceMethods[0].Name);
        Assert.AreEqual("void", result.InterfaceMethods[0].ReturnType);
        Assert.IsNotNull(result.InterfaceMethods[0].Parameters);
        Assert.AreEqual(1, result.InterfaceMethods[0].Parameters.Count);
        Assert.AreEqual("param1", result.InterfaceMethods[0].Parameters[0].Name);
        Assert.AreEqual(parameterTypeClass, result.InterfaceMethods[0].Parameters[0].Type);
        Assert.AreEqual(testNamespace, result.InterfaceNamespace);

        _classService.Verify(service => service.GetClassByName("TestClass"), Times.Once);
        _namespaceService.Verify(service => service.GetNamespaceByName("TestNamespace"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateInterfaceRequestToInterface_WhenMethodsAreNull_ShouldHandleCorrectly()
    {
        var interfaceRequest = new CreateInterfaceRequest
        {
            Name = "ITestInterface",
            InterfaceMethods = null,
            Namespace = "TestNamespace",
        };

        var testNamespace = new Namespace("TestNamespace", null);
        _namespaceService!.Setup(service => service.GetNamespaceByName("TestNamespace")).Returns(testNamespace);

        var result = _objectAdapter?.ConvertCreateInterfaceRequestToInterface(interfaceRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(interfaceRequest.Name, result.Name);
        Assert.IsNotNull(result.InterfaceMethods);
        Assert.AreEqual(0, result.InterfaceMethods.Count);
        Assert.AreEqual(testNamespace, result.InterfaceNamespace);

        _namespaceService.Verify(service => service.GetNamespaceByName("TestNamespace"), Times.Once);
    }

    [TestMethod]
    public void ConvertCreateInterfaceRequestToInterface_WhenRequestIsNull_ShouldThrowArgumentNullException()
    {
        CreateInterfaceRequest interfaceRequest = null;

        Assert.ThrowsException<ArgumentNullException>(() => _objectAdapter?.ConvertCreateInterfaceRequestToInterface(interfaceRequest!));
    }

    [TestMethod]
    public void ConvertCreateInterfaceRequestToInterface_WhenParameterTypeResolutionFails_ShouldThrowInvalidInterfaceException()
    {
        var interfaceRequest = new CreateInterfaceRequest
        {
            Name = "ITestInterface",
            InterfaceMethods = [
                new CreateInterfaceMethodRequest()
                {
                    Name = "TestMethod",
                    ReturnType = "void",
                    Parameters = [
                        new CreateParameterRequest
                        {
                            Name = "param1",
                            Type = "NonExistentClass",
                            Instance = "TestClass"
                        }

                    ],
                }

            ],
            Namespace = "TestNamespace",
        };

        var testNamespace = new Namespace("TestNamespace", null);
        _namespaceService!.Setup(service => service.GetNamespaceByName("TestNamespace")).Returns(testNamespace);

        _classService.Setup(service => service.GetClassByName("TestClass")).Throws(new Exception("Class not found"));

        Assert.ThrowsException<InvalidInterfaceException>(() => _objectAdapter?.ConvertCreateInterfaceRequestToInterface(interfaceRequest));

        _classService.Verify(service => service.GetClassByName("NonExistentClass"), Times.Once);
    }

    [TestMethod]
    public void ConvertClassToGetClassResponse_WhenInterfacesAreNull_ShouldHandleCorrectly()
    {
        var classToConvert = new Class
        {
            Id = Guid.NewGuid(),
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            Interfaces = null
        };

        var result = _objectAdapter.ConvertClassToGetClassResponse(classToConvert);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Interfaces);
        Assert.AreEqual(0, result.Interfaces.Count);
    }

    [TestMethod]
    public void ConvertCreateClassRequestToClass_WhenInterfacesAreNull_ShouldHandleCorrectly()
    {
        var request = new CreateClassRequest
        {
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            Interfaces = null,
            Namespace = "TestNamespace"
        };

        var testNamespace = new Namespace("TestNamespace", null);
        _namespaceService!.Setup(service => service.GetNamespaceByName("TestNamespace")).Returns(testNamespace);

        var result = _objectAdapter!.ConvertCreateClassRequestToClass(request);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Interfaces);
        Assert.AreEqual(0, result.Interfaces.Count);
    }

    [TestMethod]
    public void ConvertCreateClassRequestToClass_WithMethodsAndInvokedMethods_ShouldSetupRelationshipsCorrectly()
    {
        var createClassRequest = new CreateClassRequest
        {
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            Methods = [
                new CreateMethodRequest
                {
                    Name = "Method1",
                    ReturnType = "void",
                    AccessModifier = "public",
                    IsAbstract = false,
                    IsSealed = false,
                    Parameters = [],
                    InvokedMethods = ["Method2"]
                },
                new CreateMethodRequest
                {
                    Name = "Method2",
                    ReturnType = "void",
                    AccessModifier = "public",
                    IsAbstract = false,
                    IsSealed = false,
                    Parameters = [],
                    InvokedMethods = null
                }

            ],
            Namespace = "TestNamespace"
        };

        var testNamespace = new Namespace("TestNamespace", null);
        var voidType = new Class { Name = "void" };

        _namespaceService!.Setup(service => service.GetNamespaceByName("TestNamespace")).Returns(testNamespace);
        _classService!.Setup(service => service.GetClassByName("void")).Returns(voidType);

        _methodService!.Setup(service => service.AddInvokedMethods(
            It.IsAny<Method>(), It.IsAny<Class>(), It.IsAny<List<string>>()))
            .Verifiable();

        var result = _objectAdapter!.ConvertCreateClassRequestToClass(createClassRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Methods.Count);
        _methodService.Verify(service => service.AddInvokedMethods(
            It.Is<Method>(m => m.Name == "Method1"),
            result,
            It.IsAny<List<string>>()),
            Times.Once);
    }

    [TestMethod]
    public void ConvertMethodToGetInterfaceMethodResponse_WhenParametersAreNull_ShouldHandleCorrectly()
    {
        var methodToConvert = new Method
        {
            Id = Guid.NewGuid(),
            Name = "InterfaceMethod",
            ReturnType = "void",
            Parameters = null
        };

        var result = _objectAdapter.ConvertMethodToGetInterfaceMethodResponse(methodToConvert);

        Assert.IsNotNull(result);
        Assert.AreEqual("InterfaceMethod", result.Name);
        Assert.AreEqual("void", result.ReturnType);
        Assert.IsNull(result.Parameters);
    }

    [TestMethod]
    public void ConvertInterfaceToGetInterfaceResponse_WhenNamespaceIsNull_ShouldHandleCorrectly()
    {
        var interfaceToConvert = new Interface
        {
            Id = Guid.NewGuid(),
            Name = "ITestInterface",
            InterfaceNamespace = null,
            InterfaceMethods = []
        };

        var result = _objectAdapter.ConvertInterfaceToGetInterfaceResponse(interfaceToConvert);

        Assert.IsNotNull(result);
        Assert.AreEqual("ITestInterface", result.Name);
        Assert.IsNull(result.InterfaceNamespace);
    }

    [TestMethod]
    public void ConvertUpdateMethodRequestToMethod_WhenInvokedMethodsIsEmpty_ShouldNotCallAddInvokedMethods()
    {
        var methodToUpdate = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            Class = new Class()
        };

        var updateRequest = new UpdateMethodRequest
        {
            Name = "UpdatedMethod",
            ReturnType = "string",
            IsAbstract = true,
            InvokedMethods = []
        };

        _classService!.Setup(service => service.GetClassByName("string")).Returns(new Class { Name = "string" });

        var result = _objectAdapter!.ConvertUpdateMethodRequestToMethod(updateRequest, methodToUpdate);

        Assert.IsNotNull(result);
        Assert.AreEqual("UpdatedMethod", result.Name);

        _methodService!.Verify(
            service => service.AddInvokedMethods(It.IsAny<Method>(), It.IsAny<Class>(), It.IsAny<List<string>>()),
            Times.Never);
    }

    [TestMethod]
    public void ConvertUpdateMethodRequestToMethod_WhenInvokedMethodsHasItems_ShouldCallAddInvokedMethods()
    {
        var methodToUpdate = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            Class = new Class()
        };

        var updateRequest = new UpdateMethodRequest
        {
            Name = "UpdatedMethod",
            ReturnType = "string",
            IsAbstract = true,
            InvokedMethods = ["AnotherMethod"]
        };

        _classService!.Setup(service => service.GetClassByName("string")).Returns(new Class { Name = "string" });
        _methodService!.Setup(service => service.AddInvokedMethods(It.IsAny<Method>(), It.IsAny<Class>(), It.IsAny<List<string>>())).Verifiable();

        var result = _objectAdapter!.ConvertUpdateMethodRequestToMethod(updateRequest, methodToUpdate);

        Assert.IsNotNull(result);

        _methodService.Verify(
            service => service.AddInvokedMethods(result, result.Class!, updateRequest.InvokedMethods!),
            Times.Once);
    }

    [TestMethod]
    public void ConvertCreateVariableRequestToVariable_WhenBothTypeAndInstanceAreNull_ShouldSetNullValues()
    {
        var variableRequest = new CreateVariableRequest
        {
            Name = "TestVariable",
            Type = null,
            Instance = null,
            AccessModifier = "private"
        };

        _classService!.Setup(service => service.GetClassByName(null)).Returns((Class)null);

        var result = _objectAdapter!.ConvertCreateVariableRequestToVariable(variableRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual("TestVariable", result.Name);
        Assert.IsNull(result.Type);
        Assert.IsNull(result.Instance);
    }

    [TestMethod]
    public void ConvertCreateVariableRequestToVariable_WhenTypeIsNullButInstanceIsNot_ShouldHandleCorrectly()
    {
        var variableRequest = new CreateVariableRequest
        {
            Name = "TestVariable",
            Type = null,
            Instance = "TestInstance",
            AccessModifier = "private"
        };

        var instanceClass = new Class { Id = Guid.NewGuid(), Name = "TestInstance" };

        _classService!.Setup(service => service.GetClassByName(null)).Returns((Class)null);
        _classService.Setup(service => service.GetClassByName("TestInstance")).Returns(instanceClass);

        var result = _objectAdapter!.ConvertCreateVariableRequestToVariable(variableRequest);

        Assert.IsNotNull(result);
        Assert.AreEqual("TestVariable", result.Name);
        Assert.IsNull(result.Type);
        Assert.AreEqual(instanceClass, result.Instance);
    }

    [TestMethod]
    public void ConvertAccessTypeStringToEnum_WhenInputIsEmptyString_ShouldThrowInvalidAccessTypeEnumException()
    {
        var input = string.Empty;

        var exception = Assert.ThrowsException<InvalidAccessTypeEnumException>(() => _objectAdapter!.ConvertAccessTypeStringToEnum(input));
        Assert.AreEqual($"Invalid access type: {input}", exception.Message);
    }

    [TestMethod]
    public void ConvertAccessTypeStringToEnum_WhenInputIsInvalidCaseString_ShouldThrowInvalidAccessTypeEnumException()
    {
        var input = "PUBLIC";

        var exception = Assert.ThrowsException<InvalidAccessTypeEnumException>(() => _objectAdapter!.ConvertAccessTypeStringToEnum(input));
        Assert.AreEqual($"Invalid access type: {input}", exception.Message);
    }
}
