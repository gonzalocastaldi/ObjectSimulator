using Domain;
using Domain.CustomExceptions;
using Domain.Enums;

namespace DomainTest;

[TestClass]
public class ParameterTest
{
    [TestMethod]
    public void Create_WhenInfoIsCorrect_ShouldCreateTheParameter()
    {
        var attributesList = new List<Domain.Attribute>();
        var methodsList = new List<Method>();
        var firstClass = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var firstParameter = new Parameter("myParameter", firstClass, firstMethod, firstClass);

        Assert.AreEqual("myParameter", firstParameter.Name);
    }

    [TestMethod]
    public void Create_WhenParameterIsCreated_ShouldGenerateUniqueId()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var firstParameter = new Parameter("myParameter", firstClass, firstMethod, firstClass);
        Assert.AreNotEqual(Guid.Empty, firstParameter.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidParameterException))]
    public void Create_WhenNameIsNullOrEmpty_ShouldThrowInvalidParameterException()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var invalidNameParameter = new Parameter(null, firstClass, firstMethod, firstClass);
        invalidNameParameter.ParameterValidator();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidParameterException))]
    public void Create_WhenTypeIsNull_ShouldThrowInvalidParameterException()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var invalidTypeParameter = new Parameter("Parameter 1", null, firstMethod, firstClass);
        invalidTypeParameter.ParameterValidator();
    }

    [TestMethod]
    public void Equals_WhenParametersHaveDifferentIds_ShouldReturnFalse()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var secondClass = new Class("SecondClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var firstParameter = new Parameter("myParameter", firstClass, firstMethod, firstClass);
        var secondParameter = new Parameter("myParameter", secondClass, firstMethod, firstClass);

        Assert.IsFalse(firstParameter.Equals(secondParameter));
    }

    [TestMethod]
    public void Equals_WhenParametersAreEqual_ShouldReturnTrue()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var firstParameter = new Parameter("myParameter", firstClass, firstMethod, firstClass);
        var secondParameter = new Parameter("myParameter", firstClass, firstMethod, firstClass)
        {
            Id = firstParameter.Id
        };

        Assert.IsTrue(firstParameter.Equals(secondParameter));
    }

    [TestMethod]
    public void Create_WithParameterlessConstructor_ShouldCreateParameterWithDefaultValues()
    {
        var parameter = new Parameter();
        Assert.IsNotNull(parameter);
        Assert.AreNotEqual(Guid.Empty, parameter.Id);
        Assert.IsNull(parameter.Name);
        Assert.IsNull(parameter.Type);
    }

    [TestMethod]
    public void Equals_WhenObjectIsNull_ShouldReturnFalse()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var parameter = new Parameter("myParameter", firstClass, firstMethod, firstClass);

        Assert.IsFalse(parameter.Equals(null));
    }

    [TestMethod]
    public void Equals_WhenObjectIsDifferentType_ShouldReturnFalse()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var parameter = new Parameter("myParameter", firstClass, firstMethod, firstClass);

        Assert.IsFalse(parameter.Equals("Not a Parameter"));
    }

    [TestMethod]
    public void Equals_WhenNamesAreDifferent_ShouldReturnFalse()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var parameter1 = new Parameter("parameter1", firstClass, firstMethod, firstClass);
        var parameter2 = new Parameter("parameter2", firstClass, firstMethod, firstClass);
        parameter2.Id = parameter1.Id;

        Assert.IsFalse(parameter1.Equals(parameter2));
    }

    [TestMethod]
    public void Equals_WhenOneTypeIsNullAndOtherIsNot_ShouldReturnFalse()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var parameter1 = new Parameter("myParameter", firstClass, firstMethod, firstClass);
        var parameter2 = new Parameter("myParameter", null, firstMethod, firstClass);
        parameter2.Id = parameter1.Id;

        Assert.IsFalse(parameter1.Equals(parameter2));
        Assert.IsFalse(parameter2.Equals(parameter1));
    }

    [TestMethod]
    public void Equals_WhenTypeIdsAreDifferent_ShouldReturnFalse()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var secondClass = new Class("SecondClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        Assert.AreNotEqual(firstClass.Id, secondClass.Id);

        var parameter1 = new Parameter("myParameter", firstClass, firstMethod, firstClass);
        var parameter2 = new Parameter("myParameter", secondClass, firstMethod, firstClass);
        parameter2.Id = parameter1.Id;

        Assert.IsFalse(parameter1.Equals(parameter2));
    }

    [TestMethod]
    public void SetProperties_AfterConstruction_ShouldUpdateProperties()
    {
        var parameter = new Parameter();
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);

        parameter.Name = "updatedParameter";
        parameter.Type = firstClass;

        Assert.AreEqual("updatedParameter", parameter.Name);
        Assert.AreSame(firstClass, parameter.Type);
    }

    [TestMethod]
    public void ParameterValidator_WhenAllParametersValid_ShouldNotThrowException()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);
        var parameter = new Parameter("validParameter", firstClass, firstMethod, firstClass);

        parameter.ParameterValidator();
    }

    [TestMethod]
    public void GetHashCode_WhenIsNotImplemented_ShouldThrowNotImplementedException()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var firstParameter = new Parameter("myParameter", firstClass, firstMethod, firstClass);

        Assert.ThrowsException<NotImplementedException>(() => firstParameter.GetHashCode());
    }

    [TestMethod]
    public void SetInstance_AfterConstruction_ShouldUpdateInstance()
    {
        var instanceClass = new Class("InstanceClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var parameter = new Parameter();

        parameter.Instance = instanceClass;

        Assert.AreEqual(instanceClass, parameter.Instance);
    }

    [TestMethod]
    public void Equals_WhenInstancesAreDifferent_ShouldReturnFalse()
    {
        var firstInstance = new Class("FirstInstance", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var secondInstance = new Class("SecondInstance", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var parameter1 = new Parameter("myParameter", firstClass, firstMethod, firstInstance);
        var parameter2 = new Parameter("myParameter", firstClass, firstMethod, secondInstance);
        parameter2.Id = parameter1.Id;

        Assert.IsFalse(parameter1.Equals(parameter2));
    }

    [TestMethod]
    public void Equals_WhenInstancesAreEqual_ShouldReturnTrue()
    {
        var instanceClass = new Class("InstanceClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var parameter1 = new Parameter("myParameter", firstClass, firstMethod, instanceClass);
        var parameter2 = new Parameter("myParameter", firstClass, firstMethod, instanceClass)
        {
            Id = parameter1.Id
        };

        Assert.IsTrue(parameter1.Equals(parameter2));
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidParameterException))]
    public void ParameterValidator_WhenInstanceIsNull_ShouldThrowInvalidParameterException()
    {
        var firstClass = new Class("FirstClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var firstMethod = new Method("firstMethod", "void", false, false, false, false, false,
            AccessType.Public, [], [], [], firstClass);

        var parameter = new Parameter("myParameter", firstClass, firstMethod, null);

        parameter.ParameterValidator();
    }
}
