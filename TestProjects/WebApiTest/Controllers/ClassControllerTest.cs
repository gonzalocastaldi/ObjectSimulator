using Domain.CustomExceptions;
using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.ClassRequests;
using Models.Responses.ClassResponses;
using Moq;
using ObjectSimulator.Controllers;
using ObjectSimulator.Filters;

namespace WebApiTest.Controllers;

[TestClass]
public class ClassControllerTest
{
    private ClassController? _classController;
    private Mock<IClassAdapter>? _classAdapterMock;
    private ExceptionFilters? _exceptionFilter;

    [TestInitialize]
    public void Initialize()
    {
        _classAdapterMock = new Mock<IClassAdapter>(MockBehavior.Strict);
        _classController = new ClassController(_classAdapterMock.Object);
        _exceptionFilter = new ExceptionFilters();
    }

    [TestMethod]
    public void GetAllClasses_WhenInfoIsCorrect_ShouldReturnOkResult()
    {
        var expectedClasses = new List<GetClassResponse>
        {
            new GetClassResponse
            {
                Id = Guid.NewGuid(),
                Name = "TestClass",
                IsAbstract = false,
                IsSealed = false,
                ParentClass =
                    new GetClassResponse()
                    {
                        Id = Guid.NewGuid(),
                        Name = "ParentClass",
                        IsAbstract = false,
                        IsSealed = false,
                        ParentClass = null,
                        Attributes = [],
                        Methods = [],
                        Namespace = "TestNamespace"
                    },
                Attributes = [],
                Methods = [],
                Namespace = "TestNamespace"
            }
        };

        _classAdapterMock.Setup(c => c.GetAllClasses()).Returns(expectedClasses);

        var result = _classController.GetAllClasses();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedClasses, okResult.Value);
    }

    [TestMethod]
    public void GetAllClasses_WhenInfoIsIncorrect_ShpuldReturnBadRequestResult()
    {
        _classAdapterMock.Setup(c => c.GetAllClasses())
            .Throws(new UnknownAdapterException("Error obteniendo las clases"));

        Assert.ThrowsException<UnknownAdapterException>(_classAdapterMock.Object.GetAllClasses);
    }

    [TestMethod]
    public void CreateClass_WhenInfoIsCorrect_ShouldReturnCreatedResult()
    {
        var request = new CreateClassRequest
        {
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = null,
            Methods = null,
            Namespace = "TestNamespace"
        };
        var expectedResponse = new CreateClassResponse { Id = Guid.NewGuid(), };

        _classAdapterMock.Setup(c => c.CreateClass(request)).Returns(expectedResponse);

        var result = _classController.CreateClass(request);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var createdResult = result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
        Assert.AreEqual(expectedResponse, createdResult.Value);
    }

    [TestMethod]
    public void CreateClass_WhenInfoIsIncorrect_ShouldReturnBadRequestResult()
    {
        var request = new CreateClassRequest
        {
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = null,
            Methods = null,
            Namespace = "TestNamespace"
        };

        _classAdapterMock.Setup(c => c.CreateClass(request))
            .Throws(new UnknownAdapterException("Error creando la clase"));

        Assert.ThrowsException<UnknownAdapterException>(() => _classAdapterMock.Object.CreateClass(request));
    }

    [TestMethod]
    public void GetClassById_WhenClassIdIsValid_ShouldReturnOkResult()
    {
        var classId = Guid.NewGuid();
        var expectedClass = new GetClassResponse
        {
            Id = classId,
            Name = "TestClass",
            IsAbstract = false,
            IsSealed = false,
            ParentClass = null,
            Attributes = [],
            Methods = [],
            Namespace = "TestNamespace"
        };

        _classAdapterMock!.Setup(adapter => adapter.GetClassById(classId)).Returns(expectedClass);

        var result = _classController!.GetClassById(classId);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedClass, okResult.Value);

        _classAdapterMock.Verify(adapter => adapter.GetClassById(classId), Times.Once);
    }

    [TestMethod]
    public void UpdateClass_WhenInfoIsCorrect_ShouldReturnOkMessage()
    {
        var classId = Guid.NewGuid();
        var updatedClass = new CreateClassRequest
        {
            Name = "UpdatedClass",
            IsAbstract = true,
            IsSealed = false,
            ParentClass = null,
            Attributes = null,
            Methods = null,
            Namespace = "UpdatedNamespace"
        };

        _classAdapterMock!.Setup(adapter => adapter.UpdateClass(updatedClass, classId));

        var result = _classController!.UpdateClass(classId, updatedClass);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual("Class updated correctly.", okResult.Value);
        _classAdapterMock.Verify(adapter => adapter.UpdateClass(updatedClass, classId), Times.Once);
    }

    [TestMethod]
    public void UpdateClass_WhenAdapterThrowsException_ShouldThrowException()
    {
        var classId = Guid.NewGuid();
        var updatedClass = new CreateClassRequest
        {
            Name = "UpdatedClass",
            IsAbstract = true,
            IsSealed = false,
            ParentClass = null,
            Attributes = null,
            Methods = null,
            Namespace = "UpdatedNamespace"
        };

        _classAdapterMock!.Setup(adapter => adapter.UpdateClass(updatedClass, classId))
            .Throws(new UnknownAdapterException("Error updating the class"));

        var exception =
            Assert.ThrowsException<UnknownAdapterException>(() => _classController!.UpdateClass(classId, updatedClass));
        Assert.AreEqual("Error updating the class", exception.Message);
        _classAdapterMock.Verify(adapter => adapter.UpdateClass(updatedClass, classId), Times.Once);
    }

    [TestMethod]
    public void DeleteClass_WhenClassIdIsValid_ShouldReturnOkMessage()
    {
        var classId = Guid.NewGuid();

        _classAdapterMock!.Setup(adapter => adapter.DeleteClass(classId));

        var result = _classController!.DeleteClass(classId);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual("Class deleted correctly.", okResult.Value);
        _classAdapterMock.Verify(adapter => adapter.DeleteClass(classId), Times.Once);
    }

    [TestMethod]
    public void DeleteClass_WhenAdapterThrowsException_ShouldThrowException()
    {
        var classId = Guid.NewGuid();

        _classAdapterMock!.Setup(adapter => adapter.DeleteClass(classId))
            .Throws(new UnknownAdapterException("Error deleting the class"));

        var exception = Assert.ThrowsException<UnknownAdapterException>(() => _classController!.DeleteClass(classId));
        Assert.AreEqual("Error deleting the class", exception.Message);
        _classAdapterMock.Verify(adapter => adapter.DeleteClass(classId), Times.Once);
    }
}
