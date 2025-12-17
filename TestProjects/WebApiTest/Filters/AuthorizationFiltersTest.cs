using Domain;
using IServiceLogic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Moq;
using ObjectSimulator.Filters;
using RouteData = Microsoft.AspNetCore.Routing.RouteData;

namespace WebApiTest.Filters;

[TestClass]
public class AuthorizationFiltersTest
{
    [TestMethod]
    public void OnAuthorization_AllowAnonymous_DoesNotApplyFilter()
    {
        var apiKeyServiceMock = new Mock<IApiKeyService>();
        var filter = new AuthorizationFilters(apiKeyServiceMock.Object);
        var context = new AuthorizationFilterContext(
            new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor
            {
                EndpointMetadata = [new AllowAnonymousAttribute()]
            }),
            []);

        filter.OnAuthorization(context);

        Assert.IsNull(context.Result);
    }

    [TestMethod]
    public void OnAuthorization_MissingApiKeyHeader_ReturnsUnauthorized()
    {
        var apiKeyServiceMock = new Mock<IApiKeyService>();
        var filter = new AuthorizationFilters(apiKeyServiceMock.Object);
        var context = new AuthorizationFilterContext(
            new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()),
            []);

        filter.OnAuthorization(context);

        Assert.IsInstanceOfType(context.Result, typeof(UnauthorizedResult));
    }

    [TestMethod]
    public void OnAuthorization_InvalidApiKeyFormat_ReturnsUnauthorized()
    {
        var apiKeyServiceMock = new Mock<IApiKeyService>();
        var filter = new AuthorizationFilters(apiKeyServiceMock.Object);
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["ApiKey"] = "InvalidGuid";
        var context = new AuthorizationFilterContext(
            new ActionContext(httpContext, new RouteData(), new ActionDescriptor()),
            []);

        filter.OnAuthorization(context);

        Assert.IsInstanceOfType(context.Result, typeof(UnauthorizedResult));
    }

    [TestMethod]
    public void OnAuthorization_ValidApiKey_ServiceThrowsException_ReturnsUnauthorized()
    {
        var apiKeyServiceMock = new Mock<IApiKeyService>();
        apiKeyServiceMock
            .Setup(service => service.CheckIfApiKeyIsValid(It.IsAny<ApiKey>()))
            .Throws(new Exception());
        var filter = new AuthorizationFilters(apiKeyServiceMock.Object);
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["ApiKey"] = Guid.NewGuid().ToString();
        var context = new AuthorizationFilterContext(
            new ActionContext(httpContext, new RouteData(), new ActionDescriptor()),
            []);

        filter.OnAuthorization(context);

        Assert.IsInstanceOfType(context.Result, typeof(UnauthorizedResult));
    }

    [TestMethod]
    public void OnAuthorization_ValidApiKey_ServiceValidatesSuccessfully_DoesNotSetResult()
    {
        var apiKeyServiceMock = new Mock<IApiKeyService>();
        apiKeyServiceMock
            .Setup(service => service.CheckIfApiKeyIsValid(It.IsAny<ApiKey>()));
        var filter = new AuthorizationFilters(apiKeyServiceMock.Object);
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["ApiKey"] = Guid.NewGuid().ToString();
        var context = new AuthorizationFilterContext(
            new ActionContext(httpContext, new RouteData(), new ActionDescriptor()),
            []);

        filter.OnAuthorization(context);

        Assert.IsNull(context.Result);
    }
}
