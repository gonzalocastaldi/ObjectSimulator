using System.Reflection;
using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;
using Moq;
using ServiceLogic;

namespace ServicesTest;

[TestClass]
public class MethodExecutionServiceTest
{
    private MethodExecutionService? _methodExecutionService;
    private Mock<IClassRepository>? _classRepository;
    private Mock<IMethodService>? _methodService;
    private Mock<IClassService>? _classService;
    private Mock<IAttributeService>? _attributeService;
    private Mock<IParameterService>? _parameterService;
    private Mock<IVariableService>? _variableService;

    [TestInitialize]
    public void Initialize()
    {
        _classRepository = new Mock<IClassRepository>(MockBehavior.Strict);
        _attributeService = new Mock<IAttributeService>(MockBehavior.Strict);
        _methodService = new Mock<IMethodService>(MockBehavior.Strict);
        _parameterService = new Mock<IParameterService>(MockBehavior.Strict);
        _variableService = new Mock<IVariableService>(MockBehavior.Strict);
        _classService = new Mock<IClassService>(MockBehavior.Strict);
        _methodExecutionService = new MethodExecutionService(_classService.Object, _methodService.Object);
    }

    [TestMethod]
    public void CreateMethodExecution_WhenInfoIsCorrect_ShouldReturnExecutionResponse()
    {
        var referenceType = "ClassA";
        var objectToCreateType = "ClassB";
        var referenceMethodToExecute = "MethodA(param1:Type1, param2:Type2)";

        var type1 = new Class { Id = Guid.NewGuid(), Name = "Type1" };
        var type2 = new Class { Id = Guid.NewGuid(), Name = "Type2" };

        var methodA = new Method
        {
            Id = Guid.NewGuid(),
            Name = "MethodA",
            Parameters =
            [
                new Parameter { Name = "param1", Type = type1 },
                new Parameter { Name = "param2", Type = type2 }
            ]
        };

        var classA = new Class { Name = referenceType, Methods = [methodA] };

        var classB = new Class { Name = objectToCreateType, Methods = [methodA] };

        _classService.Setup(cs => cs.GetClassByName(referenceType)).Returns(classA);
        _classService.Setup(cs => cs.GetClassByName(objectToCreateType)).Returns(classB);
        _classService.Setup(cs => cs.GetClassByName("Type1")).Returns(type1);
        _classService.Setup(cs => cs.GetClassByName("Type2")).Returns(type2);
        _methodService.Setup(ms => ms.GetMethodById(methodA.Id)).Returns(methodA);

        // Act
        var result =
            _methodExecutionService.CreateMethodExecution(referenceType, objectToCreateType, referenceMethodToExecute);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual($"ClassA.MethodA(Type1, Type2) -> ClassB.MethodA(Type1, Type2)", result.Response.Trim());
    }

    [TestMethod]
    public void CreateMethodExecution_WhenReferenceTypeClassIsNull_ShouldThrowUnknownServiceException()
    {
        // Arrange
        var referenceType = "NotExistingClass";
        var objectToCreateType = "ClassB";
        var referenceMethodToExecute = "MethodA(param1:Type1, param2:Type2)";

        _classService.Setup(cs => cs.GetClassByName(referenceType)).Returns((Class?)null);

        var classB = new Class { Name = objectToCreateType, Methods = [] };

        var type1 = new Class { Id = Guid.NewGuid(), Name = "Type1" };
        var type2 = new Class { Id = Guid.NewGuid(), Name = "Type2" };

        _classService.Setup(cs => cs.GetClassByName(objectToCreateType)).Returns(classB);
        _classService.Setup(cs => cs.GetClassByName("Type1")).Returns(type1);
        _classService.Setup(cs => cs.GetClassByName("Type2")).Returns(type2);

        var methodA = new Method
        {
            Name = "MethodA",
            Parameters =
            [
                new Parameter { Name = "param1", Type = type1 },
                new Parameter { Name = "param2", Type = type2 }
            ]
        };
        _methodService.Setup(m => m.GetAllMethods()).Returns([methodA]);

        // Act & Assert
        Assert.ThrowsException<UnknownServiceException>(() =>
            _methodExecutionService.CreateMethodExecution(referenceType, objectToCreateType, referenceMethodToExecute));
    }

