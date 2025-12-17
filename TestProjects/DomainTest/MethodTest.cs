using Domain;
using Domain.CustomExceptions;
using Domain.Enums;
using Parameter = Domain.Parameter;

namespace DomainTest;

[TestClass]
public class MethodTest
{
    [TestMethod]
    public void Create_WhenInfoIsCorrect_ShouldCreateTheMethod()
    {
        var parametersList = new List<Parameter>();
        var variablesList = new List<Variable>();
        var invokedMethodsList = new List<Method>();
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var firstMethod = new Method("MyMethod", "int", false, false, false, false, false, AccessType.Public, parametersList, variablesList, invokedMethodsList, firstClass);

        Assert.AreEqual("MyMethod", firstMethod.Name);
    }

    [TestMethod]
    public void Create_WhenMethodIsCreated_ShouldGenerateUniqueId()
    {
        var parametersList = new List<Parameter>();
        var variablesList = new List<Variable>();
        var invokedMethodsList = new List<Method>();
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var firstMethod = new Method("MyMethod", "int", false, false, false, false, false, AccessType.Public, parametersList, variablesList, invokedMethodsList, firstClass);

        Assert.AreNotEqual(Guid.Empty, firstMethod.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void Create_WhenNameIsNullOrEmpty_ShouldThrowInvalidMethodException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var invalidNameMethod = new Method(null, "int", false, false, false, false, false, AccessType.Public, null, null, null, firstClass);
        invalidNameMethod.MethodValidator();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidMethodException))]
    public void Create_WhenReturnTypeIsNullOrEmpty_ShouldThrowInvalidMethodException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var invalidNameMethod = new Method("Method 1", null, false, false, false, false, false, AccessType.Public, null, null, null, firstClass);
        invalidNameMethod.MethodValidator();
    }

    [TestMethod]
    public void Equals_WhenMethodsAreEquals_ShouldReturnTrue()
    {
        var parametersList = new List<Parameter>();
        var variablesList = new List<Variable>();
        var invokedMethodsList = new List<Method>();
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var firstMethod = new Method("MyMethod", "int", false, false, false, false, false, AccessType.Public, parametersList, variablesList, invokedMethodsList, firstClass);
        var secondMethod = new Method("MyMethod", "int", false, false, false, false, false, AccessType.Public, parametersList, variablesList, invokedMethodsList, firstClass);
        firstMethod.Id = secondMethod.Id;

        Assert.IsTrue(firstMethod.Equals(secondMethod));
    }

    [TestMethod]
    public void Equals_WhenMethodsAreNotEquals_ShouldReturnFalse()
    {
        var parametersList = new List<Parameter>();
        var variablesList = new List<Variable>();
        var invokedMethodsList = new List<Method>();
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var firstMethod = new Method("MyMethod", "int", false, false, false, false, false, AccessType.Public, parametersList, variablesList, invokedMethodsList, firstClass);
        var secondMethod = new Method("MyMethod", "int", false, false, false, false, false, AccessType.Public, parametersList, variablesList, invokedMethodsList, firstClass);

        Assert.IsFalse(firstMethod.Equals(secondMethod));
    }

    [TestMethod]
    public void Create_WithParameterlessConstructor_ShouldCreateMethodWithDefaultValues()
    {
        var method = new Method();

        Assert.IsNotNull(method);
        Assert.AreNotEqual(Guid.Empty, method.Id);
        Assert.IsNull(method.Name);
        Assert.IsNull(method.ReturnType);
        Assert.IsFalse(method.IsAbstract);
        Assert.IsFalse(method.IsSealed);
        Assert.AreEqual(default(AccessType), method.AccessModifier);
        Assert.IsNull(method.Parameters);
        Assert.IsNull(method.LocalVariables);
        Assert.IsNull(method.InvokedMethods);
    }

    [TestMethod]
    public void Equals_WhenObjectIsNull_ShouldReturnFalse()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, null, null, null, firstClass);

        Assert.IsFalse(method.Equals(null));
    }

    [TestMethod]
    public void Equals_WhenObjectIsDifferentType_ShouldReturnFalse()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var method = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, null, null, null, firstClass);

        Assert.IsFalse(method.Equals("Not a Method"));
    }

    [TestMethod]
    public void Equals_WhenNamesAreDifferent_ShouldReturnFalse()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var method1 = new Method("Method1", "void", false, false, false, false, false, AccessType.Public, null, null, null, firstClass);
        var method2 = new Method("Method2", "void", false, false, false, false, false, AccessType.Public, null, null, null, firstClass);
        method1.Id = method2.Id;

        Assert.IsFalse(method1.Equals(method2));
    }

    [TestMethod]
    public void Equals_WhenAccessModifiersAreDifferent_ShouldReturnFalse()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var method1 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, null, null, null, firstClass);
        var method2 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Private, null, null, null, firstClass);
        method1.Id = method2.Id;

        Assert.IsFalse(method1.Equals(method2));
    }

    [TestMethod]
    public void Equals_WhenOneParametersIsNullAndOtherIsNot_ShouldReturnFalse()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var parameters = new List<Parameter> { new Parameter() };
        var method1 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, parameters, null, null, firstClass);
        var method2 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, null, null, null, firstClass);
        method1.Id = method2.Id;

        Assert.IsFalse(method1.Equals(method2));
        Assert.IsFalse(method2.Equals(method1));
    }

    [TestMethod]
    public void Equals_WhenParametersCountDiffers_ShouldReturnFalse()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var parameters1 = new List<Parameter> { new Parameter() };
        var parameters2 = new List<Parameter> { new Parameter(), new Parameter() };
        var method1 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, parameters1, null, null, firstClass);
        var method2 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, parameters2, null, null, firstClass);
        method1.Id = method2.Id;

        Assert.IsFalse(method1.Equals(method2));
    }

    [TestMethod]
    public void Equals_WhenOneLocalVariablesIsNullAndOtherIsNot_ShouldReturnFalse()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var variables = new List<Variable> { new Variable() };
        var method1 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, null, variables, null, firstClass);
        var method2 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, null, null, null, firstClass);
        method1.Id = method2.Id;

        Assert.IsFalse(method1.Equals(method2));
        Assert.IsFalse(method2.Equals(method1));
    }

    [TestMethod]
    public void Equals_WhenLocalVariablesCountDiffers_ShouldReturnFalse()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var variables1 = new List<Variable> { new Variable() };
        var variables2 = new List<Variable> { new Variable(), new Variable() };
        var method1 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, null, variables1, null, firstClass);
        var method2 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, null, variables2, null, firstClass);
        method1.Id = method2.Id;

        Assert.IsFalse(method1.Equals(method2));
    }

    [TestMethod]
    public void Equals_WhenOneReturnTypeIsNullAndOtherIsNot_ShouldReturnFalse()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var method1 = new Method("TestMethod", null, false, false, false, false, false, AccessType.Public, null, null, null, firstClass);
        var method2 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, null, null, null, firstClass);
        method1.Id = method2.Id;

        Assert.IsFalse(method1.Equals(method2));
        Assert.IsFalse(method2.Equals(method1));
    }

    [TestMethod]
    public void Equals_WhenReturnTypesAreDifferent_ShouldReturnFalse()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var method1 = new Method("TestMethod", "void", false, false, false, false, false, AccessType.Public, null, null, null, firstClass);
        var method2 = new Method("TestMethod", "int", false, false, false, false, false, AccessType.Public, null, null, null, firstClass);
        method1.Id = method2.Id;

        Assert.IsFalse(method1.Equals(method2));
    }

    [TestMethod]
    public void SetProperties_AfterConstruction_ShouldUpdateProperties()
    {
        var method = new Method();
        var parameters = new List<Parameter> { new Parameter() };
        var variables = new List<Variable> { new Variable() };
        var invokedMethods = new List<Method> { new Method() };

        method.Name = "UpdatedMethod";
        method.ReturnType = "string";
        method.IsAbstract = true;
        method.IsSealed = true;
        method.AccessModifier = AccessType.Protected;
        method.Parameters = parameters;
        method.LocalVariables = variables;
        method.InvokedMethods = invokedMethods;

        Assert.AreEqual("UpdatedMethod", method.Name);
        Assert.AreEqual("string", method.ReturnType);
        Assert.IsTrue(method.IsAbstract);
        Assert.IsTrue(method.IsSealed);
        Assert.AreEqual(AccessType.Protected, method.AccessModifier);
        Assert.AreSame(parameters, method.Parameters);
        Assert.AreSame(variables, method.LocalVariables);
        Assert.AreSame(invokedMethods, method.InvokedMethods);
    }

    [TestMethod]
    public void MethodValidator_WhenAllPropertiesAreValid_ShouldNotThrowException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var method = new Method("ValidName", "void", false, false, false, false, false, AccessType.Public, [], [], [], firstClass);

        method.MethodValidator(); // Should not throw
    }

    [TestMethod]
    public void GetHashCode_WhenIsNotImplemented_ShouldThrowNotImplementedException()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var parametersList = new List<Parameter>();
        var variablesList = new List<Variable>();
        var invokedMethodsList = new List<Method>();

        var firstMethod = new Method("MyMethod", "int", false, false, false, false, false, AccessType.Public, parametersList, variablesList,
            invokedMethodsList, firstClass);

        Assert.ThrowsException<NotImplementedException>(() => firstMethod.GetHashCode());
    }

    [TestMethod]
    public void Constructor_WithNameReturnTypeAndParameters_ShouldInitializeProperties()
    {
        var methodName = "TestMethod";
        var returnType = "int";
        var parameters = new List<Parameter> { new Parameter() };

        var method = new Method(methodName, returnType, parameters);

        Assert.AreEqual(methodName, method.Name);
        Assert.AreEqual(returnType, method.ReturnType);
        Assert.AreSame(parameters, method.Parameters);
        Assert.AreNotEqual(Guid.Empty, method.Id);
        Assert.IsFalse(method.IsAbstract);
        Assert.IsFalse(method.IsSealed);
        Assert.IsFalse(method.IsStatic);
        Assert.IsFalse(method.IsVirtual);
        Assert.IsFalse(method.IsOverride);
        Assert.AreEqual(default(AccessType), method.AccessModifier);
        Assert.IsNull(method.LocalVariables);
        Assert.IsNull(method.InvokedMethods);
    }

    [TestMethod]
    public void Constructor_WithNameReturnTypeAndNullParameters_ShouldSetParametersToNull()
    {
        var methodName = "TestMethod";
        var returnType = "void";
        List<Parameter>? parameters = null;

        var method = new Method(methodName, returnType, parameters);

        Assert.AreEqual(methodName, method.Name);
        Assert.AreEqual(returnType, method.ReturnType);
        Assert.IsNull(method.Parameters);
        Assert.AreNotEqual(Guid.Empty, method.Id);
        Assert.IsFalse(method.IsAbstract);
        Assert.IsFalse(method.IsSealed);
        Assert.IsFalse(method.IsStatic);
        Assert.IsFalse(method.IsVirtual);
        Assert.IsFalse(method.IsOverride);
        Assert.AreEqual(default(AccessType), method.AccessModifier);
        Assert.IsNull(method.LocalVariables);
        Assert.IsNull(method.InvokedMethods);
    }
}
