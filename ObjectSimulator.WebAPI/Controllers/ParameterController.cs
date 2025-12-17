using IAdapter;
using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.Filters;

namespace ObjectSimulator.Controllers;

[Route("api/v1/parameters")]
[ApiController]
[ExceptionFilters]
public class ParameterController(IParameterAdapter parameterAdapter) : ControllerBase
{
    private readonly IParameterAdapter _parameterAdapter = parameterAdapter;
    [HttpGet]
    public IActionResult GetAllParameters()
    {
        return Ok(_parameterAdapter.GetAllParameters());
    }

    [HttpGet]
    [Route("{parameterId:Guid}")]
    public IActionResult GetParameterById([FromRoute] Guid parameterId)
    {
        return Ok(_parameterAdapter.GetParameterById(parameterId));
    }
}
