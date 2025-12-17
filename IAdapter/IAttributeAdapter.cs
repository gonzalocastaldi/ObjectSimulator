using Models.Requests.AttributeRequests;
using Models.Responses.AttributeResponses;

namespace IAdapter;

public interface IAttributeAdapter
{
    public List<GetAttributeResponse> GetAllAttributes();
    public GetAttributeResponse GetAttributeById(Guid attributeId);
    public CreateAttributeResponse CreateAttribute(CreateAttributeRequest attributeToCreateRequest, Guid classId);
    public void DeleteAttribute(Guid attributeToDeleteId);
    public void UpdateAttribute(UpdateAttributeRequest attributeToUpdateRequest, Guid attributeToUpdateId);
}
