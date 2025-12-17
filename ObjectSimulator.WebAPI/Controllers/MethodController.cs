using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.MethodRequests;
using Models.Responses.MethodResponses;
using ObjectSimulator.Filters;

namespace ObjectSimulator.Controllers;
[Route("api/v1/methods")]
[ApiController]
[ExceptionFilters]
public class MethodController(IMethodAdapter methodAdapter) : ControllerBase
{
    private readonly IMethodAdapter _methodAdapter = methodAdapter;

    [HttpGet]
    public IActionResult GetAllMethods()
    {
        return Ok(_methodAdapter.GetAllMethods());
    }

    [HttpGet]
    [Route("{methodId:Guid}")]
    public IActionResult GetMethodById([FromRoute] Guid methodId)
    {
        return Ok(_methodAdapter.GetMethodById(methodId));
    }

    [HttpPost]
    [Route("{classId:Guid}")]
    public IActionResult CreateMethod([FromBody] CreateMethodRequest request, [FromRoute] Guid classId)
    {
        CreateMethodResponse response = _methodAdapter.CreateMethod(request, classId);
        return CreatedAtAction(nameof(CreateMethod), new { id = response.Id }, response);
    }

    [HttpDelete]
    [Route("{methodId:Guid}")]
    public IActionResult DeleteMethod([FromRoute] Guid methodId)
    {
        _methodAdapter.DeleteMethod(methodId);
        return Ok("Method deleted correctly.");
    }
}
