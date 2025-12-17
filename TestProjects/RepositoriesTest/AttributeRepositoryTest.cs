using DataAccess.Repositories;
using Domain;
using Domain.CustomExceptions;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Moq;
using Attribute = Domain.Attribute;

namespace RepositoriesTest;

[TestClass]
public class AttributeRepositoryTest
{
    private Guid _id;
    private IQueryable<Attribute>? _data;
    private Mock<DbSet<Attribute>>? _mockSet;
    private Mock<DbContext>? _attributeContextMock;
    private AttributeRepository? _attributeRepository;
    private Attribute? _attribute;

    [TestInitialize]
    public void Initialize()
    {
        _id = Guid.NewGuid();
        _attribute = new Attribute
        {
            Id = _id,
            Name = "TestAttribute",
            Type = null,
            AccessModifier = Domain.Enums.AccessType.Public
        };
        _data = new List<Attribute?>
        {
            _attribute
        }.AsQueryable();
        _mockSet = new Mock<DbSet<Attribute>>();
        _mockSet.As<IQueryable<Attribute>>().Setup(m => m.Provider).Returns(_data.Provider);
        _mockSet.As<IQueryable<Attribute>>().Setup(m => m.Expression).Returns(_data.Expression);
        _mockSet.As<IQueryable<Attribute>>().Setup(m => m.ElementType).Returns(_data.ElementType);
        _mockSet.As<IQueryable<Attribute>>().Setup(m => m.GetEnumerator()).Returns(() => _data.GetEnumerator());
        _attributeContextMock = new Mock<DbContext>();
        _attributeRepository = new AttributeRepository(_attributeContextMock.Object);
        _attributeContextMock.Setup(x => x.Set<Attribute>()).Returns(_mockSet.Object);
    }

    [TestMethod]
    public void Add_ValidAttribute_ShouldAddSuccessfully()
    {
        var attributeToCreate = new Attribute()
        {
            Id = Guid.NewGuid(),
            Name = "ChildClass",
            Type = null,
            AccessModifier = AccessType.Private,
        };

        _mockSet?.Setup(x => x.Find(attributeToCreate.Id)).Returns(attributeToCreate);
        _attributeContextMock?.Setup(x => x.SaveChanges()).Returns(1);

        _attributeRepository?.Add(attributeToCreate);
        var attributeInDb = _attributeContextMock?.Object.Set<Attribute>().Find(attributeToCreate.Id);

        Assert.AreEqual(attributeToCreate, attributeInDb);
    }

    [TestMethod]
    public void AddAttribute_ThrowsUnknownException()
    {
        var attributeToCreate = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            Type = null,
            AccessModifier = AccessType.Public
        };

        _mockSet?.Setup(x => x.Add(It.IsAny<Attribute>())).Throws(new Exception("Unknown exception"));

