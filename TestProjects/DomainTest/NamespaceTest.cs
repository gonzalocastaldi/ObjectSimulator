using Domain;
using Domain.CustomExceptions;

namespace DomainTest;

[TestClass]
public class NamespaceTests
{
    [TestMethod]
    public void Constructor_WhenNameAndParentAreProvided_ShouldInitializePropertiesCorrectly()
    {
        var parent = new Namespace("ParentNamespace", null);
        var expectedNamespace = new Namespace("TestNamespace", parent);

        var actualNamespace = new Namespace("TestNamespace", parent);

        Assert.AreEqual(expectedNamespace, actualNamespace);
    }

    [TestMethod]
    public void Constructor_WhenParentIsNull_ShouldInitializePropertiesCorrectly()
    {
        var expectedNamespace = new Namespace("TestNamespace", null);

        var actualNamespace = new Namespace("TestNamespace", null);

        Assert.AreEqual(expectedNamespace, actualNamespace);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidNamespaceException))]
    public void AddNamespace_WhenNamespaceComponentIsNull_ShouldThrowInvalidNamespaceException()
    {
        var namespaceInstance = new Namespace("TestNamespace", null);

        namespaceInstance.AddNamespace(null);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidNamespaceException))]
    public void AddNamespace_WhenNamespaceWithSameNameExists_ShouldThrowInvalidNamespaceException()
    {
        var namespaceInstance = new Namespace("TestNamespace", null);
        var existingNamespace = new Namespace("DuplicateNamespace", null);
        namespaceInstance.AddNamespace(existingNamespace);

        var duplicateNamespace = new Namespace("DuplicateNamespace", null);

        namespaceInstance.AddNamespace(duplicateNamespace);
    }

    [TestMethod]
    public void AddNamespace_WhenNamespaceComponentIsValid_ShouldAddNamespaceSuccessfully()
    {
        var namespaceInstance = new Namespace("TestNamespace", null);
        var validNamespace = new Namespace("ValidNamespace", null);

        namespaceInstance.AddNamespace(validNamespace);

        Assert.AreEqual(1, namespaceInstance.Children.Count);
        Assert.AreEqual("ValidNamespace", namespaceInstance.Children[0].Name);
        Assert.AreEqual(namespaceInstance, namespaceInstance.Children[0].Parent);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidNamespaceException))]
    public void AddClass_WhenClassIsNull_ShouldThrowInvalidNamespaceException()
    {
        var namespaceInstance = new Namespace("TestNamespace", null);

        namespaceInstance.AddClass(null);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidNamespaceException))]
    public void AddClass_WhenClassWithSameNameExists_ShouldThrowInvalidNamespaceException()
    {
        var namespaceInstance = new Namespace("TestNamespace", null);
        var existingClass = new Class { Name = "DuplicateClass" };
        namespaceInstance.AddClass(existingClass);

        var duplicateClass = new Class { Name = "DuplicateClass" };

        namespaceInstance.AddClass(duplicateClass);
    }

    [TestMethod]
    public void AddClass_WhenClassIsValid_ShouldAddClassSuccessfully()
    {
        var namespaceInstance = new Namespace("TestNamespace", null);
        var validClass = new Class { Name = "ValidClass" };

        namespaceInstance.AddClass(validClass);

        Assert.AreEqual(1, namespaceInstance.Classes.Count);
        Assert.AreEqual("ValidClass", namespaceInstance.Classes[0].Name);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidNamespaceException))]
    public void AddInterface_WhenInterfaceIsNull_ShouldThrowInvalidNamespaceException()
    {
        var namespaceInstance = new Namespace("TestNamespace", null);

        namespaceInstance.AddInterface(null);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidNamespaceException))]
    public void AddInterface_WhenInterfaceWithSameNameExists_ShouldThrowInvalidNamespaceException()
    {
        var namespaceInstance = new Namespace("TestNamespace", null);
        var existingInterface = new Interface { Name = "DuplicateInterface" };
        namespaceInstance.AddInterface(existingInterface);

        var duplicateInterface = new Interface { Name = "DuplicateInterface" };

        namespaceInstance.AddInterface(duplicateInterface);
    }

    [TestMethod]
    public void AddInterface_WhenInterfaceIsValid_ShouldAddInterfaceSuccessfully()
    {
        var namespaceInstance = new Namespace("TestNamespace", null);
        var validInterface = new Interface { Name = "ValidInterface" };

        namespaceInstance.AddInterface(validInterface);

        Assert.AreEqual(1, namespaceInstance.Interfaces.Count);
        Assert.AreEqual("ValidInterface", namespaceInstance.Interfaces[0].Name);
    }

    [TestMethod]
    public void Equals_WhenNamespacesAreIdentical_ShouldReturnTrue()
    {
        var parent = new Namespace("ParentNamespace", null);
        var namespace1 = new Namespace("TestNamespace", parent);
        var namespace2 = new Namespace("TestNamespace", parent);

        var areEqual = namespace1.Equals(namespace2);

        Assert.IsTrue(areEqual);
    }

    [TestMethod]
    public void Equals_WhenNamespacesAreDifferent_ShouldReturnFalse()
    {
        var parent1 = new Namespace("ParentNamespace1", null);
        var parent2 = new Namespace("ParentNamespace2", null);
        var namespace1 = new Namespace("TestNamespace1", parent1);
        var namespace2 = new Namespace("TestNamespace2", parent2);

        var areEqual = namespace1.Equals(namespace2);

        Assert.IsFalse(areEqual);
    }

    [TestMethod]
    public void Equals_WhenComparedWithNull_ShouldReturnFalse()
    {
        var namespaceInstance = new Namespace("TestNamespace", null);

        var areEqual = namespaceInstance.Equals(null);

        Assert.IsFalse(areEqual);
    }

    [TestMethod]
    public void GetHashCode_WhenNamespacesAreIdentical_ShouldReturnSameHashCode()
    {
        var parent = new Namespace("ParentNamespace", null);
        var namespace1 = new Namespace("TestNamespace", parent);
        var namespace2 = new Namespace("TestNamespace", parent);

        var hashCode1 = namespace1.GetHashCode();
        var hashCode2 = namespace2.GetHashCode();

        Assert.AreEqual(hashCode1, hashCode2);
    }

    [TestMethod]
    public void GetHashCode_WhenNamespacesAreDifferent_ShouldReturnDifferentHashCodes()
    {
        var parent1 = new Namespace("ParentNamespace1", null);
        var parent2 = new Namespace("ParentNamespace2", null);
        var namespace1 = new Namespace("TestNamespace1", parent1);
        var namespace2 = new Namespace("TestNamespace2", parent2);

        var hashCode1 = namespace1.GetHashCode();
        var hashCode2 = namespace2.GetHashCode();

        Assert.AreNotEqual(hashCode1, hashCode2);
    }
}
