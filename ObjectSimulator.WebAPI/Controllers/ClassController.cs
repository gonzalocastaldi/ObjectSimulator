using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.ClassRequests;
using Models.Responses.ClassResponses;
using ObjectSimulator.Filters;

namespace ObjectSimulator.Controllers;

[Route("api/v1/classes")]
[ApiController]

[ExceptionFilters]
public class ClassController(IClassAdapter classAdapter) : ControllerBase
{
    private readonly IClassAdapter _classAdapter = classAdapter;

    [HttpGet]
    public IActionResult GetAllClasses()
    {
        return Ok(_classAdapter.GetAllClasses());
    }

    [HttpGet]
    [Route("{classId:Guid}")]
    public IActionResult GetClassById([FromRoute] Guid classId)
    {
        return Ok(_classAdapter.GetClassById(classId));
    }

    [HttpPost]
    public IActionResult CreateClass([FromBody] CreateClassRequest request)
    {
        CreateClassResponse response = _classAdapter.CreateClass(request);
        return CreatedAtAction(nameof(CreateClass), new { id = response.Id }, response);
    }

    [HttpPut]
    [Route("{classToUpdateId:Guid}")]
    public IActionResult UpdateClass([FromRoute] Guid classToUpdateId, [FromBody] CreateClassRequest updatedClass)
    {
        _classAdapter.UpdateClass(updatedClass, classToUpdateId);
        return Ok("Class updated correctly.");
    }

    [HttpDelete]
    [Route("{classId:Guid}")]
    public IActionResult DeleteClass([FromRoute] Guid classId)
    {
        _classAdapter.DeleteClass(classId);
        return Ok("Class deleted correctly.");
    }
}