        Assert.ThrowsException<UnknownRepositoryException>(() => _attributeRepository?.Add(attributeToCreate));
    }

    [TestMethod]
    public void Add_NullAttribute_ShouldThrowArgumentNullException()
    {
        Attribute? attribute = null;

        Assert.ThrowsException<ArgumentNullException>(() => _attributeRepository?.Add(attribute!));
    }

    [TestMethod]
    public void Add_AttributeWithMissingRequiredFieldName_ShouldThrowValidationException()
    {
        var attribute = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = null,
            Type = null,
            AccessModifier = Domain.Enums.AccessType.Public
        };

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeRepository?.Add(attribute));
    }

    [TestMethod]
    public void Add_AttributeWithInvalidAccessModifier_ShouldThrowValidationException()
    {
        var attribute = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            Type = null,
            AccessModifier = (AccessType)999,
        };

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeRepository?.Add(attribute));
    }

    [TestMethod]
    public void Add_AttributeAlreadyExists_ShouldThrowUnknownRepositoryException()
    {
        var attribute = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "TestAttribute",
            Type = null,
            AccessModifier = Domain.Enums.AccessType.Public
        };

        _mockSet?.Setup(x => x.Add(It.IsAny<Attribute>())).Verifiable();

        _attributeContextMock?.Setup(x => x.SaveChanges())
            .Throws(new DbUpdateException("Duplicate key", new Exception("Unique constraint violation")));

        Assert.ThrowsException<UnknownRepositoryException>(() => _attributeRepository!.Add(attribute));
    }

    [TestMethod]
    public void Update_Name_ShouldUpdateSuccessfully()
    {
        _mockSet?.Setup(x => x.Find(_attribute!.Id)).Returns(_attribute);
        _attributeContextMock?.Setup(x => x.SaveChanges()).Returns(1);

        _attribute.Name = "UpdatedName";
        _attributeRepository?.UpdateAttribute(_attribute);
        var attributeInDb = _attributeContextMock?.Object.Set<Attribute>().Find(_attribute.Id);

        Assert.AreEqual("UpdatedName", attributeInDb?.Name);
    }

    [TestMethod]
    public void Update_AttributeWithInvalidData_ShouldThrowValidationException()
    {
        var attribute = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = null,
            Type = null,
            AccessModifier = Domain.Enums.AccessType.Public
        };

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeRepository?.UpdateAttribute(attribute));
    }

    [TestMethod]
    public void Delete_ExistingAttribute_ShouldDeleteSuccessfully()
    {
        _mockSet?.Setup(x => x.Find(_attribute!.Id)).Returns(_attribute);
        _attributeContextMock?.Setup(x => x.SaveChanges()).Returns(1);

        _attributeRepository?.DeleteAttribute(_attribute.Id);
        _mockSet?.Verify(m => m.Remove(It.IsAny<Attribute>()), Times.Once);
    }

    [TestMethod]
    public void DeleteAttribute_ThrowsInvalidRepositoryException()
    {
        _mockSet?.Setup(x => x.Find(_attribute!.Id)).Returns(_attribute);
        _attributeContextMock?.Setup(x => x.SaveChanges()).Throws(new Exception("Database error"));

        Assert.ThrowsException<UnknownRepositoryException>(() => _attributeRepository?.DeleteAttribute(_attribute.Id));
    }

    [TestMethod]
    public void GetAllAttributes_WhenAttributesExist_ShouldReturnListOfAttributes()
    {
        var result = _attributeRepository?.GetAllAttributes();
        Assert.IsTrue(_attribute != null && result != null && result.Contains(_attribute));
    }

    [TestMethod]
    public void GetAllAttributes_WhenNoAttributesExist_ShouldReturnEmptyList()
    {
        _data = new List<Attribute>().AsQueryable();
        _mockSet?.As<IQueryable<Attribute>>().Setup(m => m.Provider).Returns(_data.Provider);
        _mockSet?.As<IQueryable<Attribute>>().Setup(m => m.Expression).Returns(_data.Expression);
        _mockSet?.As<IQueryable<Attribute>>().Setup(m => m.ElementType).Returns(_data.ElementType);
        _mockSet?.As<IQueryable<Attribute>>().Setup(m => m.GetEnumerator()).Returns(() => _data.GetEnumerator());

        var result = _attributeRepository?.GetAllAttributes();
        Assert.IsTrue(result != null && !result.Any());
    }

    [TestMethod]
    public void GetAttributeById_ExistingId_ShouldReturnCorrectAttribute()
    {
        _mockSet?.Setup(x => x.Find(_attribute!.Id)).Returns(_attribute);

        var result = _attributeRepository?.GetAttributeById(_attribute.Id);
        Assert.AreEqual(_attribute, result);
    }

    [TestMethod]
    public void GetAttributeById_NonExistingId_ShouldThrowObjectNotFoundException()
    {
        var nonExistingId = Guid.NewGuid();
        _mockSet?.Setup(x => x.Find(nonExistingId)).Returns((Attribute?)null);

        Assert.ThrowsException<ObjectNotFoundException>(() => _attributeRepository?.GetAttributeById(nonExistingId));
    }

    [TestMethod]
    public void GetAttributeById_InvalidId_ShouldThrowArgumentException()
    {
        var invalidId = Guid.Empty;
        Assert.ThrowsException<ArgumentException>(() => _attributeRepository?.GetAttributeById(invalidId));
    }

    [TestMethod]
    public void Update_NullAttribute_ShouldThrowArgumentNullException()
    {
        Attribute? attribute = null;

        Assert.ThrowsException<NullReferenceException>(() => _attributeRepository!.UpdateAttribute(attribute!));
    }

    [TestMethod]
    public void Update_NonExistentAttribute_ShouldThrowException()
    {
        var nonExistentAttribute = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = "NonExistentAttribute",
            Type = null,
            AccessModifier = AccessType.Public
        };

        _mockSet!.Setup(m => m.Update(nonExistentAttribute)).Throws(new DbUpdateConcurrencyException());

        Assert.ThrowsException<UnknownRepositoryException>(() =>
            _attributeRepository!.UpdateAttribute(nonExistentAttribute));
    }

    [TestMethod]
    public void Update_MultipleProperties_ShouldUpdateSuccessfully()
    {
        var testClass = new Domain.Class("TestClass", false, false, null, [], [], new Namespace("TestNamespace", null), []);

        _mockSet!.Setup(x => x.Find(_attribute!.Id)).Returns(_attribute);
        _attributeContextMock!.Setup(x => x.SaveChanges()).Returns(1);

        _attribute.Name = "UpdatedName";
        _attribute.AccessModifier = AccessType.Private;
        _attribute.Type = testClass;

        _attributeRepository!.UpdateAttribute(_attribute);
        var attributeInDb = _attributeContextMock.Object.Set<Attribute>().Find(_attribute.Id);

        Assert.AreEqual("UpdatedName", attributeInDb?.Name);
        Assert.AreEqual(AccessType.Private, attributeInDb?.AccessModifier);
        Assert.AreEqual(testClass, attributeInDb?.Type);
    }

    [TestMethod]
    public void Delete_WithEmptyGuid_ShouldThrowObjectNotFoundException()
    {
        var emptyGuid = Guid.Empty;

        Assert.ThrowsException<ObjectNotFoundException>(() =>
            _attributeRepository!.DeleteAttribute(emptyGuid));
    }

    [TestMethod]
    public void Delete_NonExistingAttribute_ShouldThrowObjectNotFoundException()
    {
        var nonExistingId = Guid.NewGuid();
        _mockSet!.Setup(x => x.Find(nonExistingId)).Returns((Attribute?)null);

        Assert.ThrowsException<ObjectNotFoundException>(() =>
            _attributeRepository!.DeleteAttribute(nonExistingId));
    }

    [TestMethod]
    public void GetAllAttributes_WithDatabaseException_ShouldThrowUnknownRepositoryException()
    {
        _mockSet!.As<IQueryable<Attribute>>().Setup(m => m.Provider)
            .Throws(new Exception("Database connection error"));

        Assert.ThrowsException<UnknownRepositoryException>(() =>
            _attributeRepository!.GetAllAttributes());
    }

    [TestMethod]
    public void Add_VeryLongAttributeName_ShouldAddSuccessfully()
    {
        var longName = new string('A', 255); // Create a 255 character string
        var attributeWithLongName = new Attribute
        {
            Id = Guid.NewGuid(),
            Name = longName,
            Type = null,
            AccessModifier = AccessType.Public
        };

        _mockSet!.Setup(x => x.Find(attributeWithLongName.Id)).Returns(attributeWithLongName);
        _attributeContextMock!.Setup(x => x.SaveChanges()).Returns(1);

        _attributeRepository!.Add(attributeWithLongName);
        var attributeInDb = _attributeContextMock.Object.Set<Attribute>().Find(attributeWithLongName.Id);

        Assert.AreEqual(longName, attributeInDb?.Name);
    }

    [TestMethod]
    public void CheckIfAttributeAlreadyExists_WhenClassIsNull_ShouldNotThrow()
    {
        var attribute = new Attribute { Name = "Attr", Class = null };

        _attributeRepository!.CheckIfAttributeAlreadyExists(attribute);
    }

    [TestMethod]
    public void CheckIfAttributeAlreadyExists_WhenAttributeExists_ShouldThrowInvalidAttributeException()
    {
        var classEntity = new Class { Id = Guid.NewGuid(), Name = "C" };
        var existingAttribute = new Attribute { Name = "Attr", Class = classEntity };
        var data = new List<Attribute> { existingAttribute }.AsQueryable();

        _mockSet!.As<IQueryable<Attribute>>().Setup(m => m.Provider).Returns(data.Provider);
        _mockSet.As<IQueryable<Attribute>>().Setup(m => m.Expression).Returns(data.Expression);
        _mockSet.As<IQueryable<Attribute>>().Setup(m => m.ElementType).Returns(data.ElementType);
        _mockSet.As<IQueryable<Attribute>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

        var attribute = new Attribute { Id = Guid.NewGuid(), Name = "Attr", Class = new Class { Id = classEntity.Id } };

        Assert.ThrowsException<InvalidAttributeException>(() => _attributeRepository!.CheckIfAttributeAlreadyExists(attribute));
    }
}
