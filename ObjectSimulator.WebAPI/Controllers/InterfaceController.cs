using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.InterfaceRequests;
using Models.Responses.InterfaceResponses;
using ObjectSimulator.Filters;

namespace ObjectSimulator.Controllers;

[Route("api/v1/interfaces")]
[ApiController]
[ExceptionFilters]

public class InterfaceController(IInterfaceAdapter interfaceAdapter) : ControllerBase
{
    private readonly IInterfaceAdapter _interfaceAdapter = interfaceAdapter;

    [HttpGet]
    public IActionResult GetAllInterfaces()
    {
        return Ok(_interfaceAdapter.GetAllInterfaces());
    }

    [HttpGet]
    [Route("{interfaceId:Guid}")]
    public IActionResult GetInterfaceById([FromRoute] Guid interfaceId)
    {
        return Ok(_interfaceAdapter.GetInterfaceById(interfaceId));
    }

    [HttpPost]
    public IActionResult CreateInterface([FromBody] CreateInterfaceRequest request)
    {
        CreateInterfaceResponse response = _interfaceAdapter.CreateInterface(request);
        return CreatedAtAction(nameof(CreateInterface), new { id = response.Id }, response);
    }

    [HttpDelete]
    [Route("{interfaceToDeleteId:Guid}")]
    public IActionResult DeleteInterface([FromRoute] Guid interfaceToDeleteId)
    {
        _interfaceAdapter.DeleteInterface(interfaceToDeleteId);
        return Ok("Interface deleted correctly.");
    }
}
