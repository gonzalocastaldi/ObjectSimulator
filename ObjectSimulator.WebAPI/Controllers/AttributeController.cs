using Microsoft.AspNetCore.Mvc;
using Models.Requests.AttributeRequests;
using Models.Responses.AttributeResponses;
using ObjectSimulator.Filters;
using IAttributeAdapter = IAdapter.IAttributeAdapter;

namespace ObjectSimulator.Controllers;
[Route("api/v1/attributes")]
[ApiController]
[ExceptionFilters]
public class AttributeController(IAttributeAdapter attributeAdapter) : ControllerBase
{
    private readonly IAttributeAdapter _attributeAdapter = attributeAdapter;

    [HttpGet]
    public IActionResult GetAllAttributes()
    {
        return Ok(_attributeAdapter.GetAllAttributes());
    }

    [HttpGet]
    [Route("{attributeId:Guid}")]
    public IActionResult GetAttributeById([FromRoute] Guid attributeId)
    {
        return Ok(_attributeAdapter.GetAttributeById(attributeId));
    }

    [HttpPost]
    [Route("{classId:Guid}")]
    public IActionResult CreateAttribute([FromBody] CreateAttributeRequest request, [FromRoute] Guid classId)
    {
        CreateAttributeResponse response = _attributeAdapter.CreateAttribute(request, classId);
        return CreatedAtAction(nameof(CreateAttribute), new { id = response.Id }, response);
    }

    [HttpPut]
    [Route("{attributeId:Guid}")]
    public IActionResult UpdateAttribute([FromRoute] Guid attributeId, [FromBody] UpdateAttributeRequest updatedAttribute)
    {
        _attributeAdapter.UpdateAttribute(updatedAttribute, attributeId);
        return Ok("Attribute updated correctly.");
    }

    [HttpDelete]
    [Route("{attributeId:Guid}")]
    public IActionResult DeleteAttribute([FromRoute] Guid attributeId)
    {
        _attributeAdapter.DeleteAttribute(attributeId);
        return Ok("Attribute deleted correctly.");
    }
}
