using Domain;
using Domain.CustomExceptions;
using Attribute = Domain.Attribute;

namespace DomainTest;

[TestClass]
public class ClassTest
{
    [TestMethod]
    public void Create_WhenInfoIsCorrect_ShouldCreateTheClass()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();

        var firstClass = new Class("firstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);

        Assert.AreEqual("firstClass", firstClass.Name);
    }

    [TestMethod]
    public void Create_WhenClassIsCreated_ShouldGenerateUniqueId()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();

        var firstClass = new Class("firstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);

        Assert.AreNotEqual(Guid.Empty, firstClass.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidClassException))]
    public void Create_WhenNameIsNullOrEmpty_ShouldThrowInvalidClassException()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();

        var firstClass = new Class(null, false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        firstClass.ClassValidator();
    }

    [TestMethod]
    public void GetProperties_WhenClassIsCreated_ShouldReturnCorrectValues()
    {
        var attributes = new List<Attribute>();
        var methods = new List<Method>();
        var parentClass = new Class("ParentClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);

        var testClass = new Class("TestClass", true, false, parentClass, attributes, methods, new Namespace("TestNamespace", null), []);

        Assert.AreEqual("TestClass", testClass.Name);
        Assert.IsTrue(testClass.IsAbstract);
        Assert.IsFalse(testClass.IsSealed);
        Assert.AreEqual(parentClass, testClass.ParentClass);
        Assert.AreEqual(attributes, testClass.Attributes);
        Assert.AreEqual(methods, testClass.Methods);
        Assert.AreNotEqual(Guid.Empty, testClass.Id);
    }

    [TestMethod]
    public void Equals_WhenClassesAreEquals_ShouldReturnTrue()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var secondClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        firstClassCreated.Id = secondClassCreated.Id;

        Assert.IsTrue(firstClassCreated.Equals(secondClassCreated));
    }

    [TestMethod]
    public void Equals_WhenClassesAreNotEquals_ShouldReturnFalse()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);
        var secondClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);

        Assert.IsFalse(firstClassCreated.Equals(secondClassCreated));
    }

    [TestMethod]
    public void Create_WithDefaultConstructor_ShouldCreateClassWithDefaultValues()
    {
        var classObj = new Class();

        Assert.IsNotNull(classObj);
        Assert.AreNotEqual(Guid.Empty, classObj.Id);
        Assert.IsNull(classObj.Name);
        Assert.IsFalse(classObj.IsAbstract);
        Assert.IsFalse(classObj.IsSealed);
        Assert.IsNull(classObj.ParentClass);
        Assert.IsNull(classObj.Attributes);
        Assert.IsNull(classObj.Methods);
    }

    [TestMethod]
    public void Equals_WhenObjectIsNull_ShouldReturnFalse()
    {
        var classObj = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);

        Assert.IsFalse(classObj.Equals(null));
    }

    [TestMethod]
    public void Equals_WhenObjectIsDifferentType_ShouldReturnFalse()
    {
        var classObj = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);

        Assert.IsFalse(classObj.Equals("Not a Class"));
    }

    [TestMethod]
    public void Equals_WhenNamesAreDifferent_ShouldReturnFalse()
    {
        var class1 = new Class("Class1", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var class2 = new Class("Class2", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        class1.Id = class2.Id;

        Assert.IsFalse(class1.Equals(class2));
    }

    [TestMethod]
    public void Equals_WhenIsAbstractDiffers_ShouldReturnFalse()
    {
        var class1 = new Class("TestClass", true, false, null, null, null, new Namespace("TestNamespace", null), []);
        var class2 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        class1.Id = class2.Id;

        Assert.IsFalse(class1.Equals(class2));
    }

    [TestMethod]
    public void Equals_WhenIsSealedDiffers_ShouldReturnFalse()
    {
        var class1 = new Class("TestClass", false, true, null, null, null, new Namespace("TestNamespace", null), []);
        var class2 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        class1.Id = class2.Id;

        Assert.IsFalse(class1.Equals(class2));
    }

    [TestMethod]
    public void Equals_WhenOneParentClassIsNullAndOtherIsNot_ShouldReturnFalse()
    {
        var parentClass = new Class("Parent", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var class1 = new Class("TestClass", false, false, parentClass, null, null, new Namespace("TestNamespace", null), []);
        var class2 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        class1.Id = class2.Id;

        Assert.IsFalse(class1.Equals(class2));
        Assert.IsFalse(class2.Equals(class1));
    }

    [TestMethod]
    public void Equals_WhenParentClassesDiffer_ShouldReturnFalse()
    {
        var parentClass1 = new Class("Parent1", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var parentClass2 = new Class("Parent2", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        var class1 = new Class("TestClass", false, false, parentClass1, null, null, new Namespace("TestNamespace", null), []);
        var class2 = new Class("TestClass", false, false, parentClass2, null, null, new Namespace("TestNamespace", null), []);
        class1.Id = class2.Id;

        Assert.IsFalse(class1.Equals(class2));
    }

    [TestMethod]
    public void Equals_WhenOneAttributesIsNullAndOtherIsNot_ShouldReturnFalse()
    {
        var attributes = new List<Attribute> { new Attribute() };
        var class1 = new Class("TestClass", false, false, null, attributes, null, new Namespace("TestNamespace", null), []);
        var class2 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        class1.Id = class2.Id;

        Assert.IsFalse(class1.Equals(class2));
        Assert.IsFalse(class2.Equals(class1));
    }

    [TestMethod]
    public void Equals_WhenAttributesCountDiffers_ShouldReturnFalse()
    {
        var attributes1 = new List<Attribute> { new Attribute() };
        var attributes2 = new List<Attribute> { new Attribute(), new Attribute() };
        var class1 = new Class("TestClass", false, false, null, attributes1, null, new Namespace("TestNamespace", null), []);
        var class2 = new Class("TestClass", false, false, null, attributes2, null, new Namespace("TestNamespace", null), []);
        class1.Id = class2.Id;

        Assert.IsFalse(class1.Equals(class2));
    }

    [TestMethod]
    public void Equals_WhenOneMethodsIsNullAndOtherIsNot_ShouldReturnFalse()
    {
        var methods = new List<Method> { new Method() };
        var class1 = new Class("TestClass", false, false, null, null, methods, new Namespace("TestNamespace", null), []);
        var class2 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), []);
        class1.Id = class2.Id;

        Assert.IsFalse(class1.Equals(class2));
        Assert.IsFalse(class2.Equals(class1));
    }

    [TestMethod]
    public void Equals_WhenMethodsCountDiffers_ShouldReturnFalse()
    {
        var methods1 = new List<Method> { new Method() };
        var methods2 = new List<Method> { new Method(), new Method() };
        var class1 = new Class("TestClass", false, false, null, null, methods1, new Namespace("TestNamespace", null), []);
        var class2 = new Class("TestClass", false, false, null, null, methods2, new Namespace("TestNamespace", null), []);
        class1.Id = class2.Id;

        Assert.IsFalse(class1.Equals(class2));
    }

    [TestMethod]
    public void ClassValidator_WhenNameIsValid_ShouldNotThrowException()
    {
        var classObj = new Class("ValidName", false, false, null, null, null, new Namespace("TestNamespace", null), []);

        classObj.ClassValidator();
    }

    [TestMethod]
    public void GetHashCode_WhenIsNotImplemented_ShouldThrowNotImplementedException()
    {
        var attributesList = new List<Attribute>();
        var methodsList = new List<Method>();
        var firstClassCreated = new Class("FirstClass", false, false, null, attributesList, methodsList, new Namespace("TestNamespace", null), []);

        Assert.ThrowsException<NotImplementedException>(() => firstClassCreated.GetHashCode());
    }

    [TestMethod]
    public void Create_WhenInterfacesAreSet_ShouldAssignInterfacesCorrectly()
    {
        var interface1 = new Interface("Interface1", null, new Namespace("TestNamespace", null));
        var interface2 = new Interface("Interface2", null, new Namespace("TestNamespace", null));
        var interfaces = new List<Interface> { interface1, interface2 };

        var testClass = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), interfaces);

        Assert.IsNotNull(testClass.Interfaces);
        Assert.AreEqual(2, testClass.Interfaces.Count);
        Assert.AreEqual("Interface1", testClass.Interfaces[0].Name);
        Assert.AreEqual("Interface2", testClass.Interfaces[1].Name);
    }

    [TestMethod]
    public void Create_WhenInterfacesAreNull_ShouldAllowNullInterfaces()
    {
        var testClass = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), null);

        Assert.IsNull(testClass.Interfaces);
    }

    [TestMethod]
    public void Equals_WhenInterfacesAreEqual_ShouldReturnTrue()
    {
        var interface1 = new Interface("Interface1", null, new Namespace("TestNamespace", null));
        var interfaces = new List<Interface> { interface1 };

        var class1 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), interfaces);
        var class2 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), interfaces)
        {
            Id = class1.Id
        };

        Assert.IsTrue(class1.Equals(class2));
    }

    [TestMethod]
    public void Equals_WhenInterfacesAreNotEqual_ShouldReturnFalse()
    {
        var interface1 = new Interface("Interface1", null, new Namespace("TestNamespace", null));
        var interface2 = new Interface("Interface2", null, new Namespace("TestNamespace", null));

        var class1 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), [interface1]);
        var class2 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), [interface2])
        {
            Id = class1.Id
        };

        Assert.IsFalse(class1.Equals(class2));
    }

    [TestMethod]
    public void Equals_WhenOneInterfacesIsNullAndOtherIsNot_ShouldReturnFalse()
    {
        var interface1 = new Interface("Interface1", null, new Namespace("TestNamespace", null));

        var class1 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), [interface1]);
        var class2 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), null)
        {
            Id = class1.Id
        };

        Assert.IsFalse(class1.Equals(class2));
        Assert.IsFalse(class2.Equals(class1));
    }

    [TestMethod]
    public void Equals_WhenInterfacesCountDiffers_ShouldReturnFalse()
    {
        var interface1 = new Interface("Interface1", null, new Namespace("TestNamespace", null));
        var interface2 = new Interface("Interface2", null, new Namespace("TestNamespace", null));

        var class1 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), [interface1]);
        var class2 = new Class("TestClass", false, false, null, null, null, new Namespace("TestNamespace", null), [interface1, interface2])
        {
            Id = class1.Id
        };

        Assert.IsFalse(class1.Equals(class2));
    }
}