    [TestMethod]
    public void CreateMethodExecution_ValidInput_ShouldReturnExecutionResponse()
    {
        var referenceType = "ClassA";
        var objectToCreateType = "ClassB";
        var referenceMethodToExecute = "MethodA(param1:Type1, param2:Type2)";

        var referenceClass = new Class
        {
            Name = referenceType,
            Methods = [new Method { Name = "MethodA" }]
        };

        var objectClass = new Class
        {
            Name = objectToCreateType,
            Methods = [new Method { Name = "MethodA" }]
        };

        var type1 = new Class { Name = "Type1" };
        var type2 = new Class { Name = "Type2" };

        var method = new Method
        {
            Name = "MethodA",
            Parameters =
        [
            new Parameter { Name = "param1", Type = type1 },
            new Parameter { Name = "param2", Type = type2 }
        ]
        };

        _classService.Setup(cs => cs.GetClassByName(referenceType)).Returns(referenceClass);
        _classService.Setup(cs => cs.GetClassByName(objectToCreateType)).Returns(objectClass);
        _classService.Setup(cs => cs.GetClassByName("Type1")).Returns(type1);
        _classService.Setup(cs => cs.GetClassByName("Type2")).Returns(type2);
        _methodService.Setup(ms => ms.GetMethodById(It.IsAny<Guid>())).Returns(method);

        var result =
            _methodExecutionService.CreateMethodExecution(referenceType, objectToCreateType, referenceMethodToExecute);

        Console.WriteLine($"Actual Response: {result.Response}");

        Assert.IsNotNull(result);
        Assert.AreEqual($"ClassA.MethodA(Type1, Type2) -> ClassB.MethodA(Type1, Type2)", result.Response.Trim());
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownServiceException))]
    public void CreateMethodExecution_InvalidClass_ShouldThrowException()
    {
        var referenceType = "InvalidClass";
        var objectToCreateType = "ClassB";
        var referenceMethodToExecute = "MethodA(param1:Type1, param2:Type2)";

        _classService.Setup(cs => cs.GetClassByName(referenceType)).Returns((Class)null);
        _classService.Setup(cs => cs.GetClassByName(objectToCreateType)).Returns(new Class
        {
            Name = objectToCreateType,
            Methods = []
        });

        // Act
        _methodExecutionService.CreateMethodExecution(referenceType, objectToCreateType, referenceMethodToExecute);
    }

    [TestMethod]
    public void GetReferenceMethodToExecuteMethod_ValidInput_ShouldReturnMethod()
    {
        // Arrange
        var methodName = "MethodA";
        var objectClass = new Class
        {
            Name = "ClassB",
            Methods = [new Method { Name = methodName, Id = Guid.NewGuid() }]
        };

        var method = new Method
        {
            Name = methodName,
            Parameters =
            [
                new Parameter { Name = "param1", Type = new Class { Name = "Type1" } }
            ]
        };

        _methodService.Setup(ms => ms.GetMethodById(It.IsAny<Guid>())).Returns(method);

        // Act
        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetReferenceMethodToExecuteMethod", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (Method)privateMethod.Invoke(_methodExecutionService,
            ["MethodA(param1:Type1)", objectClass]);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(methodName, result.Name);
    }

    [TestMethod]
    public void GetReferenceMethodToExecuteMethod_MethodInParentClass_ShouldReturnMethod()
    {
        var methodName = "MethodA";
        var parentClass = new Class
        {
            Name = "ParentClass",
            Methods = [new Method { Name = methodName, Id = Guid.NewGuid() }]
        };

        var objectClass = new Class
        {
            Name = "ClassB",
            ParentClass = parentClass,
            Methods = []
        };

        var method = new Method { Name = methodName };
        _methodService.Setup(ms => ms.GetMethodById(It.IsAny<Guid>())).Returns(method);

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetReferenceMethodToExecuteMethod", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (Method)privateMethod.Invoke(_methodExecutionService, ["MethodA()", objectClass]);

        Assert.IsNotNull(result);
        Assert.AreEqual(methodName, result.Name);
    }

    [TestMethod]
    public void GetReferenceMethodToExecuteMethod_MethodNotFound_ShouldThrowException()
    {
        var objectClass = new Class
        {
            Name = "ClassB",
            ParentClass = new Class { Name = "Parent", Methods = [] },
            Methods = []
        };

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetReferenceMethodToExecuteMethod", BindingFlags.NonPublic | BindingFlags.Instance);

        try
        {
            privateMethod.Invoke(_methodExecutionService, ["MethodA()", objectClass]);
            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodExecutionException));
            Assert.AreEqual(" El metodo no existe en la clase especificada ni en su clase padre .", ex.InnerException.Message);
        }
    }

    [TestMethod]
    public void GetMethodFromInvokedMethods_MethodExists_ShouldReturnMethod()
    {
        var methodName = "TestMethod";
        var invokedMethods = new List<Method>
        {
            new Method { Name = "OtherMethod" },
            new Method { Name = methodName },
            new Method { Name = "AnotherMethod" }
        };

        var result = _methodExecutionService.GetType()
            .GetMethod("GetMethodFromInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [methodName, invokedMethods]);

        Assert.IsNotNull(result);
        Assert.AreEqual(methodName, ((Method)result).Name);
    }

    [TestMethod]
    public void GetMethodFromInvokedMethods_MethodDoesNotExist_ShouldThrowException()
    {
        var methodName = "NonExistentMethod";
        var invokedMethods = new List<Method>
    {
        new Method { Name = "OtherMethod" }, new Method { Name = "AnotherMethod" }
    };

        try
        {
            _methodExecutionService.GetType()
                .GetMethod("GetMethodFromInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [methodName, invokedMethods]);

            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodExecutionException));
            Assert.AreEqual("The method does not exist.", ex.InnerException.Message);
        }
    }

    [TestMethod]
    public void GetMethodFromInvokedMethods_EmptyMethodList_ShouldThrowException()
    {
        var methodName = "TestMethod";
        var invokedMethods = new List<Method>();

        try
        {
            _methodExecutionService.GetType()
                .GetMethod("GetMethodFromInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [methodName, invokedMethods]);

            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodExecutionException));
            Assert.AreEqual("The method does not exist.", ex.InnerException.Message);
        }
    }

    [TestMethod]
    public void GetMethodFromInvokedMethods_NullMethodList_ShouldThrowException()
    {
        // Arrange
        var methodName = "TestMethod";
        List<Method> invokedMethods = null;

        // Act & Assert
        try
        {
            _methodExecutionService.GetType()
                .GetMethod("GetMethodFromInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [methodName, invokedMethods]);

            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            // Assert that the inner exception is of the expected type
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodExecutionException));
            Assert.AreEqual("The invoked methods list is null.", ex.InnerException.Message);
        }
    }

    [TestMethod]
    public void GetMethodFromInvokedMethods_NullMethodName_ShouldThrowException()
    {
        string methodName = null;
        var invokedMethods = new List<Method>
    {
        new Method { Name = "OtherMethod" }, new Method { Name = "AnotherMethod" }
    };

        try
        {
            _methodExecutionService.GetType()
                .GetMethod("GetMethodFromInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [methodName, invokedMethods]);

            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodExecutionException));
            Assert.AreEqual("The method does not exist.", ex.InnerException.Message);
        }
    }

    [TestMethod]
    public void GetMethodFromInvokedMethods_EmptyMethodName_ShouldThrowException()
    {
        // Arrange
        var methodName = string.Empty;
        var invokedMethods = new List<Method>
    {
        new Method { Name = "OtherMethod" }, new Method { Name = "AnotherMethod" }
    };

        // Act & Assert
        try
        {
            _methodExecutionService.GetType()
                .GetMethod("GetMethodFromInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [methodName, invokedMethods]);

            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            // Assert that the inner exception is of the expected type
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodExecutionException));
            Assert.AreEqual("The method does not exist.", ex.InnerException.Message);
        }
    }

    [TestMethod]
    public void CheckIfMethodInvokedItself_MethodInvokesItself_ShouldReturnTrue()
    {
        // Arrange
        var method = new Method
        {
            Name = "TestMethod",
            InvokedMethodsString = ["this.TestMethod()"]
        };

        // Act
        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("CheckIfMethodInvokedItself", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (bool)privateMethod.Invoke(_methodExecutionService, [method]);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void CheckIfMethodInvokedItself_MethodDoesNotInvokeItself_ShouldReturnFalse()
    {
        // Arrange
        var method = new Method
        {
            Name = "TestMethod",
            InvokedMethodsString = ["this.OtherMethod()"]
        };

        // Act
        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("CheckIfMethodInvokedItself", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (bool)privateMethod.Invoke(_methodExecutionService, [method]);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckIfMethodInvokedItself_NoInvokedMethods_ShouldReturnFalse()
    {
        // Arrange
        var method = new Method
        {
            Name = "TestMethod",
            InvokedMethodsString = []
        };

        // Act
        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("CheckIfMethodInvokedItself", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (bool)privateMethod.Invoke(_methodExecutionService, [method]);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckIfMethodInvokedItself_EmptyInvokedMethodsString_ShouldReturnFalse()
    {
        var method = new Method
        {
            Name = "TestMethod",
            InvokedMethodsString = null
        };

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("CheckIfMethodInvokedItself", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (bool)privateMethod.Invoke(_methodExecutionService, [method]);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckIfMethodInvokedItself_UnrelatedMethods_ShouldReturnFalse()
    {
        var method = new Method
        {
            Name = "TestMethod",
            InvokedMethodsString = ["OtherClass.OtherMethod()"]
        };

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("CheckIfMethodInvokedItself", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (bool)privateMethod.Invoke(_methodExecutionService, [method]);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckIfMethodInvokedItself_ThisWithDifferentMethodName_ShouldReturnFalse()
    {
        // Arrange
        var method = new Method
        {
            Name = "TestMethod",
            InvokedMethodsString = ["this.OtherMethod()"]
        };

        // Act
        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("CheckIfMethodInvokedItself", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (bool)privateMethod.Invoke(_methodExecutionService, [method]);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void ObtenerRepeatedMethodNames_NoRepeatedMethods_ShouldReturnEmptyList()
    {
        var invokedMethodsString = new List<string> { "objeto.MethodA()", "objeto.MethodB()" };
        var invokedMethods = new List<Method>
    {
        new Method { Name = "MethodA" },
        new Method { Name = "MethodB" }
    };

        var result = _methodExecutionService.GetType()
            .GetMethod("ObtenerRepeatedMethodNames", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, ((List<string>)result).Count);
    }

    [TestMethod]
    public void ObtenerRepeatedMethodNames_RepeatedMethodsInString_ShouldReturnRepeatedNames()
    {
        var invokedMethodsString = new List<string> { "objeto.MethodA()", "objeto.MethodA()", "objeto.MethodB()" };
        var invokedMethods = new List<Method>
    {
        new Method { Name = "MethodA" },
        new Method { Name = "MethodB" }
    };

        var result = _methodExecutionService.GetType()
            .GetMethod("ObtenerRepeatedMethodNames", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);

        Assert.IsNotNull(result);
        var repeatedNames = (List<string>)result;
        Assert.AreEqual(1, repeatedNames.Count);
        Assert.IsTrue(repeatedNames.Contains("MethodA"));
    }

    [TestMethod]
    public void ObtenerRepeatedMethodNames_RepeatedMethodsInBoth_ShouldReturnEmptyList()
    {
        var invokedMethodsString = new List<string> { "objeto.MethodA()", "objeto.MethodA()", "objeto.MethodB()" };
        var invokedMethods = new List<Method>
    {
        new Method { Name = "MethodA" },
        new Method { Name = "MethodA" },
        new Method { Name = "MethodB" }
    };

        var result = _methodExecutionService.GetType()
            .GetMethod("ObtenerRepeatedMethodNames", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, ((List<string>)result).Count);
    }

    [TestMethod]
    public void ObtenerRepeatedMethodNames_EmptyInvokedMethodsString_ShouldReturnEmptyList()
    {
        var invokedMethodsString = new List<string>();
        var invokedMethods = new List<Method>
    {
        new Method { Name = "MethodA" },
        new Method { Name = "MethodB" }
    };

        var result = _methodExecutionService.GetType()
            .GetMethod("ObtenerRepeatedMethodNames", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, ((List<string>)result).Count);
    }

    [TestMethod]
    public void ObtenerRepeatedMethodNames_EmptyInvokedMethods_ShouldReturnAllRepeatedNames()
    {
        var invokedMethodsString = new List<string> { "MethodA", "MethodA", "MethodB" };
        var invokedMethods = new List<Method>();

        var result = _methodExecutionService.GetType()
            .GetMethod("ObtenerRepeatedMethodNames", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);

        Assert.IsNotNull(result);
        var repeatedNames = (List<string>)result;
        Assert.AreEqual(2, repeatedNames.Count);
        Assert.IsTrue(repeatedNames.Contains("MethodA"));
        Assert.IsTrue(repeatedNames.Contains("MethodB"));
    }

    [TestMethod]
    public void ObtenerRepeatedMethodNames_NullInvokedMethodsString_ShouldThrowException()
    {
        List<string> invokedMethodsString = null;
        var invokedMethods = new List<Method>
    {
        new Method { Name = "MethodA" },
        new Method { Name = "MethodB" }
    };

        Assert.ThrowsException<TargetInvocationException>(() =>
        {
            _methodExecutionService.GetType()
                .GetMethod("ObtenerRepeatedMethodNames", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);
        });
    }

    [TestMethod]
    public void ObtenerRepeatedMethodNames_NullInvokedMethods_ShouldThrowException()
    {
        var invokedMethodsString = new List<string> { "MethodA", "MethodB" };
        List<Method> invokedMethods = null;

        Assert.ThrowsException<TargetInvocationException>(() =>
        {
            _methodExecutionService.GetType()
                .GetMethod("ObtenerRepeatedMethodNames", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);
        });
    }

    [TestMethod]
    public void CheckIfThereIsRepeatedMethodInInvokedMethods_NoRepeatedMethods_ShouldReturnEmptyList()
    {
        var invokedMethodsString = new List<string> { "objeto.MethodA()", "objeto.MethodB()" };
        var invokedMethods = new List<Method>
    {
        new Method { Name = "MethodA" },
        new Method { Name = "MethodB" }
    };

        var result = _methodExecutionService.GetType()
            .GetMethod("CheckIfThereIsRepeatedMethodInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, ((List<string>)result).Count);
    }

    [TestMethod]
    public void CheckIfThereIsRepeatedMethodInInvokedMethods_RepeatedInStringOnly_ShouldReturnRepeatedNames()
    {
        var invokedMethodsString = new List<string> { "objeto.MethodA()", "objeto.MethodA()", "objeto.MethodB()" };
        var invokedMethods = new List<Method>
    {
        new Method { Name = "MethodA" },
        new Method { Name = "MethodB" }
    };

        var result = _methodExecutionService.GetType()
            .GetMethod("CheckIfThereIsRepeatedMethodInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);

        Assert.IsNotNull(result);
        var repeatedNames = (List<string>)result;
        Assert.AreEqual(1, repeatedNames.Count);
        Assert.IsTrue(repeatedNames.Contains("MethodA"));
    }

    [TestMethod]
    public void CheckIfThereIsRepeatedMethodInInvokedMethods_RepeatedInBoth_ShouldReturnEmptyList()
    {
        var invokedMethodsString = new List<string> { "objeto.MethodA()", "objeto.MethodA()", "objeto.MethodB()" };
        var invokedMethods = new List<Method>
    {
        new Method { Name = "MethodA" },
        new Method { Name = "MethodA" },
        new Method { Name = "MethodB" }
    };

        var result = _methodExecutionService.GetType()
            .GetMethod("CheckIfThereIsRepeatedMethodInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, ((List<string>)result).Count);
    }

    [TestMethod]
    public void CheckIfThereIsRepeatedMethodInInvokedMethods_EmptyInvokedMethodsString_ShouldReturnEmptyList()
    {
        var invokedMethodsString = new List<string>();
        var invokedMethods = new List<Method>
    {
        new Method { Name = "MethodA" },
        new Method { Name = "MethodB" }
    };

        var result = _methodExecutionService.GetType()
            .GetMethod("CheckIfThereIsRepeatedMethodInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, ((List<string>)result).Count);
    }

    [TestMethod]
    public void CheckIfThereIsRepeatedMethodInInvokedMethods_EmptyInvokedMethods_ShouldReturnAllRepeatedNames()
    {
        var invokedMethodsString = new List<string> { "objeto.MethodA()", "objeto.MethodA()", "objeto.MethodB()" };
        var invokedMethods = new List<Method>();

        var result = _methodExecutionService.GetType()
            .GetMethod("CheckIfThereIsRepeatedMethodInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);

        Assert.IsNotNull(result);
        var repeatedNames = (List<string>)result;
        Assert.AreEqual(1, repeatedNames.Count);
        Assert.IsTrue(repeatedNames.Contains("MethodA"));
    }

    [TestMethod]
    public void CheckIfThereIsRepeatedMethodInInvokedMethods_NullInvokedMethodsString_ShouldThrowException()
    {
        List<string> invokedMethodsString = null;
        var invokedMethods = new List<Method>
    {
        new Method { Name = "MethodA" },
        new Method { Name = "MethodB" }
    };

        Assert.ThrowsException<TargetInvocationException>(() =>
        {
            _methodExecutionService.GetType()
                .GetMethod("CheckIfThereIsRepeatedMethodInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);
        });
    }

    [TestMethod]
    public void CheckIfThereIsRepeatedMethodInInvokedMethods_NullInvokedMethods_ShouldThrowException()
    {
        var invokedMethodsString = new List<string> { "objeto.MethodA()", "objeto.MethodB()" };
        List<Method> invokedMethods = null;

        try
        {
            _methodExecutionService.GetType()
                .GetMethod("CheckIfThereIsRepeatedMethodInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [invokedMethodsString, invokedMethods]);

            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentNullException));
            Assert.AreEqual("The invoked methods list cannot be null. (Parameter 'invokedMethods')", ex.InnerException.Message);
        }
    }

    [TestMethod]
    public void CountMethodNameInInvokedMethods_EmptyList_ShouldReturnZero()
    {
        var invokedMethods = new List<string>();
        var methodNameToCount = "MethodA";

        var result = _methodExecutionService.GetType()
            .GetMethod("CountMethodNameInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethods, methodNameToCount]);

        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void CountMethodNameInInvokedMethods_NoMatches_ShouldReturnZero()
    {
        var invokedMethods = new List<string> { "MethodB", "MethodC" };
        var methodNameToCount = "MethodA";

        var result = _methodExecutionService.GetType()
            .GetMethod("CountMethodNameInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethods, methodNameToCount]);

        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void CountMethodNameInInvokedMethods_SingleMatch_ShouldReturnOne()
    {
        var invokedMethods = new List<string> { "MethodA", "MethodB", "MethodC" };
        var methodNameToCount = "MethodA";

        var result = _methodExecutionService.GetType()
            .GetMethod("CountMethodNameInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethods, methodNameToCount]);

        Assert.AreEqual(1, result);
    }

    [TestMethod]
    public void CountMethodNameInInvokedMethods_MultipleMatches_ShouldReturnCorrectCount()
    {
        var invokedMethods = new List<string> { "MethodA", "MethodA", "MethodB", "MethodA" };
        var methodNameToCount = "MethodA";

        var result = _methodExecutionService.GetType()
            .GetMethod("CountMethodNameInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethods, methodNameToCount]);

        Assert.AreEqual(3, result);
    }

    [TestMethod]
    public void CountMethodNameInInvokedMethods_NullEntries_ShouldIgnoreNulls()
    {
        var invokedMethods = new List<string> { "MethodA", null, "MethodB", "MethodA", null };
        var methodNameToCount = "MethodA";

        var result = _methodExecutionService.GetType()
            .GetMethod("CountMethodNameInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethods, methodNameToCount]);

        Assert.AreEqual(2, result);
    }

    [TestMethod]
    public void CountMethodNameInInvokedMethods_NullMethodNameToCount_ShouldReturnZero()
    {
        var invokedMethods = new List<string> { "MethodA", "MethodB", "MethodC" };
        string methodNameToCount = null;

        var result = _methodExecutionService.GetType()
            .GetMethod("CountMethodNameInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethods, methodNameToCount]);

        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void CountMethodNameInInvokedMethods_AllNullEntries_ShouldReturnZero()
    {
        var invokedMethods = new List<string> { null, null, null };
        var methodNameToCount = "MethodA";

        var result = _methodExecutionService.GetType()
            .GetMethod("CountMethodNameInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethods, methodNameToCount]);

        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void CountMethodNameInInvokedMethods_EmptyMethodNameToCount_ShouldReturnZero()
    {
        var invokedMethods = new List<string> { "MethodA", "MethodB", "MethodC" };
        var methodNameToCount = string.Empty;

        var result = _methodExecutionService.GetType()
            .GetMethod("CountMethodNameInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethods, methodNameToCount]);

        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void CountMethodNameInInvokedMethods_EmptyListAndNullMethodNameToCount_ShouldReturnZero()
    {
        var invokedMethods = new List<string>();
        string methodNameToCount = null;

        var result = _methodExecutionService.GetType()
            .GetMethod("CountMethodNameInInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [invokedMethods, methodNameToCount]);

        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void CheckIfClassHasMethod_NullClass_ShouldThrowException()
    {
        try
        {
            _methodExecutionService.GetType()
                .GetMethod("CheckIfClassHasMethod", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [null, "TestMethod"]);

            Assert.Fail("Expected InvalidMethodExecutionException was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodExecutionException));
            Assert.AreEqual("The class to check is null.", ex.InnerException.Message);
        }
    }

    [TestMethod]
    public void CheckIfClassHasMethod_NullMethods_ShouldReturnFalse()
    {
        var classToCheck = new Class { Methods = null };

        var result = (bool)_methodExecutionService.GetType()
            .GetMethod("CheckIfClassHasMethod", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [classToCheck, "TestMethod"]);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckIfClassHasMethod_EmptyMethods_ShouldReturnFalse()
    {
        var classToCheck = new Class { Methods = [] };

        var result = (bool)_methodExecutionService.GetType()
            .GetMethod("CheckIfClassHasMethod", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [classToCheck, "TestMethod"]);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckIfClassHasMethod_MethodExists_ShouldReturnTrue()
    {
        var classToCheck = new Class
        {
            Methods =
        [
            new Method { Name = "TestMethod" }
        ]
        };

        var result = (bool)_methodExecutionService.GetType()
            .GetMethod("CheckIfClassHasMethod", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [classToCheck, "TestMethod"]);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void CheckIfClassHasMethod_MethodDoesNotExist_ShouldReturnFalse()
    {
        var classToCheck = new Class
        {
            Methods =
        [
            new Method { Name = "OtherMethod" }
        ]
        };

        var result = (bool)_methodExecutionService.GetType()
            .GetMethod("CheckIfClassHasMethod", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [classToCheck, "TestMethod"]);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckIfClassHasMethod_NullMethodName_ShouldReturnFalse()
    {
        var classToCheck = new Class
        {
            Methods =
        [
            new Method { Name = "TestMethod" }
        ]
        };

        var result = (bool)_methodExecutionService.GetType()
            .GetMethod("CheckIfClassHasMethod", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [classToCheck, null]);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckIfClassHasMethod_EmptyMethodName_ShouldReturnFalse()
    {
        var classToCheck = new Class
        {
            Methods =
        [
            new Method { Name = "TestMethod" }
        ]
        };

        var result = (bool)_methodExecutionService.GetType()
            .GetMethod("CheckIfClassHasMethod", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [classToCheck, string.Empty]);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void GetMethodName_ValidSignatureWithNoParameters_ShouldReturnMethodName()
    {
        var methodSignature = "MethodA()";
        var result = GetMethodName(methodSignature);
        Assert.AreEqual("MethodA", result);
    }

    [TestMethod]
    public void GetMethodName_ValidSignatureWithSpaces_ShouldReturnMethodName()
    {
        var methodSignature = "  MethodA  ( param1 , param2 ) ";
        var result = GetMethodName(methodSignature);
        Assert.AreEqual("  MethodA  ", result);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void GetMethodName_NoParentheses_ShouldThrowArgumentException()
    {
        var methodSignature = "MethodA";
        GetMethodName(methodSignature);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void GetMethodName_EmptyString_ShouldThrowArgumentException()
    {
        var methodSignature = string.Empty;
        GetMethodName(methodSignature);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void GetMethodName_OnlyParentheses_ShouldThrowArgumentException()
    {
        var methodSignature = "()";
        GetMethodName(methodSignature);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void GetMethodName_ParenthesesAtStart_ShouldThrowArgumentException()
    {
        var methodSignature = "(MethodA)";
        GetMethodName(methodSignature);
    }

    [TestMethod]
    public void GetMethodName_ValidSignatureWithSpecialCharacters_ShouldReturnMethodName()
    {
        var methodSignature = "Method_A1(param1, param2)";
        var result = GetMethodName(methodSignature);
        Assert.AreEqual("Method_A1", result);
    }

    [TestMethod]
    public void GetMethodName_ValidSignatureWithNumbers_ShouldReturnMethodName()
    {
        var methodSignature = "Method123(param1, param2)";
        var result = GetMethodName(methodSignature);
        Assert.AreEqual("Method123", result);
    }

    [TestMethod]
    public void GetMethodName_ValidSignatureWithNestedParentheses_ShouldReturnMethodName()
    {
        var methodSignature = "MethodA(param1, MethodB(param2))";
        var result = GetMethodName(methodSignature);
        Assert.AreEqual("MethodA", result);
    }

    private string GetMethodName(string methodSignature)
    {
        var index = methodSignature.IndexOf('(');
        if(index > 0)
        {
            return methodSignature.Substring(0, index);
        }
        else
        {
            throw new ArgumentException("El string no contiene paréntesis.");
        }
    }

    [TestMethod]
    public void OrderInvokedMethods_MethodClassIsNull_ShouldThrowException()
    {
        var method = new Method { Class = null, InvokedMethodsString = ["MethodA"] };
        var classToCreate = new Class { Name = "ClassA" };

        try
        {
            _methodExecutionService.GetType()
                .GetMethod("OrderInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [method, classToCreate]);

            Assert.Fail("Expected InvalidMethodExecutionException was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodExecutionException));
            Assert.AreEqual("The method's class is null.", ex.InnerException.Message);
        }
    }

    [TestMethod]
    public void OrderInvokedMethods_InvokedMethodsStringIsNull_ShouldThrowException()
    {
        // Arrange
        var method = new Method { Class = new Class(), InvokedMethodsString = null };
        var classToCreate = new Class { Name = "ClassA" };

        try
        {
            // Act
            _methodExecutionService.GetType()
                .GetMethod("OrderInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_methodExecutionService, [method, classToCreate]);

            Assert.Fail("Expected InvalidMethodExecutionException was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            // Assert
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodExecutionException));
            Assert.AreEqual("The method's invoked methods string is null.", ex.InnerException.Message);
        }
    }

    [TestMethod]
    public void OrderInvokedMethods_NoInvokedMethods_ShouldReturnEmptyList()
    {
        var method = new Method { Class = new Class(), InvokedMethodsString = [] };
        var classToCreate = new Class { Name = "ClassA" };

        _classService.Setup(cs => cs.GetClassByName("ClassA")).Returns(classToCreate);

        var result = (List<Method>)_methodExecutionService.GetType()
            .GetMethod("OrderInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [method, classToCreate]);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void OrderInvokedMethods_ValidInvokedMethods_ShouldReturnOrderedMethods()
    {
        var method = new Method
        {
            Class = new Class(),
            InvokedMethodsString = ["MethodA", "MethodB"]
        };
        var classToCreate = new Class { Name = "ClassA" };

        var methodA = new Method { Name = "MethodA" };
        var methodB = new Method { Name = "MethodB" };

        _classService.Setup(cs => cs.GetClassByName("ClassA")).Returns(classToCreate);
        _methodService.Setup(ms => ms.GetAccessibleMethodByName("MethodA", classToCreate, method)).Returns(methodA);
        _methodService.Setup(ms => ms.GetAccessibleMethodByName("MethodB", classToCreate, method)).Returns(methodB);

        var result = (List<Method>)_methodExecutionService.GetType()
            .GetMethod("OrderInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [method, classToCreate]);

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("MethodA", result[0].Name);
        Assert.AreEqual("MethodB", result[1].Name);
    }

    [TestMethod]
    public void OrderInvokedMethods_SomeMethodsNotAccessible_ShouldReturnOnlyAccessibleMethods()
    {
        var method = new Method
        {
            Class = new Class(),
            InvokedMethodsString = ["MethodA", "MethodB", "MethodC"]
        };
        var classToCreate = new Class { Name = "ClassA" };

        var methodA = new Method { Name = "MethodA" };

        _classService.Setup(cs => cs.GetClassByName("ClassA")).Returns(classToCreate);
        _methodService.Setup(ms => ms.GetAccessibleMethodByName("MethodA", classToCreate, method)).Returns(methodA);
        _methodService.Setup(ms => ms.GetAccessibleMethodByName("MethodB", classToCreate, method)).Returns((Method)null);
        _methodService.Setup(ms => ms.GetAccessibleMethodByName("MethodC", classToCreate, method)).Returns((Method)null);

        var result = (List<Method>)_methodExecutionService.GetType()
            .GetMethod("OrderInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [method, classToCreate]);

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("MethodA", result[0].Name);
    }

    [TestMethod]
    public void OrderInvokedMethods_EmptyClassName_ShouldReturnEmptyList()
    {
        var method = new Method
        {
            Class = new Class(),
            InvokedMethodsString = ["MethodA"]
        };
        var classToCreate = new Class { Name = string.Empty };

        _classService.Setup(cs => cs.GetClassByName(string.Empty)).Returns((Class)null);
        _methodService.Setup(ms => ms.GetAccessibleMethodByName(It.IsAny<string>(), null, It.IsAny<Method>()))
            .Returns((Method)null);

        var result = (List<Method>)_methodExecutionService.GetType()
            .GetMethod("OrderInvokedMethods", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [method, classToCreate]);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void GenerateExecutionResponse_VisitedMethodsIsNull_ShouldInitializeAndProcess()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            InvokedMethods = [],
            InvokedMethodsString = []
        };

        var result = _methodExecutionService.GetType()
            .GetMethod("GenerateExecutionResponse", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [method, new Class(), null, 1]);

        Assert.AreEqual(string.Empty, result);
    }

    [TestMethod]
    public void GenerateExecutionResponse_MethodAlreadyVisited_ShouldReturnEmptyString()
    {
        var methodId = Guid.NewGuid();
        var visitedMethods = new HashSet<Guid> { methodId };

        var method = new Method
        {
            Id = methodId,
            InvokedMethods = [],
            InvokedMethodsString = []
        };

        var result = _methodExecutionService.GetType()
            .GetMethod("GenerateExecutionResponse", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [method, new Class(), visitedMethods, 1]);

        Assert.AreEqual(string.Empty, result);
    }

    [TestMethod]
    public void GenerateExecutionResponse_ValidInvokedMethod_ShouldGenerateResponse()
    {
        var invokedMethod = new Method
        {
            Id = Guid.NewGuid(),
            Name = "MethodA",
            Class = new Class { Name = "ClassA" },
            InvokedMethods = [],
            InvokedMethodsString = []
        };

        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "MethodB",
            Class = new Class { Name = "ClassB" },
            InvokedMethods = [invokedMethod],
            InvokedMethodsString = ["this.MethodA()"]
        };

        _classService.Setup(cs => cs.GetClassByName(It.IsAny<string>())).Returns((string className) =>
            new Class { Name = className });

        _methodService.Setup(ms => ms.GetAccessibleMethodByName("this.MethodA()", It.IsAny<Class>(), method))
            .Returns(invokedMethod);

        _methodService.Setup(ms => ms.GetMethodById(invokedMethod.Id)).Returns(invokedMethod);

        var result = _methodExecutionService.GetType()
            .GetMethod("GenerateExecutionResponse", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [method, new Class(), new HashSet<Guid>(), 1]);

        Assert.IsTrue(result.ToString().Contains("this.MethodA( ) -> ClassA.MethodA( )"));
    }

    [TestMethod]
    public void GenerateExecutionResponse_RecursiveMethodCall_ShouldHandleRecursion()
    {
        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "MethodA",
            Class = new Class { Name = "ClassA" },
            InvokedMethods = [],
            InvokedMethodsString = ["this.MethodA()"]
        };

        method.InvokedMethods.Add(method);

        _classService.Setup(cs => cs.GetClassByName(It.IsAny<string>())).Returns((string className) =>
            new Class { Name = className });

        _methodService.Setup(ms => ms.GetAccessibleMethodByName("this.MethodA()", It.IsAny<Class>(), method))
            .Returns(method);

        _methodService.Setup(ms => ms.GetMethodById(method.Id)).Returns(method);

        var result = _methodExecutionService.GetType()
            .GetMethod("GenerateExecutionResponse", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [method, new Class(), new HashSet<Guid>(), 1]);

        Assert.IsTrue(result.ToString().Contains("this.MethodA( ) -> ClassA.MethodA( )"));
    }

    [TestMethod]
    public void GenerateExecutionResponse_MultipleInvokedMethods_ShouldGenerateFullResponse()
    {
        var invokedMethod1 = new Method
        {
            Id = Guid.NewGuid(),
            Name = "MethodA",
            Class = new Class { Name = "ClassA" },
            InvokedMethods = [],
            InvokedMethodsString = []
        };

        var invokedMethod2 = new Method
        {
            Id = Guid.NewGuid(),
            Name = "MethodB",
            Class = new Class { Name = "ClassB" },
            InvokedMethods = [],
            InvokedMethodsString = []
        };

        var method = new Method
        {
            Id = Guid.NewGuid(),
            Name = "MethodC",
            Class = new Class { Name = "ClassC" },
            InvokedMethods = [invokedMethod1, invokedMethod2],
            InvokedMethodsString = ["this.MethodA()", "this.MethodB()"]
        };

        _classService.Setup(cs => cs.GetClassByName(It.IsAny<string>())).Returns((string className) =>
            new Class { Name = className });

        _methodService.Setup(ms => ms.GetAccessibleMethodByName("this.MethodA()", It.IsAny<Class>(), method))
            .Returns(invokedMethod1);
        _methodService.Setup(ms => ms.GetAccessibleMethodByName("this.MethodB()", It.IsAny<Class>(), method))
            .Returns(invokedMethod2);

        _methodService.Setup(ms => ms.GetMethodById(invokedMethod1.Id)).Returns(invokedMethod1);
        _methodService.Setup(ms => ms.GetMethodById(invokedMethod2.Id)).Returns(invokedMethod2);

        var result = _methodExecutionService.GetType()
            .GetMethod("GenerateExecutionResponse", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(_methodExecutionService, [method, new Class(), new HashSet<Guid>(), 1]);

        // Trim both expected and actual strings
        var expected = "this.MethodA( ) -> ClassA.MethodA( )\n\tthis.MethodB( ) -> ClassB.MethodB( )\n".Trim();
        var actual = result.ToString().Trim();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownServiceException))]
    public void CreateMethodExecution_ReferenceTypeClassIsNull_ShouldThrowException()
    {
        _classService.Setup(cs => cs.GetClassByName("ReferenceType")).Returns((Class)null);
        _classService.Setup(cs => cs.GetClassByName("ObjectToCreateType")).Returns(new Class());

        _methodExecutionService.CreateMethodExecution("ReferenceType", "ObjectToCreateType", "ReferenceMethodToExecute");
    }

    [TestMethod]
    [ExpectedException(typeof(UnknownServiceException))]
    public void CreateMethodExecution_ObjectToCreateTypeClassIsNull_ShouldThrowException()
    {
        _classService.Setup(cs => cs.GetClassByName("ReferenceType")).Returns(new Class());
        _classService.Setup(cs => cs.GetClassByName("ObjectToCreateType")).Returns((Class)null);

        _methodExecutionService.CreateMethodExecution("ReferenceType", "ObjectToCreateType", "ReferenceMethodToExecute");
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodExecutionException))]
    public void CreateMethodExecution_ReferenceTypeClassMethodsIsNull_ShouldThrowException()
    {
        var referenceTypeClass = new Class { Methods = null };
        _classService.Setup(cs => cs.GetClassByName("ReferenceType")).Returns(referenceTypeClass);
        _classService.Setup(cs => cs.GetClassByName("ObjectToCreateType")).Returns(new Class());

        _methodExecutionService.CreateMethodExecution("ReferenceType", "ObjectToCreateType", "ReferenceMethodToExecute");
    }

    [TestMethod]
    public void GetParameterTypes_ValidSignatureWithTypeNames_ReturnsTypeNames()
    {
        var signature = "MethodA(param1:Type1, param2:Type2)";

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetParameterTypes", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (string)privateMethod.Invoke(_methodExecutionService, [signature]);

        Assert.AreEqual("Type1, Type2", result);
    }

    [TestMethod]
    public void GetParameterTypes_ValidSignatureWithoutExplicitType_ReturnsTypeNames()
    {
        var signature = "MethodA(Type1,Type2)";

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetParameterTypes", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (string)privateMethod.Invoke(_methodExecutionService, [signature]);

        Assert.AreEqual("Type1, Type2", result);
    }

    [TestMethod]
    public void GetParameterTypes_EmptyParameterSection_ReturnsEmptyString()
    {
        var signature = "MethodA()";

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetParameterTypes", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (string)privateMethod.Invoke(_methodExecutionService, [signature]);

        Assert.AreEqual(string.Empty, result);
    }

    [TestMethod]
    public void GetParameterTypes_MissingParentheses_ThrowsArgumentException()
    {
        var signature = "MethodA";

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetParameterTypes", BindingFlags.NonPublic | BindingFlags.Instance);

        try
        {
            privateMethod.Invoke(_methodExecutionService, [signature]);
            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }
    }

    [TestMethod]
    public void ExtractNameMethod_ValidInvokedString_ReturnsMethodName()
    {
        var invoked = "obj.MethodA()";

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("ExtractNameMethod", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (string)privateMethod.Invoke(_methodExecutionService, [invoked]);

        Assert.AreEqual("MethodA", result);
    }

    [TestMethod]
    public void ExtractNameMethod_SimpleString_ReturnsSameString()
    {
        var invoked = "MethodA";

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("ExtractNameMethod", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (string)privateMethod.Invoke(_methodExecutionService, [invoked]);

        Assert.AreEqual("MethodA", result);
    }

    [TestMethod]
    public void ExtractNameMethod_InvalidString_ThrowsArgumentException()
    {
        var invoked = "obj.";

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("ExtractNameMethod", BindingFlags.NonPublic | BindingFlags.Instance);

        try
        {
            privateMethod.Invoke(_methodExecutionService, [invoked]);
            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }
    }

    [TestMethod]
    public void GetFirstPartOfMessageBeforeDot_WithDot_ReturnsFirstPart()
    {
        var message = "obj.Method";

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetFirstPartOfMessageBeforeDot", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (string)privateMethod.Invoke(_methodExecutionService, [message]);

        Assert.AreEqual("obj", result);
    }

    [TestMethod]
    public void GetFirstPartOfMessageBeforeDot_WithoutDot_ReturnsOriginalString()
    {
        var message = "Method";

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetFirstPartOfMessageBeforeDot", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (string)privateMethod.Invoke(_methodExecutionService, [message]);

        Assert.AreEqual("Method", result);
    }

    [TestMethod]
    public void GetMethodParameters_NullList_ReturnsSpace()
    {
        var method = new Method { Parameters = null };

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetMethodParameters", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (string)privateMethod.Invoke(_methodExecutionService, [method]);

        Assert.AreEqual(" ", result);
    }

    [TestMethod]
    public void GetMethodParameters_EmptyList_ReturnsSpace()
    {
        var method = new Method { Parameters = [] };

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetMethodParameters", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (string)privateMethod.Invoke(_methodExecutionService, [method]);

        Assert.AreEqual(" ", result);
    }

    [TestMethod]
    public void GetMethodParameters_WithVariousParameters_IgnoresNullEntries()
    {
        var type1 = new Class { Name = "Type1" };

        var parameters = new List<Parameter>
        {
            new Parameter { Name = "p1", Type = type1 },
            new Parameter { Name = null, Type = new Class { Name = "Type2" } },
            new Parameter { Name = "p3", Type = new Class { Name = null } }
        };

        var method = new Method { Parameters = parameters };

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetMethodParameters", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (string)privateMethod.Invoke(_methodExecutionService, [method]);

        Assert.AreEqual("Type1", result);
    }

    [TestMethod]
    public void CheckParametersAreValid_CorrectParameters_DoesNotThrow()
    {
        var type1 = new Class { Name = "Type1" };
        var type2 = new Class { Name = "Type2" };

        var referenceMethod = new Method
        {
            Parameters = [
                new Parameter { Name = "p1", Type = type1 },
                new Parameter { Name = "p2", Type = type2 }
            ]
        };

        _classService.Setup(cs => cs.GetClassByName("Type1")).Returns(type1);
        _classService.Setup(cs => cs.GetClassByName("Type2")).Returns(type2);

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("CheckParametersAreValid", BindingFlags.NonPublic | BindingFlags.Instance);

        privateMethod.Invoke(_methodExecutionService, ["p1:Type1, p2:Type2", referenceMethod]);
    }

    [TestMethod]
    public void CheckParametersAreValid_WrongParameters_ThrowsInvalidMethodExecutionException()
    {
        var type1 = new Class { Name = "Type1" };
        var type2 = new Class { Name = "Type2" };
        var wrongType = new Class { Name = "Wrong" };

        var referenceMethod = new Method
        {
            Parameters = [
                new Parameter { Name = "p1", Type = type1 },
                new Parameter { Name = "p2", Type = type2 }
            ]
        };

        _classService.Setup(cs => cs.GetClassByName("Type1")).Returns(type1);
        _classService.Setup(cs => cs.GetClassByName("Wrong")).Returns(wrongType);

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("CheckParametersAreValid", BindingFlags.NonPublic | BindingFlags.Instance);

        try
        {
            privateMethod.Invoke(_methodExecutionService, ["p1:Type1, p2:Wrong", referenceMethod]);
            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodExecutionException));
        }
    }

    [TestMethod]
    public void CheckParametersAreValid_WrongCount_ThrowsInvalidMethodExecutionException()
    {
        var type1 = new Class { Name = "Type1" };

        var referenceMethod = new Method
        {
            Parameters = [new Parameter { Name = "p1", Type = type1 }]
        };

        _classService.Setup(cs => cs.GetClassByName("Type1")).Returns(type1);

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("CheckParametersAreValid", BindingFlags.NonPublic | BindingFlags.Instance);

        try
        {
            privateMethod.Invoke(_methodExecutionService, ["p1:Type1, p2:Type1", referenceMethod]);
            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodExecutionException));
        }
    }

    [TestMethod]
    public void GetMethodName_ValidSignature_ReturnsName()
    {
        var signature = "MethodA(Type1)";

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetMethodName", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (string)privateMethod.Invoke(_methodExecutionService, [signature]);

        Assert.AreEqual("MethodA", result);
    }

    [TestMethod]
    public void GetMethodName_InvalidSignature_ThrowsArgumentException()
    {
        var signature = "MethodA";

        var privateMethod = typeof(MethodExecutionService)
            .GetMethod("GetMethodName", BindingFlags.NonPublic | BindingFlags.Instance);

        try
        {
            privateMethod.Invoke(_methodExecutionService, [signature]);
            Assert.Fail("Expected exception was not thrown.");
        }
        catch(TargetInvocationException ex)
        {
            Assert.IsNotNull(ex.InnerException);
            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }
    }
}
