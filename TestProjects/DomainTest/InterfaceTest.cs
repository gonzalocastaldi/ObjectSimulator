using Domain;
using Domain.CustomExceptions;

namespace DomainTest;

[TestClass]
public class InterfaceTest
{
    [TestMethod]
    public void DefaultConstructor_ShouldInitializeId()
    {
        var interface1 = new Interface();

        Assert.IsNotNull(interface1.Id);
        Assert.AreNotEqual(Guid.Empty, interface1.Id);
        Assert.IsNull(interface1.Name);
        Assert.IsNull(interface1.InterfaceMethods);
    }

    [TestMethod]
    public void ParameterizedConstructor_WithNameOnly_ShouldSetNameAndInitializeMethodsList()
    {
        var name = "ITestInterface";
        var methods = new List<Method> { new Method() };

        var interface1 = new Interface(name, methods, new Namespace("TestNamespace", null));

        Assert.IsNotNull(interface1.Id);
        Assert.AreNotEqual(Guid.Empty, interface1.Id);
        Assert.AreEqual(name, interface1.Name);
        Assert.IsNotNull(interface1.InterfaceMethods);
        Assert.AreEqual(1, interface1.InterfaceMethods.Count);
    }

    [TestMethod]
    public void ParameterizedConstructor_WithNameAndMethods_ShouldSetBothProperties()
    {
        var name = "ITestInterface";
        var methods = new List<Method> { new Method(), new Method() };

        var interface1 = new Interface(name, methods, new Namespace("TestNamespace", null));

        Assert.IsNotNull(interface1.Id);
        Assert.AreEqual(name, interface1.Name);
        Assert.AreEqual(methods, interface1.InterfaceMethods);
        Assert.AreEqual(2, interface1.InterfaceMethods.Count);
    }

    [TestMethod]
    public void ParameterizedConstructor_WithNullMethods_ShouldSetNameAndNullMethods()
    {
        var name = "ITestInterface";

        var interface1 = new Interface(name, null, new Namespace("TestNamespace", null));

        Assert.IsNotNull(interface1.Id);
        Assert.AreEqual(name, interface1.Name);
        Assert.IsNull(interface1.InterfaceMethods);
    }

    [TestMethod]
    public void CreateTwoInstances_ShouldHaveDifferentIds()
    {
        var interface1 = new Interface();
        var interface2 = new Interface();

        Assert.AreNotEqual(interface1.Id, interface2.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidInterfaceException))]
    public void InterfaceValidator_WithNullName_ShouldThrowException()
    {
        var interface1 = new Interface();

        interface1.InterfaceValidator();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidInterfaceException))]
    public void InterfaceValidator_WithNullMethods_ShouldThrowException()
    {
        var interface1 = new Interface("IValidName", null, new Namespace("TestNamespace", null));

        interface1.InterfaceValidator();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidInterfaceException))]
    public void InterfaceValidator_WithEmptyMethods_ShouldThrowException()
    {
        var interface1 = new Interface("IValidName", [], new Namespace("TestNamespace", null));

        interface1.InterfaceValidator();
    }

    [TestMethod]
    public void InterfaceValidator_WithValidNameAndMethods_ShouldNotThrowException()
    {
        var interface1 = new Interface("IValidName", [new Method()], new Namespace("TestNamespace", null));

        try
        {
            interface1.InterfaceValidator();
        }
        catch
        {
            Assert.Fail("InterfaceValidator threw an exception with valid name and methods");
        }
    }

    [TestMethod]
    public void Equals_SameIdAndName_ShouldReturnTrue()
    {
        var interface1 = new Interface("ITestInterface", null, new Namespace("TestNamespace", null)) { Id = Guid.NewGuid() };
        var interface2 = new Interface("ITestInterface", null, new Namespace("TestNamespace", null)) { Id = interface1.Id };

        Assert.IsTrue(interface1.Equals(interface2));
    }

    [TestMethod]
    public void Equals_SameIdDifferentName_ShouldReturnFalse()
    {
        var interface1 = new Interface("ITestInterface1", null, new Namespace("TestNamespace", null)) { Id = Guid.NewGuid() };
        var interface2 = new Interface("ITestInterface2", null, new Namespace("TestNamespace", null)) { Id = interface1.Id };

        Assert.IsFalse(interface1.Equals(interface2));
    }

    [TestMethod]
    public void Equals_DifferentIdSameName_ShouldReturnFalse()
    {
        var interface1 = new Interface("ITestInterface", null, new Namespace("TestNamespace", null));
        var interface2 = new Interface("ITestInterface", null, new Namespace("TestNamespace", null));

        Assert.IsFalse(interface1.Equals(interface2));
    }

    [TestMethod]
    public void Equals_NullObject_ShouldReturnFalse()
    {
        var interface1 = new Interface("ITestInterface", null, new Namespace("TestNamespace", null));

        Assert.IsFalse(interface1.Equals(null));
    }

    [TestMethod]
    public void Equals_DifferentType_ShouldReturnFalse()
    {
        var interface1 = new Interface("ITestInterface", null, new Namespace("TestNamespace", null));
        var differentObject = new object();

        Assert.IsFalse(interface1.Equals(differentObject));
    }

    [TestMethod]
    public void Equals_SameInstance_ShouldReturnTrue()
    {
        var interface1 = new Interface("ITestInterface", null, new Namespace("TestNamespace", null));

        Assert.IsTrue(interface1.Equals(interface1));
    }
}
