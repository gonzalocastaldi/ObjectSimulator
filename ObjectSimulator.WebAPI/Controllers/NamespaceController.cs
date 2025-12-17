using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.NamespaceRequests;
using Models.Responses.NamespaceResponses;
using ObjectSimulator.Filters;

namespace ObjectSimulator.Controllers;

[Route("api/v1/namespaces")]
[ApiController]
[ExceptionFilters]
public class NamespaceController(INamespaceAdapter namespaceAdapter) : ControllerBase
{
    private readonly INamespaceAdapter _namespaceAdapter = namespaceAdapter;

    [HttpPost]
    public IActionResult CreateNamespace([FromBody] CreateNamespaceRequest request)
    {
        CreateNamespaceResponse response = _namespaceAdapter.CreateNamespace(request);
        return CreatedAtAction(nameof(CreateNamespace), new { id = response.Id }, response);
    }

    [HttpGet]
    public IActionResult GetAllNamespaces()
    {
        return Ok(_namespaceAdapter.GetAllNamespaces());
    }

    [HttpGet]
    [Route("{namespaceId:Guid}")]
    public IActionResult GetNamespaceById([FromRoute] Guid namespaceId)
    {
        return Ok(_namespaceAdapter.GetNamespaceById(namespaceId));
    }
}
