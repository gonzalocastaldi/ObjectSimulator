using Domain.CustomExceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using ObjectSimulator.Filters;
using RouteData = Microsoft.AspNetCore.Routing.RouteData;

namespace WebApiTest.Filters;

[TestClass]
public class ExceptionFiltersTest
{
    [TestMethod]
    public void OnException_InvalidAttributeException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new InvalidAttributeException("Test attribute error message");
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("Ocurrió un error de atributo: Test attribute error message", response.Message);
    }

    [TestMethod]
    public void OnException_InvalidClassException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new InvalidClassException("Test class error message");
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("Ocurrió un error de clase: Test class error message", response.Message);
    }

    [TestMethod]
    public void OnException_InvalidMethodException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(
            new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new InvalidMethodException("Test method error message");
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("Ocurrió un error de método: Test method error message", response.Message);
    }

    [TestMethod]
    public void OnException_InvalidParameterException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new InvalidParameterException("Test parameter error message");
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("Ocurrió un error de parámetro: Test parameter error message", response.Message);
    }

    [TestMethod]
    public void OnException_InvalidVariableException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new InvalidVariableException("Test variable error message");
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("Ocurrió un error de variable: Test variable error message", response.Message);
    }

    [TestMethod]
    public void OnException_ObjectNotFoundException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new ObjectNotFoundException("Object not found");
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(404, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("Objeto no encontrado:Object not found", response.Message);
    }

    [TestMethod]
    public void OnException_RepeatedObjectException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new RepeatedObjectException();
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(409, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("El objeto ya existe", response.Message);
    }

    [TestMethod]
    public void OnException_UnknownAdapterException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new UnknownAdapterException("Test adapter error message");
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(500, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("Ocurrió un error de Adapter: Test adapter error message", response.Message);
    }

    [TestMethod]
    public void OnException_UnknownRepositoryException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new UnknownRepositoryException("Test repository error message");
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(500, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("Ocurrió un error de Repositorio: Test repository error message", response.Message);
    }

    [TestMethod]
    public void OnException_UnknownServiceException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new UnknownServiceException("Test service error message");
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(500, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("Ocurrió un error de Servicio: Test service error message", response.Message);
    }

    [TestMethod]
    public void OnException_ArgumentException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new ArgumentException("Test argument error message");
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("Argumento inválido: Test argument error message", response.Message);
    }

    [TestMethod]
    public void OnException_ArgumentNullException_ReturnsBadRequest()
    {
        var filter = new ExceptionFilters();
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), []);

        context.Exception = new ArgumentNullException("Test argument error message");
        filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(400, result.StatusCode);
        var response = result.Value as ResponseDto;
        Assert.IsNotNull(response);
        Assert.IsFalse(response.ExecutionSuccessful);
        Assert.AreEqual("El argumento no puede ser nulo. Value cannot be null. (Parameter 'Test argument error message')", response.Message);
    }
}
