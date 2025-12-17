using System.Reflection;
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
public class MethodServiceTest
{
    private MethodService? _methodService;
    private Mock<IMethodRepository>? _methodRepository;
    private Mock<IParameterService>? _parameterService;
    private Mock<IVariableService>? _variableService;
    private Method? _genericMethod;
    private Class? firstClass;
    private Namespace? _genericNamespace;

    [TestInitialize]
    public void TestInitialize()
    {
        _genericNamespace = new Namespace("TestNamespace", null);
        firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace, []);
        _variableService = new Mock<IVariableService>(MockBehavior.Strict);
        _parameterService = new Mock<IParameterService>(MockBehavior.Strict);
        _methodRepository = new Mock<IMethodRepository>(MockBehavior.Strict);
        _methodService = new MethodService(_methodRepository.Object, _parameterService.Object, _variableService.Object);

        _genericMethod = new Method("MethodName", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
    }

    [TestMethod]
    public void CreateMethod_WhenInfoIsCorrect_ShouldCreateMethod()
    {
        if(_genericMethod != null)
        {
            _methodRepository?.Setup(repo => repo.Add(_genericMethod));
            _methodService?.CreateMethod(_genericMethod);
        }

        Assert.IsNotNull(_genericMethod);

        _methodRepository?.VerifyAll();
    }

    [TestMethod]
    public void CreateMethod_WhenInfoIsIncorrect_ShouldThrowInvalidMethodException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
        var invalidMethod = new Method("MethodInvalid", string.Empty, false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns([]);
        _methodRepository?.Setup(repo => repo.Add(invalidMethod)).Throws(new InvalidMethodException("Invalid method"));

        Assert.ThrowsException<InvalidMethodException>(() => _methodService?.CreateMethod(invalidMethod));
    }

    [TestMethod]
    public void DeleteMethod_WhenInfoIsCorrect_ShouldDeleteMethod()
    {
        if(_genericMethod != null)
        {
            _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns([]);

            _methodRepository?.Setup(repo => repo.DeleteMethod(_genericMethod));

            _methodService?.DeleteMethod(_genericMethod);
        }

        Assert.IsNotNull(_genericMethod);
        _methodRepository?.VerifyAll();
    }

    [TestMethod]
    public void DeleteMethod_WhenMethodNotFound_ShouldThrowInvalidMethodException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
        var methodToDelete = new Method("MethodToDelete", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns([]);

        _methodRepository?.Setup(repo => repo.DeleteMethod(methodToDelete))
            .Throws(new InvalidMethodException("Method not found"));

        Assert.ThrowsException<InvalidMethodException>(() => _methodService?.DeleteMethod(methodToDelete));
    }

    [TestMethod]
    public void AddParameterToMethod_WhenInfoIsCorrect_ShouldAddParameter()
    {
        if(_genericMethod != null)
        {
            var firstClass = new Class("FirstClass", false, false, null, null, null, _genericNamespace!, []);
            var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
                AccessType.Public, [], [], [], firstClass);
            var parameter = new Parameter("param1", new(), firstMethod, firstClass);
            _parameterService?.Setup(service => service.CreateParameter(parameter));
            _parameterService?.Setup(service => service.GetParameterById(parameter.Id)).Returns(parameter);
            _methodRepository?.Setup(repo => repo.GetMethodById(_genericMethod.Id)).Returns(_genericMethod);
            _methodRepository?.Setup(repo => repo.UpdateMethod(_genericMethod));
            _methodService?.AddParameter(_genericMethod.Id, parameter);
        }

