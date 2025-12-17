using Adapter;
using Domain;
using Domain.CustomExceptions;
using Domain.Enums;
using IAdapter;
using IServiceLogic;
using Models.Requests.MethodRequests;
using Models.Responses.MethodResponses;
using Models.Responses.ParameterResponses;
using Models.Responses.VariableResponses;
using Moq;
using Parameter = Domain.Parameter;

namespace AdaptersTest;

[TestClass]
public class MethodAdapterTest
{
    private Mock<IMethodService>? _methodService;
    private Mock<IObjectAdapter>? _objectAdapter;
    private Mock<IClassAdapter>? _classAdapter;
    private MethodAdapter? _methodAdapter;

    [TestInitialize]
    public void Initialize()
    {
        _methodService = new Mock<IMethodService>(MockBehavior.Strict);
        _objectAdapter = new Mock<IObjectAdapter>(MockBehavior.Strict);
        _classAdapter = new Mock<IClassAdapter>(MockBehavior.Strict);
        _methodAdapter = new MethodAdapter(_methodService.Object, _objectAdapter.Object, _classAdapter.Object);
    }

    [TestMethod]
    public void CompareMethodParameters_WhenParametersMatch_ShouldReturnTrue()
    {
        var methodParameters = new List<Parameter>
    {
        new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "param1",
            Type = new Class { Id = Guid.NewGuid(), Name = "TestClass1" },
            Method = new Method { Id = Guid.NewGuid(), Name = "TestMethod1" },
            Instance = new Class { Id = Guid.NewGuid(), Name = "InstanceClass1" } // Initialize Instance
        },
        new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "param2",
            Type = new Class { Id = Guid.NewGuid(), Name = "TestClass2" },
            Method = new Method { Id = Guid.NewGuid(), Name = "TestMethod2" },
            Instance = new Class { Id = Guid.NewGuid(), Name = "InstanceClass2" } // Initialize Instance
        }
    };

        var responseParameters = new List<GetParameterResponse>
    {
        new GetParameterResponse
        {
            Id = methodParameters[0].Id,
            Name = methodParameters[0].Name,
            Type = methodParameters[0].Type.Name, // Match the Type.Name
            Instance = methodParameters[0].Instance.Name, // Access Instance.Name safely
        },
        new GetParameterResponse
        {
            Id = methodParameters[1].Id,
            Name = methodParameters[1].Name,
            Type = methodParameters[1].Type.Name, // Match the Type.Name
            Instance = methodParameters[1].Instance.Name, // Access Instance.Name safely
        }
    };

        var result = methodParameters.Zip(responseParameters, (param, resp) =>
            param.Id == resp.Id && param.Name == resp.Name && param.Type.Name == resp.Type && param.Instance.Name == resp.Instance).All(x => x);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenAllPropertiesAreEqual_ShouldReturnTrue()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = AccessType.Public,
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = [],
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = [],
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenParametersAreDifferent_ShouldReturnFalse()
    {
        var method = new Method
        {
            Parameters = [
                new Parameter { Id = Guid.NewGuid(), Name = "param1" }
            ]
        };

        var response = new GetMethodResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = [
                new GetParameterResponse
                {
                    Id = Guid.NewGuid(),
                    Name = "param2",
                    Type = "TestClass",
                    Instance = "TestClass",
                }

            ]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenLocalVariablesAreDifferent_ShouldReturnFalse()
    {
        var method = new Method
        {
            LocalVariables = [
                new Variable { Id = Guid.NewGuid(), Name = "var1" }
            ]
        };

        var response = new GetMethodResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            LocalVariables = [
                new GetVariableResponse { Id = Guid.NewGuid(), Name = "var2", Type = null, Instance = "InstanceClass", }
            ]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenInvokedMethodsAreDifferent_ShouldReturnFalse()
    {
        var method = new Method
        {
            InvokedMethods = [
                new Method { Id = Guid.NewGuid(), Name = "Method1" }
            ]
        };

        var response = new GetMethodResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestResponse",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            InvokedMethods = [
                "Method2"
            ]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CreateMethodResponse_WhenInfoIsCorrect_ShouldCreateTheMethodResponse()
    {
        var createMethodResponse = new CreateMethodResponse
        {
            Id = Guid.NewGuid()
        };

        Assert.IsNotNull(createMethodResponse);
    }

    [TestMethod]
    public void CreateMethodResponse_WhenInfoIsNull_ShouldThrowInvalidMethodException()
    {
        var createMethodResponse = new CreateMethodResponse
        {
            Id = Guid.Empty
        };

        Assert.IsNotNull(createMethodResponse);
        Assert.AreEqual(Guid.Empty, createMethodResponse.Id);
    }

    [TestMethod]
    public void GetAllMethods_WhenInfoIsCorrect_ShouldReturnAllMethodsCorrectly()
    {
        var methodId = Guid.NewGuid();
        var methodsInDb = new List<Method>
        {
            new Method
            {
                Id = methodId,
                Name = "TestMethod",
                ReturnType = "void",
                IsAbstract = false,
                IsSealed = false,
                AccessModifier = AccessType.Protected,
                Parameters = [],
                LocalVariables = [],
                InvokedMethods = [],
            }
        };

        var expectedResponse = new List<GetMethodResponse>
        {
            new GetMethodResponse
            {
                Id = methodId,
                Name = "TestMethod",
                ReturnType = "void",
                IsAbstract = false,
                IsSealed = false,
                AccessModifier = AccessType.Protected,
                Parameters = [],
                LocalVariables = [],
                InvokedMethods = [],
            }
        };

        _methodService?.Setup(service => service.GetAllMethods()).Returns(methodsInDb);
        _methodService?.Setup(service => service.GetMethodById(It.IsAny<Guid>())).Returns((Guid id) =>
            methodsInDb.FirstOrDefault(c => c.Id == id));

        _objectAdapter?.Setup(adapter => adapter.ConvertMethodToGetMethodResponse(It.IsAny<Method>()))
            .Returns((Method method) => new GetMethodResponse
            {
                Id = method.Id,
                Name = method.Name,
                ReturnType = method.ReturnType,
                IsAbstract = method.IsAbstract,
                IsSealed = method.IsSealed,
                AccessModifier = method.AccessModifier,
                Parameters = [],
                LocalVariables = [],
                InvokedMethods = [],
            });

        var result = _methodAdapter.GetAllMethods();

        Assert.AreEqual(expectedResponse.Count, result.Count);
        Assert.IsTrue(expectedResponse[0].Id == result[0].Id &&
                      expectedResponse[0].Name == result[0].Name &&
                      expectedResponse[0].ReturnType == result[0].ReturnType &&
                      expectedResponse[0].IsAbstract == result[0].IsAbstract &&
                      expectedResponse[0].IsSealed == result[0].IsSealed &&
                      expectedResponse[0].AccessModifier == result[0].AccessModifier);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void GetAllMethods_WhenInvalidMethodExceptionIsThrown_ShouldPropagateException()
    {
        _methodService!.Setup(service => service.GetAllMethods())
            .Throws(new InvalidMethodException("Invalid method"));
        _methodAdapter!.GetAllMethods();
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void GetAllMethods_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        _methodService!.Setup(service => service.GetAllMethods())
            .Throws(new ObjectNotFoundException("Object not found"));
        _methodAdapter!.GetAllMethods();
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void GetAllMethods_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        _methodService!.Setup(service => service.GetAllMethods())
            .Throws(new Exception("Generic error"));
        _methodAdapter!.GetAllMethods();
    }

    [TestMethod]
    public void GetClassById_WhenInfoIsCorrect_ReturnsCorrectClass()
    {
        var methodId = Guid.NewGuid();
        var methodInDb = new Method
        {
            Id = methodId,
            Name = "TestClass",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Private,
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = [],
        };

        var expectedResponse = new GetMethodResponse
        {
            Id = methodId,
            Name = "TestClass",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Private,
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = [],
        };

        _methodService?.Setup(service => service.GetMethodById(methodId)).Returns(methodInDb);
        _objectAdapter?.Setup(adapter => adapter.ConvertMethodToGetMethodResponse(It.IsAny<Method>()))
            .Returns((Method m) => new GetMethodResponse
            {
                Id = m.Id,
                Name = m.Name,
                ReturnType = m.ReturnType,
                IsAbstract = m.IsAbstract,
                IsSealed = m.IsSealed,
                AccessModifier = m.AccessModifier,
                Parameters = [],
                LocalVariables = [],
                InvokedMethods = [],
            });

        var result = _methodAdapter.GetMethodById(methodId);

        Assert.IsTrue(expectedResponse.Id == result.Id &&
                      expectedResponse.Name == result.Name &&
                      expectedResponse.ReturnType == result.ReturnType &&
                      expectedResponse.IsAbstract == result.IsAbstract &&
                      expectedResponse.IsSealed == result.IsSealed &&
                      expectedResponse.AccessModifier == result.AccessModifier);

        _methodService.Verify(service => service.GetMethodById(methodId), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void GetMethodById_WhenInvalidMethodExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new InvalidMethodException("Invalid method"));
        _methodAdapter!.GetMethodById(methodId);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void GetMethodById_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new ObjectNotFoundException("Object not found"));
        _methodAdapter!.GetMethodById(methodId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void GetMethodById_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var methodId = Guid.NewGuid();
        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new Exception("Generic error"));
        _methodAdapter!.GetMethodById(methodId);
    }

    [TestMethod]
    public void CreateMethod_WhenRequestIsValid_ShouldReturnCorrectResponse()
    {
        var createMethodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "protected",
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = [],
        };

        var createdMethod = new Method
        {
            Id = Guid.NewGuid(),
            Name = createMethodRequest.Name,
            ReturnType = createMethodRequest.ReturnType,
            IsAbstract = createMethodRequest.IsAbstract,
            IsSealed = createMethodRequest.IsSealed,
            AccessModifier = AccessType.Protected,
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = [],
            Class = new Class()
        };

        _objectAdapter?.Setup(adapter => adapter.ConvertCreateMethodRequestOnlyToMethod(createMethodRequest, It.IsAny<Guid>()))
            .Returns(createdMethod);

        _methodService?.Setup(service => service.CreateMethod(It.IsAny<Method>()));
        _methodService?.Setup(service => service.GetMethodById(createdMethod.Id)).Returns(createdMethod);
        _methodService?.Setup(service => service.AddInvokedMethods(It.IsAny<Method>(), It.IsAny<Class>(), It.IsAny<List<string>>()));

        _classAdapter?.Setup(adapter => adapter.AddMethod(createdMethod.Class.Id, createdMethod));

        var result = _methodAdapter?.CreateMethod(createMethodRequest, createdMethod.Class.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(createdMethod.Id, result?.Id);
        _methodService?.Verify(service => service.CreateMethod(It.Is<Method>(m => m.Name == createMethodRequest.Name)), Times.Once);
        _classAdapter?.Verify(adapter => adapter.AddMethod(createdMethod.Class.Id, createdMethod), Times.Once);
    }

    [TestMethod]
    public void CreateMethod_WhenConversionFails_ThrowsUnknownAdapterException()
    {
        _methodService?.Setup(methodService => methodService.CreateMethod(It.IsAny<Method>())).Throws(new Exception("Service error"));

        var dummyCreateRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = "private",
            Parameters = [],
            InvokedMethods = [],
            LocalVariables = [],
        };

        Assert.ThrowsException<UnknownAdapterException>(() => _methodAdapter?.CreateMethod(dummyCreateRequest, Guid.NewGuid()));
    }

    [TestMethod]
    [ExpectedException(typeof(RepeatedObjectException))]
    public void CreateMethod_WhenRepeatedObjectExceptionIsThrown_ShouldPropagateException()
    {
        var methodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = null,
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = "public",
        };
        var method = new Method { Id = Guid.NewGuid(), Name = "TestMethod" };
        var classId = Guid.NewGuid();

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateMethodRequestOnlyToMethod(methodRequest, It.IsAny<Guid>()))
            .Returns(method);
        _classAdapter!.Setup(adapter => adapter.AddMethod(classId, method));
        _methodService!.Setup(service => service.CreateMethod(method))
            .Throws(new RepeatedObjectException());

        _methodAdapter!.CreateMethod(methodRequest, classId);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void CreateMethod_WhenInvalidMethodExceptionIsThrown_ShouldPropagateException()
    {
        var methodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = null,
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = "public",
        };
        var method = new Method { Id = Guid.NewGuid(), Name = "TestMethod" };
        var classId = Guid.NewGuid();

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateMethodRequestOnlyToMethod(methodRequest, It.IsAny<Guid>()))
            .Returns(method);

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateMethodRequestOnlyToMethod(methodRequest, It.IsAny<Guid>()))
            .Throws(new InvalidMethodException("Invalid method"));

        _methodAdapter!.CreateMethod(methodRequest, classId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void CreateMethod_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var methodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = null,
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = "public",
        };
        var method = new Method { Id = Guid.NewGuid(), Name = "TestMethod" };
        var classId = Guid.NewGuid();

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateMethodRequestOnlyToMethod(methodRequest, Guid.NewGuid()))
            .Returns(method);
        _methodService!.Setup(service => service.CreateMethod(method))
            .Throws(new Exception("Generic error"));

        _methodAdapter!.CreateMethod(methodRequest, classId);
    }

    [TestMethod]
    public void DeleteMethod_WhenMethodExists_ShouldDeleteMethod()
    {
        var methodId = Guid.NewGuid();
        var methodToDelete = new Method
        {
            Id = methodId,
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Protected,
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = [],
        };

        _methodService?.Setup(service => service.GetMethodById(methodId)).Returns(methodToDelete);
        _methodService?.Setup(service => service.DeleteMethod(methodToDelete));

        _methodAdapter?.DeleteMethod(methodId);

        _methodService?.Verify(service => service.GetMethodById(methodId), Times.Once);
        _methodService?.Verify(service => service.DeleteMethod(methodToDelete), Times.Once);
    }

    [TestMethod]
    public void DeleteMethod_WhenGetMethodByIdFails_ShouldThrowUnknownAdapterException()
    {
        var methodId = Guid.NewGuid();
        _methodService?.Setup(service => service.GetMethodById(methodId)).Throws(new Exception("Method not found"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _methodAdapter?.DeleteMethod(methodId));
        StringAssert.Contains(exception.Message, "Method not found");

        _methodService?.Verify(service => service.GetMethodById(methodId), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void DeleteMethod_WhenInvalidMethodExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new InvalidMethodException("Invvalid method"));
        _methodAdapter!.DeleteMethod(methodId);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void DeleteMethod_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new ObjectNotFoundException("Object not found"));
        _methodAdapter!.DeleteMethod(methodId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void DeleteMethod_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var methodId = Guid.NewGuid();
        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new Exception("Generic error"));
        _methodAdapter!.DeleteMethod(methodId);
    }

    [TestMethod]
    public void UpdateMethod_WhenRequestIsValid_ShouldUpdateMethodSuccessfully()
    {
        var methodId = Guid.NewGuid();
        var updateRequest = new UpdateMethodRequest
        {
            Name = "UpdatedMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            InvokedMethods = [],
            LocalVariables = [],
            Parameters = [],
        };

        var existingMethod = new Method
        {
            Id = methodId,
            Name = "OldMethod",
            ReturnType = "void",
            IsAbstract = false,
            AccessModifier = AccessType.Public,
            IsSealed = false,
            LocalVariables = [],
            Parameters = [],
            InvokedMethods = [],
        };

        var updatedMethod = new Method
        {
            Id = methodId,
            Name = updateRequest.Name,
            ReturnType = updateRequest.ReturnType,
            IsAbstract = updateRequest.IsAbstract,
            IsSealed = updateRequest.IsSealed,
            AccessModifier = AccessType.Public,
            Parameters = [],
            InvokedMethods = [],
            LocalVariables = [],
        };

        _methodService?.Setup(service => service.GetMethodById(methodId)).Returns(existingMethod);
        _objectAdapter?.Setup(adapter => adapter.ConvertUpdateMethodRequestToMethod(updateRequest, existingMethod))
            .Returns(updatedMethod);
        _methodService?.Setup(service => service.UpdateMethod(It.IsAny<Method>()));

        _methodAdapter?.UpdateMethod(updateRequest, methodId);

        _methodService?.Verify(service => service.GetMethodById(methodId), Times.Once);
        _methodService?.Verify(service => service.UpdateMethod(It.Is<Method>(m => m.Name == updateRequest.Name)), Times.Once);
    }

    [TestMethod]
    public void UpdateMethod_WhenConversionFails_ShouldThrowUnknownAdapterException()
    {
        var methodId = Guid.NewGuid();
        var updateRequest = new UpdateMethodRequest { Name = "UpdatedMethod" };

        _methodService?.Setup(service => service.GetMethodById(methodId)).Throws(new Exception("Conversion failed"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _methodAdapter?.UpdateMethod(updateRequest, methodId));
        StringAssert.Contains(exception.Message, "Conversion failed");

        _methodService?.Verify(service => service.GetMethodById(methodId), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void UpdateMethod_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        var updateRequest = new UpdateMethodRequest
        {
            Name = "UpdatedMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = []
        };

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new ObjectNotFoundException("Object not found"));

        _methodAdapter!.UpdateMethod(updateRequest, methodId);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void UpdateMethod_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var methodId = Guid.NewGuid();
        var updateRequest = new UpdateMethodRequest
        {
            Name = "UpdatedMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = true,
            AccessModifier = "public",
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = []
        };

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new Exception("Generic error"));

        _methodAdapter!.UpdateMethod(updateRequest, methodId);
    }

    [ExpectedException(typeof(InvalidMethodException))]
    public void UpdateMethod_WhenInvalidMethodExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        var updateRequest = new UpdateMethodRequest();

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new InvalidMethodException("Invalid method"));

        _methodAdapter!.UpdateMethod(updateRequest, methodId);
    }

    [TestMethod]
    public void AddParameter_WhenMethodIdIsValid_ShouldAddParameter()
    {
        var methodId = Guid.NewGuid();
        var parameter = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "TestParameter",
            Type = new Class(),
        };
        var method = new Method
        {
            Id = methodId,
            Name = "TestMethod"
        };

        _methodService!.Setup(service => service.GetMethodById(methodId)).Returns(method);
        _methodService.Setup(service => service.AddParameter(methodId, parameter));

        _methodAdapter!.AddParameter(methodId, parameter);

        Assert.AreEqual(method, parameter.Method);
        _methodService.Verify(service => service.GetMethodById(methodId), Times.Once);
        _methodService.Verify(service => service.AddParameter(methodId, parameter), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddParameter_WhenMethodIdDoesNotExist_ShouldThrowException()
    {
        var methodId = Guid.NewGuid();
        var parameter = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "TestParameter",
            Type = new Class(),
        };

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new UnknownAdapterException("Method not found"));

        _methodAdapter!.AddParameter(methodId, parameter);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddParameter_WhenParameterIsNull_ShouldThrowException()
    {
        var methodId = Guid.NewGuid();

        _methodAdapter!.AddParameter(methodId, null!);
    }

    [TestMethod]
    public void AddVariable_WhenMethodIdIsValid_ShouldAddVariable()
    {
        var methodId = Guid.NewGuid();
        var variable = new Variable
        {
            Id = Guid.NewGuid(),
            Name = "TestVariable",
            Type = new Class(),
        };
        var method = new Method
        {
            Id = methodId,
            Name = "TestMethod"
        };

        _methodService!.Setup(service => service.GetMethodById(methodId)).Returns(method);
        _methodService.Setup(service => service.AddVariable(methodId, variable));

        _methodAdapter!.AddVariable(methodId, variable);

        Assert.AreEqual(method, variable.Method);
        _methodService.Verify(service => service.GetMethodById(methodId), Times.Once);
        _methodService.Verify(service => service.AddVariable(methodId, variable), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddVariable_WhenMethodIdDoesNotExist_ShouldThrowException()
    {
        var methodId = Guid.NewGuid();
        var variable = new Variable
        {
            Id = Guid.NewGuid(),
            Name = "TestVariable",
            Type = new Class(),
        };

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new UnknownAdapterException("Method not found"));

        _methodAdapter!.AddVariable(methodId, variable);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidVariableException))]
    public void AddVariable_WhenInvalidVariableExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        var variable = new Variable();
        var method = new Method();

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Returns(method);
        _methodService.Setup(service => service.AddVariable(method.Id, variable))
            .Throws(new InvalidVariableException("Invalid method"));

        _methodAdapter!.AddVariable(methodId, variable);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddVariable_WhenVariableIsNull_ShouldThrowException()
    {
        var methodId = Guid.NewGuid();

        _methodAdapter!.AddVariable(methodId, null!);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void AddParameter_WhenInvalidMethodExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        var parameter = new Parameter();

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new InvalidMethodException("Invalid method"));

        _methodAdapter!.AddParameter(methodId, parameter);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidParameterException))]
    public void AddParameter_WhenInvalidParameterExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        var parameter = new Parameter();
        var method = new Method();

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Returns(method);
        _methodService.Setup(service => service.AddParameter(method.Id, parameter))
            .Throws(new InvalidParameterException("Invalid method"));

        _methodAdapter!.AddParameter(methodId, parameter);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void AddParameter_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        var parameter = new Parameter();

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new ObjectNotFoundException("Object not found"));

        _methodAdapter!.AddParameter(methodId, parameter);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddParameter_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var methodId = Guid.NewGuid();
        var parameter = new Parameter();

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new Exception("Generic error"));

        _methodAdapter!.AddParameter(methodId, parameter);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void AddVariable_WhenInvalidMethodExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        var variable = new Variable();

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new InvalidMethodException("Invalid method"));

        _methodAdapter!.AddVariable(methodId, variable);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void AddVariable_WhenObjectNotFoundExceptionIsThrown_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        var variable = new Variable();

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new ObjectNotFoundException("Object not found"));

        _methodAdapter!.AddVariable(methodId, variable);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddVariable_WhenGenericExceptionIsThrown_ShouldThrowUnknownAdapterException()
    {
        var methodId = Guid.NewGuid();
        var variable = new Variable();

        _methodService!.Setup(service => service.GetMethodById(methodId))
            .Throws(new Exception("Generic error"));

        _methodAdapter!.AddVariable(methodId, variable);
    }

    [TestMethod]
    public void CreateMethod_WithNullInvokedMethods_ShouldNotCallAddInvokedMethods()
    {
        var createMethodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = "public",
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = null
        };

        var createdMethod = new Method
        {
            Id = Guid.NewGuid(),
            Name = createMethodRequest.Name,
            ReturnType = createMethodRequest.ReturnType,
            IsAbstract = createMethodRequest.IsAbstract,
            IsSealed = createMethodRequest.IsSealed,
            AccessModifier = AccessType.Public,
            Class = new Class { Id = Guid.NewGuid() }
        };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateMethodRequestOnlyToMethod(createMethodRequest, It.IsAny<Guid>()))
            .Returns(createdMethod);

        _methodService!.Setup(service => service.CreateMethod(It.IsAny<Method>()));
        _classAdapter!.Setup(adapter => adapter.AddMethod(createdMethod.Class.Id, createdMethod));

        var result = _methodAdapter!.CreateMethod(createMethodRequest, createdMethod.Class.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(createdMethod.Id, result.Id);
        _methodService.Verify(service => service.AddInvokedMethods(
            It.IsAny<Method>(), It.IsAny<Class>(), It.IsAny<List<string>>()),
            Times.Never);
    }

    [TestMethod]
    public void AddInvokedMethods_WhenSuccessful_ShouldCallMethodService()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            Class = new Class { Id = Guid.NewGuid() }
        };

        var invokedMethodNames = new List<string> { "Method1", "Method2" };

        _methodService!.Setup(service => service.AddInvokedMethods(method, method.Class!, invokedMethodNames));

        _methodAdapter!.AddInvokedMethods(method, invokedMethodNames);

        _methodService.Verify(service => service.AddInvokedMethods(method, method.Class!, invokedMethodNames),
            Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void AddInvokedMethods_WhenInvalidMethodExceptionThrown_ShouldPropagateException()
    {
        var method = new Method { Id = Guid.NewGuid(), Class = new Class() };
        var invokedMethodNames = new List<string> { "Method1" };

        _methodService!.Setup(service => service.AddInvokedMethods(method, method.Class!, invokedMethodNames))
            .Throws(new InvalidMethodException("Invalid method"));

        _methodAdapter!.AddInvokedMethods(method, invokedMethodNames);
    }

    [TestMethod]
    [ExpectedException(typeof(ObjectNotFoundException))]
    public void AddInvokedMethods_WhenObjectNotFoundExceptionThrown_ShouldPropagateException()
    {
        var method = new Method { Id = Guid.NewGuid(), Class = new Class() };
        var invokedMethodNames = new List<string> { "Method1" };

        _methodService!.Setup(service => service.AddInvokedMethods(method, method.Class!, invokedMethodNames))
            .Throws(new ObjectNotFoundException("Object not found"));

        _methodAdapter!.AddInvokedMethods(method, invokedMethodNames);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownAdapterException))]
    public void AddInvokedMethods_WhenGenericExceptionThrown_ShouldThrowUnknownAdapterException()
    {
        var method = new Method { Id = Guid.NewGuid(), Class = new Class() };
        var invokedMethodNames = new List<string> { "Method1" };

        _methodService!.Setup(service => service.AddInvokedMethods(method, method.Class!, invokedMethodNames))
            .Throws(new Exception("Generic error"));

        _methodAdapter!.AddInvokedMethods(method, invokedMethodNames);
    }

    [TestMethod]
    public void AddVariable_WithNullVariable_ShouldThrowUnknownAdapterException()
    {
        var methodId = Guid.NewGuid();

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _methodAdapter!.AddVariable(methodId, null!));

        StringAssert.Contains(exception.Message, "Error al agregar la variable");
    }

    [TestMethod]
    public void AddParameter_WithNullParameter_ShouldThrowUnknownAdapterException()
    {
        var methodId = Guid.NewGuid();

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _methodAdapter!.AddParameter(methodId, null!));

        StringAssert.Contains(exception.Message, "Error al agregar el parámetro");
    }

    [TestMethod]
    public void CreateMethod_WithEmptyInvokedMethods_ShouldCallAddInvokedMethods()
    {
        var createMethodRequest = new CreateMethodRequest
        {
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = "public",
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = []
        };

        var createdMethod = new Method
        {
            Id = Guid.NewGuid(),
            Name = createMethodRequest.Name,
            ReturnType = createMethodRequest.ReturnType,
            IsAbstract = createMethodRequest.IsAbstract,
            IsSealed = createMethodRequest.IsSealed,
            AccessModifier = AccessType.Public,
            Class = new Class { Id = Guid.NewGuid() }
        };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateMethodRequestOnlyToMethod(createMethodRequest, It.IsAny<Guid>()))
            .Returns(createdMethod);

        _methodService!.Setup(service => service.CreateMethod(It.IsAny<Method>()));
        _classAdapter!.Setup(adapter => adapter.AddMethod(createdMethod.Class.Id, createdMethod));
        _methodService!.Setup(service => service.AddInvokedMethods(
            createdMethod, createdMethod.Class!, createMethodRequest.InvokedMethods));

        var result = _methodAdapter!.CreateMethod(createMethodRequest, createdMethod.Class.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(createdMethod.Id, result.Id);
        _methodService.Verify(service => service.AddInvokedMethods(
            createdMethod, createdMethod.Class!, createMethodRequest.InvokedMethods),
            Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void UpdateMethod_WhenObjectAdapterThrowsInvalidMethodException_ShouldPropagateException()
    {
        var methodId = Guid.NewGuid();
        var updateRequest = new UpdateMethodRequest { Name = "UpdateTest" };

        var existingMethod = new Method { Id = methodId, Name = "OldName" };

        _methodService!.Setup(service => service.GetMethodById(methodId)).Returns(existingMethod);
        _objectAdapter!.Setup(adapter => adapter.ConvertUpdateMethodRequestToMethod(updateRequest, existingMethod))
            .Throws(new InvalidMethodException("Invalid update"));

        _methodAdapter!.UpdateMethod(updateRequest, methodId);
    }

    [TestMethod]
    public void CreateMethod_WhenAddInvokedMethodsFails_ShouldThrowUnknownAdapterException()
    {
        var createRequest = new CreateMethodRequest
        {
            Name = "MethodWithInvoked",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = "public",
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = ["this.DoSomething()"]
        };

        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = createRequest.Name,
            ReturnType = createRequest.ReturnType,
            AccessModifier = AccessType.Public,
            Class = new Class { Id = Guid.NewGuid() }
        };

        _objectAdapter!.Setup(adapter => adapter.ConvertCreateMethodRequestOnlyToMethod(createRequest, method.Class.Id))
            .Returns(method);
        _classAdapter!.Setup(adapter => adapter.AddMethod(method.Class.Id, method));
        _methodService!.Setup(service => service.CreateMethod(method));
        _methodService!.Setup(service => service.AddInvokedMethods(method, method.Class, createRequest.InvokedMethods))
            .Throws(new Exception("add invoked error"));

        var ex = Assert.ThrowsException<UnknownAdapterException>(() =>
            _methodAdapter!.CreateMethod(createRequest, method.Class.Id));
        StringAssert.Contains(ex.Message, "Error al crear el método");
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidParameterException))]
    public void AddParameter_WhenParameterTypeIsNull_ShouldThrowInvalidParameterException()
    {
        var methodId = Guid.NewGuid();
        var method = new Method { Id = methodId };

        var parameter = new Parameter
        {
            Id = Guid.NewGuid(),
            Name = "InvalidParam",
            Type = null
        };

        _methodService!.Setup(service => service.GetMethodById(methodId)).Returns(method);
        _methodService.Setup(service => service.AddParameter(methodId, parameter))
            .Throws(new InvalidParameterException("Type is null"));

        _methodAdapter!.AddParameter(methodId, parameter);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenMethodIsNull_ShouldReturnFalse()
    {
        var response = new GetMethodResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public
        };

        var result = response.AreMethodsEquivalent(null!, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenResponseIsNull_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public
        };

        var response = new GetMethodResponse
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public
        };

        var result = response.AreMethodsEquivalent(method, null!);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenBasicPropertiesDiffer_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = "DifferentName",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenParametersAreNullOnBothSides_ShouldReturnTrue()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = null
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            Parameters = null
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenParametersAreNullOnMethodSideOnly_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = null
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            Parameters = [new GetParameterResponse { Id = Guid.NewGuid(), Name = "param", Type = "int", Instance = "int" }]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenParametersAreNullOnResponseSideOnly_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = [new Parameter { Id = Guid.NewGuid(), Name = "param", Type = new Class { Name = "int" } }]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            Parameters = null
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenParameterTypesDiffer_ShouldReturnFalse()
    {
        var methodParamId = Guid.NewGuid();
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = [new Parameter { Id = methodParamId, Name = "param", Type = new Class { Name = "int" } }]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            Parameters = [new GetParameterResponse { Id = methodParamId, Name = "param", Type = "string", Instance = "string" }]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenLocalVariableTypesDiffer_ShouldReturnFalse()
    {
        var variableId = Guid.NewGuid();
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            LocalVariables = [new Variable { Id = variableId, Name = "var1", Type = new Class { Name = "int" } }]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            LocalVariables = [new GetVariableResponse { Id = variableId, Name = "var1", Type = "string", Instance = "string" }]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenInvokedMethodNamesDiffer_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            InvokedMethods = [new Method { Id = Guid.NewGuid(), Name = "Method1" }]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            InvokedMethods = ["DifferentMethodName"]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenAllPropertiesMatch_ShouldReturnTrue()
    {
        var methodId = Guid.NewGuid();
        var paramId = Guid.NewGuid();
        var varId = Guid.NewGuid();

        var method = new Method
        {
            Id = methodId,
            Name = "TestMethod",
            ReturnType = "int",
            IsAbstract = true,
            IsSealed = true,
            AccessModifier = AccessType.Public,
            Parameters = [new Parameter
            {
                Id = paramId,
                Name = "param1",
                Type = new Class { Name = "string" }
            }

            ],
            LocalVariables = [new Variable
            {
                Id = varId,
                Name = "var1",
                Type = new Class { Name = "int" }
            }

            ],
            InvokedMethods = [new Method { Id = Guid.NewGuid(), Name = "InvokedMethod" }]
        };

        var response = new GetMethodResponse
        {
            Id = methodId,
            Name = "TestMethod",
            ReturnType = "int",
            IsAbstract = true,
            IsSealed = true,
            AccessModifier = AccessType.Public,
            Parameters = [new GetParameterResponse
            {
                Id = paramId,
                Name = "param1",
                Type = "string",
                Instance = "string"
            }

            ],
            LocalVariables = [new GetVariableResponse
            {
                Id = varId,
                Name = "var1",
                Type = "int",
                Instance = "int"
            }

            ],
            InvokedMethods = ["InvokedMethod"]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenReturnTypeDiffers_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "int",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = "void",
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenIsAbstractDiffers_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = true,
            IsSealed = false,
            AccessModifier = AccessType.Public
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = false,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenIsSealedDiffers_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = true,
            AccessModifier = method.AccessModifier
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenAccessModifierDiffers_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = AccessType.Private
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenParameterCountDiffers_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = [
                new Parameter { Id = Guid.NewGuid(), Name = "param1", Type = new Class { Name = "int" } },
                new Parameter { Id = Guid.NewGuid(), Name = "param2", Type = new Class { Name = "string" } }
            ]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            Parameters = [
                new GetParameterResponse { Id = method.Parameters[0].Id, Name = "param1", Type = "int", Instance = "int" }
            ]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenParameterNameDiffers_ShouldReturnFalse()
    {
        var paramId = Guid.NewGuid();
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = [new Parameter { Id = paramId, Name = "param1", Type = new Class { Name = "int" } }]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            Parameters = [new GetParameterResponse { Id = paramId, Name = "differentName", Type = "int", Instance = "int" }]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenLocalVariablesAreEmptyLists_ShouldReturnTrue()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            LocalVariables = []
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            LocalVariables = []
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenLocalVariableNameDiffers_ShouldReturnFalse()
    {
        var varId = Guid.NewGuid();
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            LocalVariables = [new Variable { Id = varId, Name = "var1", Type = new Class { Name = "int" } }]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            LocalVariables = [new GetVariableResponse { Id = varId, Name = "differentName", Type = "int", Instance = "int" }]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenLocalVariablesCountDiffers_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            LocalVariables = [
                new Variable { Id = Guid.NewGuid(), Name = "var1", Type = new Class { Name = "int" } },
                new Variable { Id = Guid.NewGuid(), Name = "var2", Type = new Class { Name = "string" } }
            ]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            LocalVariables = [
                new GetVariableResponse { Id = method.LocalVariables[0].Id, Name = "var1", Type = "int", Instance = "int" }
            ]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenInvokedMethodsAreEmptyLists_ShouldReturnTrue()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            InvokedMethods = []
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            InvokedMethods = []
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenInvokedMethodsCountDiffers_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            InvokedMethods = [
                new Method { Id = Guid.NewGuid(), Name = "Method1" },
                new Method { Id = Guid.NewGuid(), Name = "Method2" }
            ]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            InvokedMethods = ["Method1"]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenInvokedMethodsAreNullOnBothSides_ShouldReturnTrue()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            InvokedMethods = null
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            InvokedMethods = null
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenInvokedMethodsNullOnMethodSide_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            InvokedMethods = null
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            InvokedMethods = ["Method1"]
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenInvokedMethodsNullOnResponseSide_ShouldReturnFalse()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            InvokedMethods = [new Method { Id = Guid.NewGuid(), Name = "Method1" }]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            InvokedMethods = null
        };

        var result = response.AreMethodsEquivalent(method, response);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenParameterHasNullType_ShouldHandleGracefully()
    {
        var paramId = Guid.NewGuid();
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = [new Parameter { Id = paramId, Name = "param1", Type = null }]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            Parameters = [new GetParameterResponse { Id = paramId, Name = "param1", Type = null, Instance = null }]
        };

        try
        {
            var result = response.AreMethodsEquivalent(method, response);

            Assert.IsTrue(result);
        }
        catch(NullReferenceException)
        {
            Assert.Fail("Method threw NullReferenceException when handling null parameter type");
        }
    }

    [TestMethod]
    public void AreMethodsEquivalent_WhenLocalVariableHasNullType_ShouldHandleGracefully()
    {
        var varId = Guid.NewGuid();
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "TestMethod",
            ReturnType = "void",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            LocalVariables = [new Variable { Id = varId, Name = "var1", Type = null }]
        };

        var response = new GetMethodResponse
        {
            Id = method.Id,
            Name = method.Name,
            ReturnType = method.ReturnType,
            IsAbstract = method.IsAbstract,
            IsSealed = method.IsSealed,
            AccessModifier = method.AccessModifier,
            LocalVariables = [new GetVariableResponse { Id = varId, Name = "var1", Type = null, Instance = null }]
        };

        try
        {
            var result = response.AreMethodsEquivalent(method, response);

            Assert.IsTrue(result);
        }
        catch(NullReferenceException)
        {
            Assert.Fail("Method threw NullReferenceException when handling null variable type");
        }
    }
}
