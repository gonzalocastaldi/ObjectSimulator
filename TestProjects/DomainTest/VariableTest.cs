using Domain;
using Domain.CustomExceptions;
using Domain.Enums;

namespace DomainTest;

[TestClass]
public class VariableTest
{
    [TestMethod]
    public void Create_WhenInfoIsCorrect_ShouldCreateTheVariable()
    {
        var attributesList = new List<Domain.Attribute>();
        var methodsList = new List<Method>();
        var firstClass = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var firstVariable = new Variable("myVariable", firstClass, firstClass, firstMethod);

        Assert.AreEqual("myVariable", firstVariable.Name);
    }

    [TestMethod]
    public void Create_WhenVariableIsCreated_ShouldGenerateUniqueId()
    {
        var attributesList = new List<Domain.Attribute>();
        var methodsList = new List<Method>();
        var firstClass = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var firstVariable = new Variable("myVariable", firstClass, firstClass, firstMethod);

        Assert.AreNotEqual(Guid.Empty, firstVariable.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidVariableException))]
    public void Create_WhenNameIsNullOrEmpty_ShouldThrowInvalidVariableException()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var invalidNameVariable = new Variable(null, firstClass, firstClass, firstMethod);
        invalidNameVariable.VariableValidator();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidVariableException))]
    public void Create_WhenTypeIsNull_ShouldThrowInvalidVariableException()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var invalidNameVariable = new Variable("Variable 1", null, firstClass, firstMethod);
        invalidNameVariable.VariableValidator();
    }

    [TestMethod]
    public void Equals_WhenVariablesHaveDifferentIds_ShouldReturnFalse()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var secondClass = new Class("SecondClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var firstVariable = new Variable("myVariable", firstClass, firstClass, firstMethod);
        var secondVariable = new Variable("myVariable", secondClass, secondClass, firstMethod);

        Assert.IsFalse(firstVariable.Equals(secondVariable));
    }

    [TestMethod]
    public void Equals_WhenVariablesAreEqual_ShouldReturnTrue()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var firstVariable = new Variable("myVariable", firstClass, firstClass, firstMethod);
        var secondVariable = new Variable("myVariable", firstClass, firstClass, firstMethod)
        {
            Id = firstVariable.Id
        };

        Assert.IsTrue(firstVariable.Equals(secondVariable));
    }

    [TestMethod]
    public void Create_WithParameterlessConstructor_ShouldCreateVariableWithDefaultValues()
    {
        var variable = new Variable();

        Assert.IsNotNull(variable);
        Assert.AreNotEqual(Guid.Empty, variable.Id);
        Assert.IsNull(variable.Name);
        Assert.IsNull(variable.Type);
    }

    [TestMethod]
    public void SetProperties_AfterConstruction_ShouldUpdateProperties()
    {
        var variable = new Variable();
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);

        variable.Name = "updatedVariable";
        variable.Type = firstClass;

        Assert.AreEqual("updatedVariable", variable.Name);
        Assert.AreSame(firstClass, variable.Type);
    }

    [TestMethod]
    public void Equals_WhenObjectIsNull_ShouldReturnFalse()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var variable = new Variable("myVariable", firstClass, firstClass, firstMethod);

        Assert.IsFalse(variable.Equals(null));
    }

    [TestMethod]
    public void Equals_WhenObjectIsDifferentType_ShouldReturnFalse()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var variable = new Variable("myVariable", firstClass, firstClass, firstMethod);

        Assert.IsFalse(variable.Equals("Not a Variable"));
    }

    [TestMethod]
    public void Equals_WhenNamesAreDifferent_ShouldReturnFalse()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var variable1 = new Variable("variable1", firstClass, firstClass, firstMethod);
        var variable2 = new Variable("variable2", firstClass, firstClass, firstMethod);
        variable2.Id = variable1.Id;

        Assert.IsFalse(variable1.Equals(variable2));
    }

    [TestMethod]
    public void Equals_WhenOneTypeIsNullAndOtherIsNot_ShouldReturnFalse()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var variable1 = new Variable("myVariable", firstClass, firstClass, firstMethod);
        var variable2 = new Variable("myVariable", null, firstClass, firstMethod);
        variable2.Id = variable1.Id;

        Assert.IsFalse(variable1.Equals(variable2));
        Assert.IsFalse(variable2.Equals(variable1));
    }

    [TestMethod]
    public void Equals_WhenBothTypesAreNull_ShouldCompareOtherProperties()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var variable1 = new Variable("myVariable", null, firstClass, firstMethod);
        var variable2 = new Variable("myVariable", null, firstClass, firstMethod);
        variable2.Id = variable1.Id;

        Assert.IsTrue(variable1.Equals(variable2));
    }

    [TestMethod]
    public void GetHashCode_WhenIsNotImplemented_ShouldThrowNotImplementedException()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var firstVariable = new Variable("myVariable", firstClass, firstClass, firstMethod);

        Assert.ThrowsException<NotImplementedException>(() => firstVariable.GetHashCode());
    }

    [TestMethod]
    public void Create_WhenInstanceIsSet_ShouldAssignInstanceCorrectly()
    {
        var instanceClass = new Class("InstanceClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstClass = new Class("FirstClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var variable = new Variable("myVariable", firstClass, instanceClass, firstMethod);

        Assert.AreEqual(instanceClass, variable.Instance);
    }

    [TestMethod]
    public void Create_WhenInstanceIsNull_ShouldAllowNullInstance()
    {
        var firstClass = new Class("FirstClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var variable = new Variable("myVariable", firstClass, null, firstMethod);

        Assert.IsNull(variable.Instance);
    }

    [TestMethod]
    public void Equals_WhenInstancesAreEqual_ShouldReturnTrue()
    {
        var instanceClass = new Class("InstanceClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstClass = new Class("FirstClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var variable1 = new Variable("myVariable", firstClass, instanceClass, firstMethod);
        var variable2 = new Variable("myVariable", firstClass, instanceClass, firstMethod)
        {
            Id = variable1.Id
        };

        Assert.IsTrue(variable1.Equals(variable2));
    }

    [TestMethod]
    public void Equals_WhenInstancesAreNotEqual_ShouldReturnFalse()
    {
        var instanceClass1 = new Class("InstanceClass1", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var instanceClass2 = new Class("InstanceClass2", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstClass = new Class("FirstClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var variable1 = new Variable("myVariable", firstClass, instanceClass1, firstMethod);
        var variable2 = new Variable("myVariable", firstClass, instanceClass2, firstMethod)
        {
            Id = variable1.Id
        };

        Assert.IsFalse(variable1.Equals(variable2));
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidVariableException))]
    public void VariableValidator_WhenInstanceIsNull_ShouldThrowInvalidVariableException()
    {
        var firstClass = new Class("FirstClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var variable = new Variable("myVariable", firstClass, null, firstMethod);

        variable.VariableValidator();
    }

    [TestMethod]
    public void VariableValidator_WhenInstanceIsNotNull_ShouldNotThrowException()
    {
        var firstClass = new Class("FirstClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var variable = new Variable("myVariable", firstClass, firstClass, firstMethod);

        variable.VariableValidator();
    }
}