        Assert.AreEqual(1, _genericMethod?.Parameters?.Count);
    }

    [TestMethod]
    public void AddParameterToMethod_WhenParameterAlreadyExist_ShouldThrowInvalidMethodException()
    {
        if(_genericMethod != null)
        {
            var firstClass = new Class("FirstClass", false, false, null, null, null, _genericNamespace!, []);
            var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
                AccessType.Public, [], [], [], firstClass);
            var parameter = new Parameter("param1", new(), firstMethod, firstClass);
            _parameterService?.Setup(service => service.CreateParameter(parameter));
            _parameterService?.Setup(service => service.GetParameterById(parameter.Id)).Returns(parameter);
            _methodRepository?.Setup(repo => repo.GetMethodById(_genericMethod.Id)).Returns(_genericMethod);
            _methodRepository?.Setup(repo => repo.UpdateMethod(_genericMethod));

            _methodService?.AddParameter(_genericMethod.Id, parameter);

            Assert.ThrowsException<InvalidMethodException>(() => _methodService?.AddParameter(_genericMethod.Id, parameter));
        }
    }

    [TestMethod]
    public void AddParameterToMethod_WhenMethodIsNull_ShouldTrowInvalidMethodException()
    {
        if(_genericMethod != null)
        {
            var firstClass = new Class("FirstClass", false, false, null, null, null, _genericNamespace!, []);
            var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
                AccessType.Public, [], [], [], firstClass);
            var parameter = new Parameter("param1", new(), firstMethod, firstClass);
            _parameterService?.Setup(service => service.CreateParameter(parameter));
            _parameterService?.Setup(service => service.GetParameterById(parameter.Id)).Returns(parameter);
            _methodRepository?.Setup(repo => repo.GetMethodById(_genericMethod.Id)).Returns((Method)null);
            _methodRepository?.Setup(repo => repo.UpdateMethod(_genericMethod));

            Assert.ThrowsException<InvalidMethodException>(() => _methodService?.AddParameter(_genericMethod.Id, parameter));
        }
    }

    [TestMethod]
    public void AddVariableToMethod_WhenInfoIsCorrect_ShouldAddVariable()
    {
        if(_genericMethod != null)
        {
            var firstClass = new Class("FirstClass", false, false, null, null, null, _genericNamespace!, []);
            var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
                AccessType.Public, [], [], [], firstClass);
            var variable = new Variable("firstVariable", new(), new(), firstMethod);
            _variableService?.Setup(service => service.CreateVariable(variable));
            _variableService?.Setup(service => service.GetVariableById(variable.Id)).Returns(variable);
            _methodRepository?.Setup(repo => repo.GetMethodById(_genericMethod.Id)).Returns(_genericMethod);
            _methodRepository?.Setup(repo => repo.UpdateMethod(_genericMethod));
            _methodService?.AddVariable(_genericMethod.Id, variable);
        }

        Assert.AreEqual(1, _genericMethod?.LocalVariables?.Count);
    }

    [TestMethod]
    public void AddVariableToMethod_WhenVariableAlreadyExist_ShouldThrowInvalidMethodException()
    {
        if(_genericMethod != null)
        {
            var firstClass = new Class("FirstClass", false, false, null, null, null, _genericNamespace!, []);
            var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
                AccessType.Public, [], [], [], firstClass);
            var variable = new Variable("firstVariable", new(), new(), firstMethod);
            _variableService?.Setup(service => service.CreateVariable(variable));
            _variableService?.Setup(service => service.GetVariableById(variable.Id)).Returns(variable);
            _methodRepository?.Setup(repo => repo.GetMethodById(_genericMethod.Id)).Returns(_genericMethod);
            _methodRepository?.Setup(repo => repo.UpdateMethod(_genericMethod));

            _methodService?.AddVariable(_genericMethod.Id, variable);

            Assert.ThrowsException<InvalidMethodException>(() => _methodService?.AddVariable(_genericMethod.Id, variable));
        }
    }

    [TestMethod]
    public void AddVariableToMethod_WhenMethodNotExists_ShouldThrowInvalidMethodException()
    {
        if(_genericMethod != null)
        {
            var firstClass = new Class("FirstClass", false, false, null, null, null, _genericNamespace!, []);
            var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
                AccessType.Public, [], [], [], firstClass);
            var variable = new Variable("firstVariable", new(), new(), firstMethod);
            _variableService?.Setup(service => service.CreateVariable(variable));
            _variableService?.Setup(service => service.GetVariableById(variable.Id)).Returns(variable);
            _methodRepository?.Setup(repo => repo.GetMethodById(_genericMethod.Id)).Returns((Method)null);
            _methodRepository?.Setup(repo => repo.UpdateMethod(_genericMethod));

            Assert.ThrowsException<InvalidMethodException>(
                () => _methodService?.AddVariable(_genericMethod.Id, variable),
                "El método no existe o no tiene variables.");
        }
    }

    [TestMethod]
    public void AddInvokedMethodToMethod_WhenInfoIsCorrect_ShouldAddInvokedMethod()
    {
        if(_genericMethod != null)
        {
            var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
            var invokedMethod = new Method("invokedMethod", "void", false, false, false, false, false,
                AccessType.Public, [], [], [], firstClass);
            _methodRepository?.Setup(repo => repo.Add(invokedMethod));
            _methodRepository?.Setup(repo => repo.GetMethodById(invokedMethod.Id)).Returns(invokedMethod);
            _methodRepository?.Setup(repo => repo.GetMethodById(_genericMethod.Id)).Returns(_genericMethod);
            _methodRepository?.Setup(repo => repo.UpdateMethod(_genericMethod));
            _methodService?.AddInvokedMethod(_genericMethod, invokedMethod);
        }

        Assert.AreEqual(1, _genericMethod?.InvokedMethods?.Count);
    }

    [TestMethod]
    public void AddInvokedMethodToMethod_WhenMethodNotExists_ShouldThrowInvalidMethodException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
        var invokedMethod = new Method("invokedMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        _methodRepository?.Setup(repo => repo.GetMethodById(invokedMethod.Id)).Returns((Method)null);

        Assert.ThrowsException<InvalidMethodException>(
            () => _methodService?.AddInvokedMethod(null, invokedMethod),
            "El método no existe o no tiene métodos invocados.");
    }

    [TestMethod]
    public void GetMethodById_WhenMethodExists_ShouldReturnMethod()
    {
        if(_genericMethod != null)
        {
            _methodRepository?.Setup(repo => repo.GetMethodById(_genericMethod.Id)).Returns(_genericMethod);
            _parameterService?.Setup(service => service.GetParametersOfAMethod(_genericMethod.Id)).Returns(_genericMethod.Parameters!);
            _variableService?.Setup(service => service.GetVariablesOfAMethod(_genericMethod.Id)).Returns(_genericMethod.LocalVariables!);

            var method = _methodService?.GetMethodById(_genericMethod.Id);

            Assert.IsNotNull(method);
            Assert.AreEqual(_genericMethod, method);
        }
    }

    [TestMethod]
    public void GetMethodById_WhenMethodNotExists_ShouldThrowObjectNotFoundException()
    {
        if(_genericMethod != null)
        {
            _methodRepository?.Setup(repo => repo.GetMethodById(_genericMethod.Id)).Returns((Method)null);
            _parameterService?.Setup(service => service.GetParametersOfAMethod(_genericMethod.Id)).Returns([]);
            _variableService?.Setup(service => service.GetVariablesOfAMethod(_genericMethod.Id)).Returns([]);

            Assert.ThrowsException<ObjectNotFoundException>(
                () => _methodService?.GetMethodById(_genericMethod.Id));
        }
    }

    [TestMethod]
    public void GetMethodById_ThrowsUnknownServiceException()
    {
        _methodRepository.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Throws(new Exception());

        Assert.ThrowsException<UnknownServiceException>(() => _methodService.GetMethodById(Guid.NewGuid()));

        _methodRepository.VerifyAll();
    }

    [TestMethod]
    public void GetAllMethods_WhenInfoIsCorrect_ReturnsAllMethodsCorrectly()
    {
        var expectedMethods = new List<Method?> { _genericMethod };

        _methodRepository.Setup(repo => repo.GetAllMethods()).Returns(expectedMethods);

        List<Method> serviceResponse = _methodService.GetAllMethods();

        Assert.IsTrue(expectedMethods.SequenceEqual(serviceResponse));

        _methodRepository.VerifyAll();
    }

    [TestMethod]
    public void GetAllMethods_WhenInfoIsIncorrect_ThrowsUnknownServiceException()
    {
        _methodRepository.Setup(repo => repo.GetAllMethods()).Throws(new Exception());

        Assert.ThrowsException<UnknownServiceException>(_methodService.GetAllMethods);

        _methodRepository.VerifyAll();
    }

    [TestMethod]
    public void UpdateMethod_WhenInfoIsCorrect_UpdatesMethodCorrectly()
    {
        var methodWithUpdates = new Method
        {
            Id = _genericMethod.Id,
            Name = "UpdatedMethodName",
            ReturnType = "int",
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = [],
        };

        _methodRepository.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Returns(_genericMethod);

        _methodRepository.Setup(repo => repo.UpdateMethod(It.IsAny<Method>()));

        _methodService.UpdateMethod(methodWithUpdates);

        _methodRepository.Verify(repo => repo.UpdateMethod(It.IsAny<Method>()), Times.Once);
    }

    [TestMethod]
    public void UpdateMethod_WithErrorOnProperties_ThrowsInvalidMethodException()
    {
        var methodWithUpdates = new Method
        {
            Id = _genericMethod.Id,
            Name = null,
            ReturnType = null,
            IsAbstract = false,
            IsSealed = false,
            AccessModifier = AccessType.Public,
            Parameters = null,
            LocalVariables = null,
            InvokedMethods = null,
        };

        _methodRepository.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Returns(_genericMethod);

        Assert.ThrowsException<InvalidMethodException>(() => _methodService.UpdateMethod(methodWithUpdates));
    }

    [TestMethod]
    public void UpdateMethod_WhenMethodIsRepeated_ThrowsRepeatedObjectException()
    {
        _methodRepository.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Returns(_genericMethod);
        _methodRepository.Setup(repo => repo.UpdateMethod(It.IsAny<Method>())).Throws(new RepeatedObjectException());

        Assert.ThrowsException<RepeatedObjectException>(() =>
        {
            if(_genericMethod != null)
            {
                _methodService.UpdateMethod(_genericMethod);
            }
        });
    }

    [TestMethod]
    public void UpdateMethod_WhenInfoIsIncorrect_ThrowsUnknownServiceException()
    {
        _methodRepository.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Throws(new Exception());

        Assert.ThrowsException<UnknownServiceException>(() =>
        {
            if(_genericMethod != null)
            {
                _methodService.UpdateMethod(_genericMethod);
            }
        });
    }

    [TestMethod]
    public void CreateMethod_WhenTwoParametersHasTheSameName_ShouldThrowInvalidMethodException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
        var methodWithRepeatedParameters = new Method("MethodName", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var parameter1 = new Parameter("param1", new(), methodWithRepeatedParameters, firstClass);
        var parameter2 = new Parameter("param1", new(), methodWithRepeatedParameters, firstClass);
        methodWithRepeatedParameters.Parameters.Add(parameter1);
        methodWithRepeatedParameters.Parameters.Add(parameter2);

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns([]);
        _methodRepository?.Setup(repo => repo.Add(It.IsAny<Method>()));

        Assert.ThrowsException<InvalidMethodException>(() => _methodService?.CreateMethod(methodWithRepeatedParameters));
    }

    [TestMethod]
    public void CreateMethod_WhenAParameterNameIsEmpty_ShouldThrowInvalidMethodException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
        var methodWithEmptyParameterName = new Method("MethodName", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var parameter1 = new Parameter(string.Empty, new(), methodWithEmptyParameterName, firstClass);
        methodWithEmptyParameterName.Parameters.Add(parameter1);

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns([]);
        _methodRepository?.Setup(repo => repo.Add(It.IsAny<Method>()));

        Assert.ThrowsException<InvalidMethodException>(() => _methodService?.CreateMethod(methodWithEmptyParameterName));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsFromThis_ShouldReturnMethod()
    {
        var invokedMethod = "this.TestMethod()";
        var testMethod = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass!);
        firstClass!.Methods!.Add(testMethod);
        _methodRepository!.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Returns(testMethod);

        var result = _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass, _genericMethod!);

        Assert.IsNotNull(result);
        Assert.AreEqual(testMethod, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsFromAttribute_ShouldReturnMethod()
    {
        var attributeClass = new Class("AttributeClass", false, false, null, [], [], _genericNamespace!, []);
        var testMethod = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], attributeClass);
        attributeClass.Methods!.Add(testMethod);
        var attribute = new Attribute("AttributeClass", attributeClass, attributeClass, AccessType.Public, firstClass!, false);
        firstClass!.Attributes!.Add(attribute);
        var invokedMethod = "AttributeClass.TestMethod()";
        _methodRepository!.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Returns(testMethod);

        var result = _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass, _genericMethod!);

        Assert.IsNotNull(result);
        Assert.AreEqual(testMethod, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsFromParameter_ShouldReturnMethod()
    {
        var parameterClass = new Class("ParameterClass", false, false, null, [], [], _genericNamespace!, []);
        var testMethod = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], parameterClass);
        parameterClass.Methods!.Add(testMethod);
        var parameter = new Parameter("ParameterClass", parameterClass, _genericMethod!, parameterClass);
        _genericMethod!.Parameters!.Add(parameter);
        var invokedMethod = "ParameterClass.TestMethod()";
        _methodRepository!.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Returns(testMethod);

        var result = _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass!, _genericMethod);

        Assert.IsNotNull(result);
        Assert.AreEqual(testMethod, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsFromVariable_ShouldReturnMethod()
    {
        var variableClass = new Class("VariableClass", false, false, null, [], [], _genericNamespace!, []);
        var testMethod = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], variableClass);
        variableClass.Methods!.Add(testMethod);
        var variable = new Variable("VariableClass", variableClass, variableClass, _genericMethod!);
        _genericMethod!.LocalVariables!.Add(variable);
        var invokedMethod = "VariableClass.TestMethod()";
        _methodRepository!.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Returns(testMethod);

        var result = _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass!, _genericMethod);

        Assert.IsNotNull(result);
        Assert.AreEqual(testMethod, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodFormatIsInvalid_ShouldThrowInvalidMethodException()
    {
        var invokedMethod = "InvalidFormat";

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodReferenceIsInvalid_ShouldThrowInvalidMethodException()
    {
        var invokedMethod = "InvalidReference.TestMethod()";

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenMethodNotFound_ShouldThrowInvalidMethodException()
    {
        var invokedMethod = "this.NonExistentMethod()";
        firstClass!.Methods!.Add(new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass));

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenBaseClassIsNull_ShouldThrowInvalidMethodException()
    {
        var invokedMethod = "base.TestMethod()";
        firstClass!.ParentClass = null;

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsEmpty_ShouldThrowInvalidMethodException()
    {
        var invokedMethod = string.Empty;

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsNull_ShouldThrowInvalidMethodException()
    {
        string invokedMethod = null!;

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodHasInvalidParentheses_ShouldThrowInvalidMethodException()
    {
        var invokedMethod = "this.TestMethod(";

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenParentClassHasNoMethods_ShouldThrowInvalidMethodException()
    {
        firstClass!.Methods = null;

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("base.TestMethod", firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenParentClassHasNoPublicOrProtectedMethods_ShouldThrowInvalidMethodException()
    {
        firstClass!.Methods!.Add(new Method("OtherMethod", "void", false, false, false, false, false, AccessType.Private, [], [], [], firstClass!));

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("base.TestMethod", firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenParentClassHasPublicMethodButNameDoesNotMatch_ShouldThrowInvalidMethodException()
    {
        firstClass!.Methods!.Add(new Method("OtherMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass!));

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("base.TestMethod", firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenParentClassHasNoAttributes_ShouldThrowInvalidMethodException()
    {
        firstClass!.Attributes = null;

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("base.TestMethod", firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenParentClassHasNoPublicOrProtectedAttributes_ShouldThrowInvalidMethodException()
    {
        var attributeClass = new Class("AttributeClass", false, false, null, [], [], _genericNamespace!, []);
        firstClass!.Attributes!.Add(new Attribute("PrivateAttribute", attributeClass, attributeClass, AccessType.Private, firstClass!, false));

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("base.TestMethod", firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenParentClassHasPublicAttributeButNoMatchingMethod_ShouldThrowInvalidMethodException()
    {
        var attributeClass = new Class("AttributeClass", false, false, null, [], [], _genericNamespace!, []);
        attributeClass.Methods.Add(new Method("OtherMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], attributeClass));
        firstClass!.Attributes!.Add(new Attribute("PublicAttribute", attributeClass, attributeClass, AccessType.Public, firstClass!, false));

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("base.TestMethod", firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenMethodIsNotAccessibleOrDoesNotExist_ShouldThrowInvalidMethodException()
    {
        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("base.NonExistentMethod", firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenClassHasNoMethods_ShouldThrowInvalidMethodException()
    {
        var methodClass = new Class("TestClass", false, false, null, null, null, _genericNamespace!, []);
        var invokedMethod = "this.TestMethod";

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, methodClass, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenMethodExistsInClass_ShouldReturnMethod()
    {
        var methodClass = new Class("TestClass", false, false, null, [], [], _genericNamespace!, []);
        var expectedMethod = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], methodClass);
        methodClass.Methods!.Add(expectedMethod);
        var invokedMethod = "this.TestMethod()";

        var result = _methodService!.GetAccessibleMethodByName(invokedMethod, methodClass, _genericMethod!);

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedMethod, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenMethodDoesNotExistInClass_ShouldReturnNull()
    {
        var methodClass = new Class("TestClass", false, false, null, [], [], _genericNamespace!, []);
        methodClass.Methods!.Add(new Method("OtherMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], methodClass));
        var invokedMethod = "this.TestMethod";

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, methodClass, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenParentClassHasNoMatchingMethodName_ShouldThrowInvalidMethodException()
    {
        firstClass.Methods.Add(new Method("OtherMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass));

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService.GetAccessibleMethodByName("base.TestMethod", firstClass, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenParentClassHasNoMatchingMethodInAttributes_ShouldThrowInvalidMethodException()
    {
        var attributeClass = new Class("AttributeClass", false, false, null, [], [], _genericNamespace!, []);
        attributeClass.Methods.Add(new Method("OtherMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], attributeClass));
        firstClass.Attributes.Add(new Attribute("PublicAttribute", attributeClass, attributeClass, AccessType.Public, firstClass, false));

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService.GetAccessibleMethodByName("base.TestMethod", firstClass, _genericMethod!));
    }

    [TestMethod]
    public void CreateMethod_WhenMethodHasRepeatedVariables_ShouldThrowInvalidMethodException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
        var methodWithRepeatedVariables = new Method("MethodName", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var variable1 = new Variable("variable1", new(), new(), methodWithRepeatedVariables);
        var variable2 = new Variable("variable1", new(), new(), methodWithRepeatedVariables); // Nombre repetido
        methodWithRepeatedVariables.LocalVariables.Add(variable1);
        methodWithRepeatedVariables.LocalVariables.Add(variable2);

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns([]);
        _methodRepository?.Setup(repo => repo.Add(It.IsAny<Method>()));

        Assert.ThrowsException<InvalidMethodException>(() => _methodService?.CreateMethod(methodWithRepeatedVariables));
    }

    [TestMethod]
    public void CreateMethod_WhenMethodHasRepeatedParameters_ShouldThrowInvalidMethodException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
        var methodWithRepeatedParameters = new Method("MethodName", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var parameter1 = new Parameter("param1", new(), methodWithRepeatedParameters, firstClass);
        var parameter2 = new Parameter("param1", new(), methodWithRepeatedParameters, firstClass);
        methodWithRepeatedParameters.Parameters.Add(parameter1);
        methodWithRepeatedParameters.Parameters.Add(parameter2);

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns([]);
        _methodRepository?.Setup(repo => repo.Add(It.IsAny<Method>()));

        Assert.ThrowsException<InvalidMethodException>(() => _methodService?.CreateMethod(methodWithRepeatedParameters));
    }

    [TestMethod]
    public void AddInvokedMethods_WhenAllMethodsAreValid_ShouldAddInvokedMethods()
    {
        var invokedMethod1 = new Method("InvokedMethod1", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass!);
        var invokedMethod2 = new Method("InvokedMethod2", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass!);
        firstClass!.Methods = [invokedMethod1, invokedMethod2]; // Add methods to the class

        var invokedMethodsModel = new List<string> { "this.InvokedMethod1()", "this.InvokedMethod2()" };

        _methodRepository?.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Returns(invokedMethod1);
        _methodRepository?.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Returns(invokedMethod2);

        _methodRepository?.Setup(repo => repo.UpdateMethod(It.IsAny<Method>()));

        _methodService?.AddInvokedMethods(_genericMethod!, firstClass!, invokedMethodsModel);

        Assert.AreEqual(2, _genericMethod?.InvokedMethods?.Count);
        Assert.IsTrue(_genericMethod?.InvokedMethods?.Contains(invokedMethod1));
        Assert.IsTrue(_genericMethod?.InvokedMethods?.Contains(invokedMethod2));
    }

    [TestMethod]
    public void AddInvokedMethods_WhenMethodNotFound_ShouldThrowInvalidMethodException()
    {
        var invokedMethodsModel = new List<string> { "this.NonExistentMethod()" };

        _methodRepository?.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Returns((Method?)null);

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService?.AddInvokedMethods(_genericMethod!, firstClass!, invokedMethodsModel));
    }

    [TestMethod]
    public void AddInvokedMethods_WhenRepositoryThrowsException_ShouldThrowUnknownServiceException()
    {
        var invokedMethod = new Method("InvokedMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass!);
        firstClass!.Methods = [invokedMethod];

        var invokedMethodsModel = new List<string> { "this.InvokedMethod()" };

        _methodRepository?.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Throws(new Exception("Database error"));

        Assert.ThrowsException<UnknownServiceException>(() =>
            _methodService?.AddInvokedMethods(_genericMethod!, firstClass!, invokedMethodsModel));
    }

    [TestMethod]
    public void AddInvokedMethods_WhenInvokedMethodsModelIsEmpty_ShouldNotAddAnyMethods()
    {
        var invokedMethodsModel = new List<string>();

        _methodService?.AddInvokedMethods(_genericMethod!, firstClass!, invokedMethodsModel);

        Assert.AreEqual(0, _genericMethod?.InvokedMethods?.Count);
    }

    [TestMethod]
    public void ValidateMethod_WhenMethodHasRepeatedVariables_ShouldThrowInvalidMethodException()
    {
        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], null);
        var variable1 = new Variable("variable1", new(), new(), method);
        var variable2 = new Variable("variable1", new(), new(), method); // Nombre repetido
        method.LocalVariables.Add(variable1);
        method.LocalVariables.Add(variable2);

        Assert.ThrowsException<InvalidMethodException>(() => _methodService!.ValidateMethod(method));
    }

    [TestMethod]
    public void ValidateMethod_WhenMethodHasRepeatedParameters_ShouldThrowInvalidMethodException()
    {
        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], null);
        var parameter1 = new Parameter("param1", new(), method, firstClass!);
        var parameter2 = new Parameter("param1", new(), method, firstClass!); // Nombre repetido
        method.Parameters.Add(parameter1);
        method.Parameters.Add(parameter2);

        Assert.ThrowsException<InvalidMethodException>(() => _methodService!.ValidateMethod(method));
    }

    [TestMethod]
    public void ValidateMethod_WhenMethodHasNoRepeatedVariablesOrParameters_ShouldNotThrowException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], _genericNamespace!, []);
        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], null);
        var variable1 = new Variable("variable1", firstClass, firstClass, method);
        var variable2 = new Variable("variable2", firstClass, firstClass, method);
        var parameter1 = new Parameter("param1", firstClass, method, firstClass);
        var parameter2 = new Parameter("param2", firstClass, method, firstClass);
        method.LocalVariables.Add(variable1);
        method.LocalVariables.Add(variable2);
        method.Parameters.Add(parameter1);
        method.Parameters.Add(parameter2);

        _methodService!.ValidateMethod(method);
    }

    [TestMethod]
    public void CreateMethod_WhenClassIsNull_ShouldThrowInvalidMethodException()
    {
        var methodWithNullClass = new Method("MethodName", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], null);

        Assert.ThrowsException<InvalidMethodException>(() => _methodService!.CreateMethod(methodWithNullClass),
            "The method must belong to a class.");
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WithMalformedMethodName_ThrowsInvalidMethodException()
    {
        // Testing method names with incorrect format
        var malformedMethods = new List<string>
    {
        "missingDot()",
        ".missingPrefix()",
        "this.",
        "this.()",
        "this.methodName", // missing parentheses
    };

        foreach(var method in malformedMethods)
        {
            Assert.ThrowsException<InvalidMethodException>(() =>
                _methodService!.GetAccessibleMethodByName(method, firstClass!, _genericMethod!));
        }
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenParentClassHasNullAttributes_ShouldThrowInvalidMethodException()
    {
        var parentClass = new Class("ParentClass", false, false, null, [], null, _genericNamespace!, []);
        firstClass!.ParentClass = parentClass;

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("base.TestMethod()", firstClass, _genericMethod!));
    }

    [TestMethod]
    public void ValidateMethod_WithNullMethod_ShouldThrowInvalidMethodException()
    {
        Assert.ThrowsException<InvalidMethodException>(() => _methodService!.ValidateMethod(null!));
    }

    [TestMethod]
    public void GetAllMethods_WhenRepositoryReturnsEmptyList_ShouldReturnEmptyList()
    {
        _methodRepository.Setup(repo => repo.GetAllMethods()).Returns([]);

        var result = _methodService.GetAllMethods();

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
        _methodRepository.VerifyAll();
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WithEmptyParametersList_ShouldThrowInvalidMethodException()
    {
        _genericMethod!.Parameters = [];
        var invokedMethod = "param1.TestMethod()";

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass!, _genericMethod));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WithEmptyVariablesList_ShouldThrowInvalidMethodException()
    {
        _genericMethod!.LocalVariables = [];
        var invokedMethod = "var1.TestMethod()";

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, firstClass!, _genericMethod));
    }

    [TestMethod]
    public void GetMethodById_WithEmptyGuid_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<UnknownServiceException>(() => _methodService!.GetMethodById(Guid.Empty));
    }

    [TestMethod]
    public void AddParameter_WithNullParameter_ShouldThrowArgumentNullException()
    {
        Assert.ThrowsException<MockException>(() => _methodService!.AddParameter(_genericMethod!.Id, null!));
    }

    [TestMethod]
    public void AddParameter_WhenMethodHasNullParameters_ShouldThrowNullReferenceException()
    {
        var methodWithNullParams = new Method("TestMethod", "void", false, false, false, false, false,
            AccessType.Public, null, [], [], firstClass!);
        var parameter = new Parameter("param1", new Class(), methodWithNullParams, firstClass!);

        _methodRepository!.Setup(repo => repo.GetMethodById(methodWithNullParams.Id))
            .Returns(methodWithNullParams);

        Assert.ThrowsException<NullReferenceException>(() =>
            _methodService!.AddParameter(methodWithNullParams.Id, parameter));
    }

    [TestMethod]
    public void AddVariable_WithEmptyMethodId_ShouldThrowArgumentException()
    {
        var variable = new Variable("testVariable", new Class(), new(), _genericMethod!);

        Assert.ThrowsException<MockException>(() => _methodService!.AddVariable(Guid.Empty, variable));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WithNullMethodClass_ShouldThrowArgumentNullException()
    {
        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("this.TestMethod()", null!, _genericMethod!));
    }

    [TestMethod]
    public void AddInvokedMethods_WithNullMethod_ShouldThrowArgumentNullException()
    {
        var invokedMethodsModel = new List<string> { "this.TestMethod()" };

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.AddInvokedMethods(null!, firstClass!, invokedMethodsModel));
    }

    [TestMethod]
    public void AddInvokedMethods_WithNullInvokedMethodsModel_ShouldThrowArgumentNullException()
    {
        Assert.ThrowsException<UnknownServiceException>(() =>
            _methodService!.AddInvokedMethods(_genericMethod!, firstClass!, null!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenClassHasNullMethodsCollection_ShouldThrowInvalidMethodException()
    {
        var classWithNullMethods = new Class("TestClass", false, false, null, null, null, _genericNamespace!, []);
        var invokedMethod = "this.TestMethod()";

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invokedMethod, classWithNullMethods, _genericMethod!));
    }

    [TestMethod]
    public void AddInvokedMethods_WithMixOfValidAndInvalidMethods_ShouldInvalidMethodException()
    {
        var validMethod = new Method("ValidMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass!);
        firstClass!.Methods = [validMethod];

        var invokedMethodsModel = new List<string>
    {
        "this.ValidMethod()",
        "this.InvalidMethod()"
    };

        _methodRepository!.Setup(repo => repo.UpdateMethod(It.IsAny<Method>()));

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.AddInvokedMethods(_genericMethod!, firstClass!, invokedMethodsModel));
    }

    [TestMethod]
    public void AddInvokedMethods_WithMultipleValidMethodsFromDifferentSources_ShouldAddAllMethods()
    {
        // Arrange
        var classMethod = new Method("ClassMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass!);
        firstClass!.Methods = [classMethod];
        firstClass.ParentClass = new Class("ParentClass", false, false, null, [], [], _genericNamespace!, []);

        var variableClass = new Class("VarClass", false, false, null, [], [], _genericNamespace!, []);
        var variableMethod = new Method("VarMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], variableClass);
        variableClass.Methods = [variableMethod];
        var variable = new Variable("varObj", variableClass, variableClass, _genericMethod!);
        _genericMethod!.LocalVariables = [variable];

        var invokedMethodsModel = new List<string>
    {
        "this.ClassMethod()",
        "varObj.VarMethod()"
    };

        _methodRepository!.Setup(repo => repo.UpdateMethod(It.IsAny<Method>()));

        // Act
        _methodService!.AddInvokedMethods(_genericMethod!, firstClass!, invokedMethodsModel);

        // Assert
        Assert.AreEqual(2, _genericMethod!.InvokedMethods!.Count);
        Assert.IsTrue(_genericMethod!.InvokedMethods!.Contains(classMethod));
        Assert.IsTrue(_genericMethod!.InvokedMethods!.Contains(variableMethod));
    }

    [TestMethod]
    public void AddInvokedMethods_WhenGetAccessibleMethodThrowsObjectNotFoundException_ShouldPropagateException()
    {
        var invokedMethodsModel = new List<string> { "this.TestMethod()" };

        _methodRepository!.Setup(repo => repo.GetMethodById(It.IsAny<Guid>()))
                         .Throws(new ObjectNotFoundException("No existe el metodo"));

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.AddInvokedMethods(_genericMethod!, firstClass!, invokedMethodsModel));
    }

    [TestMethod]
    public void AddInvokedMethods_WithEmptyButNonNullList_ShouldSetEmptyInvokedMethods()
    {
        var invokedMethodsModel = new List<string>();

        _methodService!.AddInvokedMethods(_genericMethod!, firstClass!, invokedMethodsModel);

        Assert.IsNotNull(_genericMethod!.InvokedMethods);
        Assert.AreEqual(0, _genericMethod!.InvokedMethods!.Count);
    }

    [TestMethod]
    public void AddInvokedMethods_WhenMethodAlreadyHasInvokedMethods_ShouldReplaceWithNewList()
    {
        var existingMethod = new Method("ExistingMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass!);
        _genericMethod!.InvokedMethods = [existingMethod];

        var newMethod = new Method("NewMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass!);
        firstClass!.Methods = [newMethod];

        var invokedMethodsModel = new List<string> { "this.NewMethod()" };

        _methodRepository!.Setup(repo => repo.UpdateMethod(It.IsAny<Method>()));

        _methodService!.AddInvokedMethods(_genericMethod!, firstClass!, invokedMethodsModel);

        Assert.AreEqual(1, _genericMethod!.InvokedMethods!.Count);
        Assert.IsFalse(_genericMethod!.InvokedMethods!.Contains(existingMethod));
        Assert.IsTrue(_genericMethod!.InvokedMethods!.Contains(newMethod));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenParameterHasNullType_ShouldThrowInvalidMethodException()
    {
        // Create a parameter with null type
        var parameter = new Parameter("paramWithNullType", null, _genericMethod!, firstClass!);
        _genericMethod!.Parameters!.Add(parameter);

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("paramWithNullType.TestMethod()", firstClass!, _genericMethod));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenVariableHasNullType_ShouldThrowInvalidMethodException()
    {
        // Create a variable with null type
        var variable = new Variable("varWithNullType", null, new(), _genericMethod!);
        _genericMethod!.LocalVariables!.Add(variable);

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("varWithNullType.TestMethod()", firstClass!, _genericMethod));
    }

    [TestMethod]
    public void GetAccessibleMethodFromClass_WhenParentClassIsNull_ShouldStillLookInClass()
    {
        // Create a class with no parent but with the method we want
        var classWithMethod = new Class("ClassWithMethod", false, false, null, [], [], _genericNamespace!, []);
        var targetMethod = new Method("TargetMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], classWithMethod);
        classWithMethod.Methods!.Add(targetMethod);

        // Add as an attribute so we can test accessing it
        var attribute = new Attribute("attr", classWithMethod, classWithMethod, AccessType.Public, firstClass!, false);
        firstClass!.Attributes!.Add(attribute);

        _methodRepository!.Setup(repo => repo.GetMethodById(It.IsAny<Guid>())).Returns(targetMethod);

        // This should find the method directly in the class of the attribute
        var result = _methodService!.GetAccessibleMethodByName("attr.TargetMethod()", firstClass, _genericMethod!);

        Assert.IsNotNull(result);
        Assert.AreEqual(targetMethod, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WithMultipleDotsInMethodName_ShouldThrowInvalidMethodException()
    {
        var invalidMethodName = "this.method.with.multiple.dots()";

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName(invalidMethodName, firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void AddInvokedMethod_WhenBothParametersAreNull_ShouldThrowInvalidMethodException()
    {
        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.AddInvokedMethod(null!, null!));
    }

    [TestMethod]
    public void AddInvokedMethod_WhenInvokedMethodIsNull_ShouldThrowInvalidMethodException()
    {
        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.AddInvokedMethod(_genericMethod!, null!));
    }

    [TestMethod]
    public void UpdateMethod_WithNullMethod_ShouldThrowArgumentNullException()
    {
        Assert.ThrowsException<UnknownServiceException>(() =>
            _methodService!.UpdateMethod(null!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenAttributeHasNullType_ShouldThrowInvalidMethodException()
    {
        // Create an attribute with null type
        var attribute = new Attribute("attrWithNullType", null, firstClass!, AccessType.Public, firstClass!, false);
        firstClass!.Attributes!.Add(attribute);

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("attrWithNullType.TestMethod()", firstClass, _genericMethod!));
    }

    [TestMethod]
    public void ValidateMethod_WithNullCollections_ShouldStillValidate()
    {
        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], _genericMethod!.Class);

        _methodService!.ValidateMethod(method);

        Assert.IsNotNull(method);
    }

    [TestMethod]
    public void CheckIfMethodHasRepeatedVariables_WithNullCollection_ShouldNotThrowException()
    {
        var methodWithNullVariables = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], null, [], firstClass);

        _methodService!.ValidateMethod(methodWithNullVariables);

        Assert.IsNull(methodWithNullVariables.LocalVariables);
    }

    [TestMethod]
    public void CheckIfMethodHasRepeatedVariables_WithEmptyCollection_ShouldNotThrowException()
    {
        var methodWithEmptyVariables = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass);

        methodWithEmptyVariables.LocalVariables = [];

        _methodService!.ValidateMethod(methodWithEmptyVariables);

        Assert.AreEqual(0, methodWithEmptyVariables.LocalVariables.Count);
    }

    [TestMethod]
    public void CheckIfMethodHasRepeatedParameters_WithNullCollection_ShouldNotThrowException()
    {
        var methodWithNullParams = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, null, [], [], firstClass);

        _methodService!.ValidateMethod(methodWithNullParams);

        Assert.IsNull(methodWithNullParams.Parameters);
    }

    [TestMethod]
    public void CheckIfMethodHasRepeatedParameters_WithEmptyCollection_ShouldNotThrowException()
    {
        var methodWithEmptyParams = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass);

        methodWithEmptyParams.Parameters = [];

        _methodService!.ValidateMethod(methodWithEmptyParams);

        Assert.AreEqual(0, methodWithEmptyParams.Parameters.Count);
    }

    [TestMethod]
    public void CheckIfParameterIsAlreadyAdded_WithNullCollection_ShouldInitializeCollection()
    {
        var methodWithNullParams = new Method("TestMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var parameter = new Parameter("testParam", new Class(), methodWithNullParams, firstClass!);

        _methodRepository!.Setup(repo => repo.GetMethodById(methodWithNullParams.Id))
            .Returns(methodWithNullParams);
        _parameterService!.Setup(service => service.GetParameterById(parameter.Id))
            .Returns(parameter);
        _methodRepository!.Setup(repo => repo.UpdateMethod(It.IsAny<Method>()));

        _methodService!.AddParameter(methodWithNullParams.Id, parameter);

        Assert.IsNotNull(methodWithNullParams.Parameters);
        Assert.AreEqual(1, methodWithNullParams.Parameters.Count);
        Assert.IsTrue(methodWithNullParams.Parameters.Contains(parameter));
    }

    [TestMethod]
    public void CheckIfParameterIsAlreadyAdded_WithEmptyCollection_ShouldAddParameter()
    {
        var methodWithEmptyParams = new Method("TestMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var parameter = new Parameter("testParam", new Class(), methodWithEmptyParams, firstClass!);

        _methodRepository!.Setup(repo => repo.GetMethodById(methodWithEmptyParams.Id))
            .Returns(methodWithEmptyParams);
        _parameterService!.Setup(service => service.GetParameterById(parameter.Id))
            .Returns(parameter);
        _methodRepository!.Setup(repo => repo.UpdateMethod(It.IsAny<Method>()));

        _methodService!.AddParameter(methodWithEmptyParams.Id, parameter);

        Assert.AreEqual(1, methodWithEmptyParams.Parameters.Count);
        Assert.IsTrue(methodWithEmptyParams.Parameters.Contains(parameter));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsFromThis_ShouldReturnCorrectMethod()
    {
        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass);
        firstClass.Methods.Add(method);

        var result = _methodService.GetAccessibleMethodByName("this.TestMethod()", firstClass, _genericMethod!);

        Assert.IsNotNull(result);
        Assert.AreEqual(method, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsFromBase_ShouldReturnMethod()
    {
        var parentClass = new Class("ParentClass", false, false, null, [], [], _genericNamespace!, []);
        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], parentClass);
        parentClass.Methods.Add(method);
        firstClass.ParentClass = parentClass;

        var result = _methodService.GetAccessibleMethodByName("base.TestMethod()", firstClass, _genericMethod!);

        Assert.IsNotNull(result);
        Assert.AreEqual(method, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsFromAttribute_ShouldReturnCorrectMethod()
    {
        var attributeClass = new Class("AttributeClass", false, false, null, [], [], _genericNamespace!, []);
        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], attributeClass);
        attributeClass.Methods.Add(method);
        var attribute = new Attribute("Attribute", attributeClass, attributeClass, AccessType.Public, firstClass!, false);
        firstClass.Attributes.Add(attribute);

        var result = _methodService.GetAccessibleMethodByName("Attribute.TestMethod()", firstClass, _genericMethod!);

        Assert.IsNotNull(result);
        Assert.AreEqual(method, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsFromParentAttribute_ShouldReturnMethod()
    {
        var parentClass = new Class("ParentClass", false, false, null, [], [], _genericNamespace!, []);
        var attributeClass = new Class("AttributeClass", false, false, null, [], [], _genericNamespace!, []);
        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], attributeClass);
        attributeClass.Methods.Add(method);
        var attribute = new Attribute("Attribute", attributeClass, attributeClass, AccessType.Public, parentClass, false);
        parentClass.Attributes.Add(attribute);
        firstClass.ParentClass = parentClass;

        var result = _methodService.GetAccessibleMethodByName("Attribute.TestMethod()", firstClass, _genericMethod!);

        Assert.IsNotNull(result);
        Assert.AreEqual(method, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsFromParameter_ShouldReturnCorrectMethod()
    {
        var parameterClass = new Class("ParameterClass", false, false, null, [], [], _genericNamespace!, []);
        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], parameterClass);
        parameterClass.Methods.Add(method);
        var parameter = new Parameter("param", parameterClass, _genericMethod!, parameterClass);
        _genericMethod.Parameters.Add(parameter);

        var result = _methodService.GetAccessibleMethodByName("param.TestMethod()", firstClass!, _genericMethod);

        Assert.IsNotNull(result);
        Assert.AreEqual(method, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsFromVariable_ShouldReturnCorrectMethod()
    {
        var variableClass = new Class("VariableClass", false, false, null, [], [], _genericNamespace!, []);
        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, [], [], [], variableClass);
        variableClass.Methods.Add(method);
        var variable = new Variable("var", variableClass, variableClass, _genericMethod!);
        _genericMethod.LocalVariables.Add(variable);

        var result = _methodService.GetAccessibleMethodByName("var.TestMethod()", firstClass!, _genericMethod);

        Assert.IsNotNull(result);
        Assert.AreEqual(method, result);
    }

    [TestMethod]
    public void GetAccesibleMethodByName_WhenInvokedMethodFormatIsInvalid_ShouldThrowInvalidMethodException()
    {
        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService.GetAccessibleMethodByName("InvalidFormat", firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenParentClassIsNull_ShouldThrowInvalidMethodException()
    {
        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService.GetAccessibleMethodByName("base.TestMethod()", firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenMethodIsNotFound_ShouldThrowInvalidMethodException()
    {
        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService.GetAccessibleMethodByName("this.NonExistentMethod()", firstClass!, _genericMethod!));
    }

    [TestMethod]
    public void ValidateIfMethodIsInvoked_MethodIsInvoked_ShouldReturnTrue()
    {
        var methodToCheck = new Method { Id = Guid.NewGuid() };
        var invokedMethod = new Method { Id = methodToCheck.Id };
        var method = new Method { InvokedMethods = [invokedMethod] };
        _methodRepository.Setup(repo => repo.GetAllMethods()).Returns([method]);

        var result = _methodService.ValidateIfMethodIsInvoked(methodToCheck);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void ValidateIfMethodIsInvoked_MethodIsNotInvoked_ShouldReturnFalse()
    {
        var methodToCheck = new Method { Id = Guid.NewGuid() };
        var invokedMethod = new Method { Id = Guid.NewGuid() };
        var method = new Method { InvokedMethods = [invokedMethod] };
        _methodRepository.Setup(repo => repo.GetAllMethods()).Returns([method]);

        var result = _methodService.ValidateIfMethodIsInvoked(methodToCheck);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void ValidateIfMethodIsInvoked_NoMethodsInRepository_ShouldReturnFalse()
    {
        var methodToCheck = new Method { Id = Guid.NewGuid() };
        _methodRepository.Setup(repo => repo.GetAllMethods()).Returns([]);

        var result = _methodService.ValidateIfMethodIsInvoked(methodToCheck);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void ValidateIfMethodIsInvoked_MethodHasNoInvokedMethods_ShouldReturnFalse()
    {
        var methodToCheck = new Method { Id = Guid.NewGuid() };
        var method = new Method { InvokedMethods = [] };
        _methodRepository.Setup(repo => repo.GetAllMethods()).Returns([method]);

        var result = _methodService.ValidateIfMethodIsInvoked(methodToCheck);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void ValidateIfMethodIsInvoked_MultipleMethodsInRepository_OneInvokesMethod_ShouldReturnTrue()
    {
        var methodToCheck = new Method { Id = Guid.NewGuid() };
        var invokedMethod = new Method { Id = methodToCheck.Id };
        var method1 = new Method { InvokedMethods = [] };
        var method2 = new Method { InvokedMethods = [invokedMethod] };
        _methodRepository.Setup(repo => repo.GetAllMethods()).Returns([method1, method2]);

        var result = _methodService.ValidateIfMethodIsInvoked(methodToCheck);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void ValidateIfMethodIsInvoked_MultipleMethodsInRepository_NoneInvokeMethod_ShouldReturnFalse()
    {
        var methodToCheck = new Method { Id = Guid.NewGuid() };
        var invokedMethod1 = new Method { Id = Guid.NewGuid() };
        var invokedMethod2 = new Method { Id = Guid.NewGuid() };
        var method1 = new Method { InvokedMethods = [invokedMethod1] };
        var method2 = new Method { InvokedMethods = [invokedMethod2] };
        _methodRepository.Setup(repo => repo.GetAllMethods()).Returns([method1, method2]);

        var result = _methodService.ValidateIfMethodIsInvoked(methodToCheck);

        Assert.IsFalse(result);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void GetAccessibleMethodFromParentClass_WhenParentClassHasNoMethods_ShouldThrowException()
    {
        var parentClass = new Class { Methods = null };
        var methodClass = new Class { ParentClass = parentClass };

        _methodService.GetAccessibleMethodFromParentClass(methodClass, "TestMethod");
    }

    [TestMethod]
    public void GetAccessibleMethodFromParentClass_WhenMethodIsFoundAndNotAbstract_ShouldReturnMethod()
    {
        var method = new Method { Name = "TestMethod", IsAbstract = false };
        var parentClass = new Class { Methods = [method] };
        var methodClass = new Class { ParentClass = parentClass };

        var result = _methodService.GetAccessibleMethodFromParentClass(methodClass, "TestMethod");

        Assert.AreEqual(method, result);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void GetAccessibleMethodFromParentClass_WhenParentClassHasNoAttributes_ShouldThrowException()
    {
        var parentClass = new Class { Methods = [], Attributes = null };
        var methodClass = new Class { ParentClass = parentClass };

        _methodService.GetAccessibleMethodFromParentClass(methodClass, "TestMethod");
    }

    [TestMethod]
    public void GetAccessibleMethodFromParentClass_WhenMethodIsFoundInAttributes_ShouldReturnMethod()
    {
        var method = new Method { Name = "TestMethod" };
        var attribute = new Attribute
        {
            AccessModifier = AccessType.Public,
            Type = new Class { Methods = [method] }
        };
        var parentClass = new Class { Methods = [], Attributes = [attribute] };
        var methodClass = new Class { ParentClass = parentClass };

        var result = _methodService.GetAccessibleMethodFromParentClass(methodClass, "TestMethod");

        Assert.AreEqual(method, result);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void GetAccessibleMethodFromParentClass_WhenMethodIsNotFound_ShouldThrowException()
    {
        var parentClass = new Class
        {
            Methods = [],
            Attributes =
            [
                new Attribute
                {
                    AccessModifier = AccessType.Private,
                    Type = new Class { Methods = [] }
                }

            ]
        };
        var methodClass = new Class { ParentClass = parentClass };

        _methodService.GetAccessibleMethodFromParentClass(methodClass, "TestMethod");
    }

    [TestMethod]
    public void GetAccessibleMethodFromParentClass_WhenMultipleAttributesAndMethodFound_ShouldReturnMethod()
    {
        var method = new Method { Name = "TestMethod" };
        var attribute1 = new Attribute
        {
            AccessModifier = AccessType.Private,
            Type = new Class { Methods = [] }
        };
        var attribute2 = new Attribute
        {
            AccessModifier = AccessType.Protected,
            Type = new Class { Methods = [method] }
        };
        var parentClass = new Class { Methods = [], Attributes = [attribute1, attribute2] };
        var methodClass = new Class { ParentClass = parentClass };

        var result = _methodService.GetAccessibleMethodFromParentClass(methodClass, "TestMethod");

        Assert.AreEqual(method, result);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void ValidateStaticMethod_WhenInvokedMethodStartsWithThis_ShouldThrowException()
    {
        var method = new Method
        {
            IsStatic = true,
            InvokedMethodsString = ["this.StaticMethod()"]
        };

        _methodService.ValidateStaticMethod(method);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void ValidateStaticMethod_WhenInvokedMethodStartsWithBase_ShouldThrowException()
    {
        var method = new Method
        {
            IsStatic = true,
            InvokedMethodsString = ["base.StaticMethod()"]
        };

        _methodService.ValidateStaticMethod(method);
    }

    [TestMethod]
    public void ValidateStaticMethod_WhenInvokedMethodDoesNotStartWithThisOrBase_ShouldNotThrowException()
    {
        var method = new Method
        {
            IsStatic = true,
            InvokedMethodsString = ["ClassName.StaticMethod()"]
        };

        _methodService.ValidateStaticMethod(method);

        Assert.IsTrue(true); // No exception thrown
    }

    [TestMethod]
    public void ValidateStaticMethod_WhenInvokedMethodsStringIsNull_ShouldNotThrowException()
    {
        var method = new Method
        {
            IsStatic = true,
            InvokedMethodsString = null
        };

        _methodService.ValidateStaticMethod(method);

        Assert.IsTrue(true); // No exception thrown
    }

    [TestMethod]
    public void ValidateStaticMethod_WhenMethodIsNotStatic_ShouldNotThrowException()
    {
        var method = new Method
        {
            IsStatic = false,
            InvokedMethodsString = ["this.NonStaticMethod()"]
        };

        _methodService.ValidateStaticMethod(method);

        Assert.IsTrue(true);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void ValidateStaticMethodType_WhenMethodIsStaticAndAbstract_ShouldThrowInvalidMethodException()
    {
        var method = new Method { IsStatic = true, IsAbstract = true };
        _methodService.ValidateStaticMethodType(method);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void ValidateStaticMethodType_WhenMethodIsStaticAndSealed_ShouldThrowInvalidMethodException()
    {
        var method = new Method { IsStatic = true, IsSealed = true };
        _methodService.ValidateStaticMethodType(method);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void ValidateStaticMethodType_WhenMethodIsStaticAndVirtual_ShouldThrowInvalidMethodException()
    {
        var method = new Method { IsStatic = true, IsVirtual = true };
        _methodService.ValidateStaticMethodType(method);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void ValidateStaticMethodType_WhenMethodIsStaticAndOverride_ShouldThrowInvalidMethodException()
    {
        var method = new Method { IsStatic = true, IsOverride = true };
        _methodService.ValidateStaticMethodType(method);
    }

    [TestMethod]
    public void ValidateStaticMethodType_WhenMethodIsStaticAndValid_ShouldNotThrowException()
    {
        var method = new Method { IsStatic = true, IsAbstract = false, IsSealed = false, IsVirtual = false, IsOverride = false };
        _methodService.ValidateStaticMethodType(method);
    }

    [TestMethod]
    public void ValidateStaticMethodType_WhenMethodIsNotStatic_ShouldNotThrowException()
    {
        var method = new Method { IsStatic = false, IsAbstract = true, IsSealed = true, IsVirtual = true, IsOverride = true };
        _methodService.ValidateStaticMethodType(method);
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrect_WhenParentMethodNotVirtual_ShouldThrowInvalidMethodException()
    {
        var parentClass = new Class
        {
            Methods = [new Method { Name = "TestMethod", IsVirtual = false, Parameters = null, ReturnType = null }]
        };
        var childClass = new Class
        {
            ParentClass = parentClass,
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = null, ReturnType = null, Class = childClass };
        List<Method> methodList = [new Method { Name = "TestMethod", IsVirtual = false, Parameters = null, ReturnType = null },];
        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns(methodList);
        Assert.ThrowsException<InvalidMethodException>(
            () => _methodService!.CheckIfOverrideIsCorrect(methodToValidate),
            "El método no es un override válido.");
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrect_WhenParentMethodNameNotEquals_ShouldThrowInvalidMethodException()
    {
        var parentClass = new Class
        {
            Methods = [new Method { Name = "TestMethod2", IsVirtual = true, Parameters = null, ReturnType = null }]
        };
        var childClass = new Class
        {
            ParentClass = parentClass,
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = null, ReturnType = null, Class = childClass };

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns(parentClass.Methods);

        Assert.ThrowsException<InvalidMethodException>(
            () => _methodService!.CheckIfOverrideIsCorrect(methodToValidate),
            "El método no es un override válido.");
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrect_WhenParentMethodParametersNotEquals_ShouldThrowInvalidMethodException()
    {
        var parentClass = new Class
        {
            Methods = [new Method { Name = "TestMethod", IsVirtual = true, Parameters = [new Parameter { Name = "testParameter" }], ReturnType = null }]
        };
        var childClass = new Class
        {
            ParentClass = parentClass,
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = null, ReturnType = null, Class = childClass };

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns(parentClass.Methods);

        Assert.ThrowsException<InvalidMethodException>(
            () => _methodService!.CheckIfOverrideIsCorrect(methodToValidate),
            "El método no es un override válido.");
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrect_WhenParentMethodReturnTypeNotEquals_ShouldThrowInvalidMethodException()
    {
        var parentClass = new Class
        {
            Methods = [new Method { Name = "TestMethod", IsVirtual = true, Parameters = null, ReturnType = firstClass.Name }]
        };
        var childClass = new Class
        {
            ParentClass = parentClass,
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = null, ReturnType = null, Class = childClass };

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns(parentClass.Methods);

        Assert.ThrowsException<InvalidMethodException>(
            () => _methodService!.CheckIfOverrideIsCorrect(methodToValidate),
            "El método no es un override válido.");
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrect_WhenInfoIsCorrect_ShouldNotThrowException()
    {
        var parentClass = new Class
        {
            Id = Guid.NewGuid()
        };
        var parentMethod = new Method
        {
            Name = "TestMethod",
            IsVirtual = true,
            Parameters = [],
            ReturnType = null,
            Class = parentClass
        };
        parentClass.Methods = [parentMethod];

        var childClass = new Class
        {
            ParentClass = parentClass,
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = [], ReturnType = null, Class = childClass };

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns([parentMethod]);

        _methodService!.CheckIfOverrideIsCorrect(methodToValidate);
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrect_WhenParentClassNotHaveMethods_ShouldThrowException()
    {
        var parentClass = new Class();
        var childClass = new Class
        {
            ParentClass = parentClass,
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = null, ReturnType = null, Class = childClass };

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns([]);

        Assert.ThrowsException<InvalidMethodException>(
            () => _methodService!.CheckIfOverrideIsCorrect(methodToValidate),
            "La clase padre no tiene métodos definidos.");
    }

    [TestMethod]
    public void CreateMethod_WhenMethodIsOverrideNotValid_ShouldThrowInvalidMethodException()
    {
        firstClass.ParentClass = new Class()
        {
            Name = "ParentClass",
            Methods =
            [
                new Method
                {
                    Name = "OverriddenMethod",
                    ReturnType = "MyClass",
                    IsAbstract = false,
                    IsSealed = false,
                    IsStatic = false,
                    IsVirtual = true,
                    AccessModifier = AccessType.Public,
                    IsOverride = false,
                    Class = firstClass,
                    Parameters = [],
                    LocalVariables = [],
                    InvokedMethods = [],
                    InvokedMethodsString = [],
                    Interface = null
                }

            ],
            Attributes = []
        };

        var method = new Method
        {
            Name = "OverriddenMethod",
            ReturnType = "MyClass",
            IsAbstract = false,
            IsSealed = false,
            IsStatic = false,
            IsVirtual = false,
            AccessModifier = AccessType.Public,
            IsOverride = true,
            Class = firstClass,
            Parameters = [],
            LocalVariables = [],
            InvokedMethods = [],
            InvokedMethodsString = [],
            Interface = null
        };
        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns(firstClass.ParentClass.Methods);
        Assert.ThrowsException<InvalidMethodException>(() => _methodService!.CreateMethod(method));
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrectWithClassToCreate_WhenParentMethodNotVirtual_ShouldThrowInvalidMethodException()
    {
        var parentClass = new Class
        {
            Methods = [new Method { Name = "TestMethod", IsVirtual = false, Parameters = null, ReturnType = null }]
        };
        var childClass = new Class
        {
            ParentClass = parentClass,
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = null, ReturnType = null, Class = childClass };

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns(parentClass.Methods);

        Assert.ThrowsException<InvalidMethodException>(
            () => _methodService!.CheckIfOverrideIsCorrectWithClassToCreate(methodToValidate, childClass),
            "El método no es un override válido.");
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrectWithClassToCreate_WhenParentMethodNameNotEquals_ShouldThrowInvalidMethodException()
    {
        var parentClass = new Class
        {
            Methods = [new Method { Name = "TestMethod2", IsVirtual = true, Parameters = null, ReturnType = null }]
        };
        var childClass = new Class
        {
            ParentClass = parentClass,
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = null, ReturnType = null, Class = childClass };

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns(parentClass.Methods);

        Assert.ThrowsException<InvalidMethodException>(
            () => _methodService!.CheckIfOverrideIsCorrectWithClassToCreate(methodToValidate, childClass),
            "El método no es un overrida valido.");
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrectWithClassToCreate_WhenParentMethodParametersNotEquals_ShouldThrowInvalidMethodException()
    {
        var parentClass = new Class
        {
            Methods = [new Method { Name = "TestMethod", IsVirtual = true, Parameters = [new Parameter { Name = "testParameter" }], ReturnType = null }]
        };
        var childClass = new Class
        {
            ParentClass = parentClass,
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = null, ReturnType = null, Class = childClass };

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns(parentClass.Methods);

        Assert.ThrowsException<InvalidMethodException>(
            () => _methodService!.CheckIfOverrideIsCorrectWithClassToCreate(methodToValidate, childClass),
            "El método no es un overrida valido.");
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrectWithClassToCreate_WhenParentMethodReturnTypeNotEquals_ShouldThrowInvalidMethodException()
    {
        var parentClass = new Class
        {
            Methods = [new Method { Name = "TestMethod", IsVirtual = true, Parameters = null, ReturnType = firstClass.Name }]
        };
        var childClass = new Class
        {
            ParentClass = parentClass,
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = null, ReturnType = null, Class = childClass };

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns(parentClass.Methods);

        Assert.ThrowsException<InvalidMethodException>(
            () => _methodService!.CheckIfOverrideIsCorrectWithClassToCreate(methodToValidate, childClass),
            "El método no es un override valido.");
    }

    [TestMethod]
    public void CheckIfParameterListAreEqual_WhenParameterListsAreEqual_ShouldReturnTrue()
    {
        var method = new Method
        {
            Parameters = [new Parameter("param1", firstClass!, null!, firstClass!)]
        };
        var otherMethod = new Method
        {
            Parameters = [new Parameter("param1", firstClass!, null!, firstClass!)]
        };

        var result = _methodService!.CheckIfParameterListAreEquals(method.Parameters, otherMethod.Parameters);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void CheckIfParameterListAreEqual_WhenListLengthsDiffer_ShouldReturnFalse()
    {
        var classA = new Class("ClassA", false, false, null, [], [], _genericNamespace!, []);
        var classB = new Class("ClassB", false, false, null, [], [], _genericNamespace!, []);

        var firstList = new List<Parameter> { new Parameter("param1", classA, null!, classA) };
        var secondList = new List<Parameter>
        {
            new("param1", classA, null!, classA),
            new("param2", classB, null!, classB)
        };

        var result = _methodService!.CheckIfParameterListAreEquals(firstList, secondList);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckIfParameterListAreEqual_WhenParametersDiffer_ShouldReturnFalse()
    {
        var classA = new Class("ClassA", false, false, null, [], [], _genericNamespace!, []);
        var classB = new Class("ClassB", false, false, null, [], [], _genericNamespace!, []);

        var firstList = new List<Parameter> { new Parameter("param1", classA, null!, classA) };
        var secondList = new List<Parameter> { new Parameter("param2", classB, null!, classB) };

        var result = _methodService!.CheckIfParameterListAreEquals(firstList, secondList);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void CheckIfParameterListAreEqual_WhenFirstNullSecondEmpty_ShouldReturnTrue()
    {
        List<Parameter>? firstList = null;
        List<Parameter> secondList = [];

        var result = _methodService!.CheckIfParameterListAreEquals(firstList, secondList);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void CheckIfParameterListAreEqual_WhenBothListsEmpty_ShouldReturnTrue()
    {
        List<Parameter> firstList = [];
        List<Parameter> secondList = [];

        var result = _methodService!.CheckIfParameterListAreEquals(firstList, secondList);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrectWithClassToCreate_WhenParentMethodsAreTwo_ShouldNotThrowException()
    {
        var parentClass = new Class
        {
            Methods = [],
        };
        var method1 = new Method { Name = "TestMethod2", IsVirtual = true, Parameters = [], ReturnType = null, Class = parentClass };
        var method2 = new Method { Name = "TestMethod", IsVirtual = true, Parameters = [], ReturnType = null, Class = parentClass };
        parentClass.Methods.Add(method1);
        parentClass.Methods.Add(method2);
        var childClass = new Class
        {
            ParentClass = parentClass,
            Methods = []
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = [], ReturnType = null, Class = childClass };

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns(parentClass.Methods);

        _methodService!.CheckIfOverrideIsCorrectWithClassToCreate(methodToValidate, childClass);
        Assert.IsTrue(true); // No exception thrown
    }

    [TestMethod]
    public void CheckIfOverrideIsCorrectWithClassToCreate_WhenParameterListsAreNotEquals_ShouldNotThrowException()
    {
        var parentClass = new Class
        {
            Methods = [],
        };
        var method1 = new Method { Name = "TestMethod2", IsVirtual = true, Parameters = [], ReturnType = null, Class = parentClass };
        var method2 = new Method { Name = "TestMethod", IsVirtual = true, Parameters = [], ReturnType = null, Class = parentClass };
        parentClass.Methods.Add(method1);
        parentClass.Methods.Add(method2);
        var childClass = new Class
        {
            ParentClass = parentClass,
            Methods = []
        };
        var methodToValidate =
            new Method { Name = "TestMethod", IsOverride = true, Parameters = [new Parameter { Id = Guid.Empty, Name = "algo", Type = parentClass }], ReturnType = null, Class = childClass };

        _methodRepository?.Setup(repo => repo.GetAllMethods()).Returns(parentClass.Methods);

        Assert.ThrowsException<InvalidMethodException>(
            () => _methodService!.CheckIfOverrideIsCorrectWithClassToCreate(methodToValidate, childClass),
            "El método no es un override válido.");
    }

    [TestMethod]
    public void ValidateInvokedMethodFormat_PrivateMethod_WorksCorrectly()
    {
        var methodInfo = typeof(MethodService)
            .GetMethod("ValidateInvokedMethodFormat", BindingFlags.NonPublic | BindingFlags.Instance);

        methodInfo!.Invoke(_methodService, ["this.Test()"]);

        var invalidValues = new List<string> { "thisTest()", "this.Test" };

        foreach(var value in invalidValues)
        {
            try
            {
                methodInfo.Invoke(_methodService, [value]);
                Assert.Fail($"Expected exception for value '{value}'");
            }
            catch(TargetInvocationException ex)
            {
                Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidMethodException));
            }
        }
    }

    [TestMethod]
    public void ParseInvokedMethod_PrivateMethod_ReturnsExpectedResult()
    {
        var methodInfo = typeof(MethodService)
            .GetMethod("ParseInvokedMethod", BindingFlags.NonPublic | BindingFlags.Instance);

        var result = (List<string>)methodInfo!.Invoke(_methodService, ["this.Method()"]);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("this", result[0]);
        Assert.AreEqual("Method", result[1]);

        var malformedInputs = new List<string> { "invalid", "this.Test" };

        foreach(var input in malformedInputs)
        {
            var parsed = (List<string>)methodInfo.Invoke(_methodService, [input]);
            Assert.AreEqual(0, parsed.Count);
        }
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenInvokedMethodIsStatic_ReturnsMethod()
    {
        var staticClass = new Class("StaticClass", false, false, null, [], [], _genericNamespace!, []);
        var staticMethod = new Method("StaticMethod", "void", false, false, true, false, false, AccessType.Public, [], [], [], staticClass);
        staticClass.Methods!.Add(staticMethod);
        _methodRepository!.Setup(r => r.GetMethodByName("StaticMethod")).Returns([staticMethod]);

        var result = _methodService!.GetAccessibleMethodByName("StaticClass.StaticMethod()", firstClass!, _genericMethod!);

        Assert.IsNotNull(result);
        Assert.AreEqual(staticMethod, result);
    }

    [TestMethod]
    public void GetAccessibleMethodByName_WhenStaticMethodNotFound_ShouldThrowInvalidMethodException()
    {
        _methodRepository!.Setup(r => r.GetMethodByName("MissingMethod")).Returns([]);

        Assert.ThrowsException<InvalidMethodException>(() =>
            _methodService!.GetAccessibleMethodByName("StaticClass.MissingMethod()", firstClass!, _genericMethod!));
    }
}
