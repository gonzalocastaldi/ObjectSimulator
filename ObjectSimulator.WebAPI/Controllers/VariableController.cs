using IAdapter;
using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.Filters;

namespace ObjectSimulator.Controllers;

[Route("api/v1/variables")]
[ApiController]
[ExceptionFilters]
public class VariableController(IVariableAdapter variableAdapter) : ControllerBase
{
    private readonly IVariableAdapter _variableAdapter = variableAdapter;

    [HttpGet]
    public IActionResult GetAllVariables()
    {
        return Ok(_variableAdapter.GetAllVariables());
    }

    [HttpGet]
    [Route("{variableId:Guid}")]
    public IActionResult GetVariableById([FromRoute] Guid variableId)
    {
        return Ok(_variableAdapter.GetVariableById(variableId));
    }
}
