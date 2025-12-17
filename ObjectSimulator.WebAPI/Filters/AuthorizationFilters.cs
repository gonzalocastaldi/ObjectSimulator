using Domain;
using IServiceLogic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Attribute = System.Attribute;

namespace ObjectSimulator.Filters;

public class AuthorizationFilters(IApiKeyService apiKeyService) : Attribute, IAuthorizationFilter
{
    private readonly IApiKeyService _apiKeyService = apiKeyService;

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var allowAnonymous = context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any();
        if(allowAnonymous)
        {
            return;
        }

        var apiKeyHeader = context.HttpContext.Request.Headers["ApiKey"].FirstOrDefault();

        if(string.IsNullOrEmpty(apiKeyHeader))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        try
        {
            var apiKey = new ApiKey { Id = Guid.Parse(apiKeyHeader) };
            _apiKeyService.CheckIfApiKeyIsValid(apiKey);
        }
        catch
        {
            context.Result = new UnauthorizedResult();
        }
    }
}
