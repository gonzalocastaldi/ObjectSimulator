using System.Diagnostics.CodeAnalysis;
using IAdapter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.MethodExecutionRequests;
using Models.Responses.MethodExecutionResponse;
using ObjectSimulator.Filters;
using TransformerReflection;

namespace ObjectSimulator.Controllers;

[Route("api/v1/executions")]
[ApiController]

[ExceptionFilters]
[TypeFilter(typeof(AuthorizationFilters))]
public class MethodExecutionController(IMethodExecutionAdapter methodExecutionAdapter) : ControllerBase
{
    private readonly IMethodExecutionAdapter _methodExecutionAdapter = methodExecutionAdapter;
    private readonly TransformerManager _transformerManager = new TransformerManager();

    [HttpPost]
    [SuppressMessage("CodeQuality", "IDE0060:Remove unused parameter", Justification = "El parametro se está utilizando en AuthorizationFilters")]
    public IActionResult RunExecution([FromBody] ExecutionRequest request, [FromQuery] string format = "text/plain", [FromHeader] Guid apiKey = default)
    {
        ExecutionResponse response = _methodExecutionAdapter.ExecuteMethod(request);
        var transformedResponse = _transformerManager.TransformResponse(response, format);
        return Content(transformedResponse, format);
    }

    [HttpGet("formats")]
    [AllowAnonymous]
    public IActionResult GetAvailableFormats()
    {
        return Ok(_transformerManager.GetAvailableFormats());
    }
}
