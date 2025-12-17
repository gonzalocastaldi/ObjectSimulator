using Domain;
using Domain.CustomExceptions;
using Domain.Enums;
using Attribute = Domain.Attribute;

namespace DomainTest;

[TestClass]
public class AttributeTest
{
    [TestMethod]
    public void Create_WhenInfoIsCorrect_ShouldCreateTheAttribute()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstAttribute = new Attribute("NewAttribute", firstClassCreated, firstClassCreated, AccessType.Public, firstClass, false);

        Assert.AreEqual("NewAttribute", firstAttribute.Name);
    }

    [TestMethod]
    public void Create_WhenAttributeIsCreated_ShouldGenerateUniqueId()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstAttribute = new Attribute("NewAttribute", firstClassCreated, firstClassCreated, AccessType.Public, firstClass, false);

        Assert.AreNotEqual(Guid.Empty, firstAttribute.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttributeException))]
    public void Create_WhenNameIsNullOrEmpty_ShouldThrowInvalidAttributeException()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var invalidNameAttribute = new Attribute(null!, firstClassCreated, firstClassCreated, AccessType.Public, firstClass, false);
        invalidNameAttribute.AttributeValidator();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttributeException))]
    public void Create_WhenTypeIsNull_ShouldThrowInvalidAttributeException()
    {
        _ = new List<Attribute>();
        _ = new List<Method>();
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        var invalidTypeAttribute = new Attribute("Attribute 1", null, firstClass, AccessType.Public, firstClass, false);
        invalidTypeAttribute.AttributeValidator();
    }

    [TestMethod]
    public void Equals_WhenAttributesAreEqual_ShouldReturnTrue()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstAttribute = new Attribute("NewAttribute", firstClassCreated, firstClassCreated, AccessType.Public, firstClass, false);
        var secondAttribute = new Attribute("NewAttribute", firstClassCreated, firstClassCreated, AccessType.Public, firstClass, false);
        firstAttribute.Id = secondAttribute.Id;

        Assert.IsTrue(firstAttribute.Equals(secondAttribute));
    }

    [TestMethod]
    public void Equals_WhenAttributesAreNotEqual_ShouldReturnFalse()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var secondClassCreated = new Class("SecondClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var firstAttribute = new Attribute("NewAttribute", firstClassCreated, firstClassCreated, AccessType.Public, firstClass, false);
        var secondAttribute = new Attribute("NewAttribute", secondClassCreated, firstClassCreated, AccessType.Public, firstClass, false);

        Assert.IsFalse(firstAttribute.Equals(secondAttribute));
    }

    [TestMethod]
    public void Equals_WhenObjectIsNull_ShouldReturnFalse()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var attribute = new Attribute("NewAttribute", firstClassCreated, firstClassCreated, AccessType.Public, firstClassCreated, false);

        Assert.IsFalse(attribute.Equals(null));
    }

    [TestMethod]
    public void Equals_WhenObjectIsDifferentType_ShouldReturnFalse()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var attribute = new Attribute("NewAttribute", firstClassCreated, firstClassCreated, AccessType.Public, firstClassCreated, false);

        Assert.IsFalse(attribute.Equals("Not an Attribute"));
    }

    [TestMethod]
    public void Equals_WhenBothTypesAreNull_ShouldCompareOtherProperties()
    {
        var firstClass = new Class("MyClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var attribute1 = new Attribute("NewAttribute", null, firstClass, AccessType.Public, firstClass, false);
        var attribute2 = new Attribute("NewAttribute", null, firstClass, AccessType.Public, firstClass, false);
        attribute1.Id = attribute2.Id;

        Assert.IsTrue(attribute1.Equals(attribute2));
    }

    [TestMethod]
    public void Equals_WhenOneTypeIsNullAndOtherIsNot_ShouldReturnFalse()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);

        var attribute1 = new Attribute("NewAttribute", null, firstClassCreated, AccessType.Public, firstClassCreated, false);
        var attribute2 = new Attribute("NewAttribute", firstClassCreated, firstClassCreated, AccessType.Public, firstClassCreated, false);
        attribute1.Id = attribute2.Id;

        Assert.IsFalse(attribute1.Equals(attribute2));
        Assert.IsFalse(attribute2.Equals(attribute1));
    }

    [TestMethod]
    public void Create_WithParameterlessConstructor_ShouldCreateAttributeWithDefaultValues()
    {
        var attribute = new Attribute();

        Assert.AreNotEqual(Guid.Empty, attribute.Id);
        Assert.IsNull(attribute.Name);
        Assert.IsNull(attribute.Type);
        Assert.AreEqual(default(AccessType), attribute.AccessModifier);
    }

    [TestMethod]
    public void AttributeValidator_WhenAttributeIsValid_ShouldNotThrowException()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var attribute = new Attribute("ValidName", firstClassCreated, firstClassCreated, AccessType.Public, firstClassCreated, false);

        attribute.AttributeValidator();
    }

    [TestMethod]
    public void Equals_WhenOnlyAccessModifierDiffers_ShouldReturnFalse()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);

        var attribute1 = new Attribute("NewAttribute", firstClassCreated, firstClassCreated, AccessType.Public, firstClassCreated, false);
        var attribute2 = new Attribute("NewAttribute", firstClassCreated, firstClassCreated, AccessType.Private, firstClassCreated, false);
        attribute1.Id = attribute2.Id;

        Assert.IsFalse(attribute1.Equals(attribute2));
    }

    [TestMethod]
    public void SetProperties_AfterConstruction_ShouldUpdateProperties()
    {
        var attribute = new Attribute();
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);

        attribute.Name = "UpdatedName";
        attribute.Type = firstClassCreated;
        attribute.AccessModifier = AccessType.Protected;

        Assert.AreEqual("UpdatedName", attribute.Name);
        Assert.AreEqual(firstClassCreated, attribute.Type);
        Assert.AreEqual(AccessType.Protected, attribute.AccessModifier);
    }

    [TestMethod]
    public void GetHashCode_WhenIsNotImplemented_ShouldThrowNotImplementedException()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var firstAttribute = new Attribute("NewAttribute", firstClassCreated, firstClassCreated, AccessType.Public, firstClassCreated, false);

        Assert.ThrowsException<NotImplementedException>(() => firstAttribute.GetHashCode());
    }

    [TestMethod]
    public void Create_WhenInstanceIsSet_ShouldAssignInstanceCorrectly()
    {
        var instanceClass = new Class("InstanceClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var attribute = new Attribute("TestAttribute", null, instanceClass, AccessType.Public, null, false);

        Assert.AreEqual(instanceClass, attribute.Instance);
    }

    [TestMethod]
    public void Create_WhenInstanceIsNull_ShouldAllowNullInstance()
    {
        var attribute = new Attribute("TestAttribute", null, null, AccessType.Public, null, false);

        Assert.IsNull(attribute.Instance);
    }

    [TestMethod]
    public void Equals_WhenInstancesAreEqual_ShouldReturnTrue()
    {
        var instanceClass = new Class("InstanceClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var attribute1 = new Attribute("TestAttribute", null, instanceClass, AccessType.Public, null, false);
        var attribute2 = new Attribute("TestAttribute", null, instanceClass, AccessType.Public, null, false);
        attribute1.Id = attribute2.Id;

        Assert.IsTrue(attribute1.Equals(attribute2));
    }

    [TestMethod]
    public void Equals_WhenInstancesAreNotEqual_ShouldReturnFalse()
    {
        var instanceClass1 = new Class("InstanceClass1", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var instanceClass2 = new Class("InstanceClass2", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var attribute1 = new Attribute("TestAttribute", null, instanceClass1, AccessType.Public, null, false);
        var attribute2 = new Attribute("TestAttribute", null, instanceClass2, AccessType.Public, null, false);
        attribute1.Id = attribute2.Id;

        Assert.IsFalse(attribute1.Equals(attribute2));
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidAttributeException))]
    public void AttributeValidator_WhenInstanceIsNull_ShouldThrowInvalidAttributeException()
    {
        var attribute = new Attribute("TestAttribute", null, null, AccessType.Public, null, false);

        attribute.AttributeValidator();
    }

    [TestMethod]
    public void AttributeValidator_WhenInstanceIsNotNull_ShouldNotThrowException()
    {
        var instanceClass = new Class("InstanceClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);
        var attribute = new Attribute("TestAttribute", instanceClass, instanceClass, AccessType.Public, null, false);

        attribute.AttributeValidator();
    }
}
