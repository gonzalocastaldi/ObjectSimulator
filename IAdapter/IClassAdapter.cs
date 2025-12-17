using Domain;
using Models.Requests.ClassRequests;
using Models.Responses.ClassResponses;
using Attribute = Domain.Attribute;

namespace IAdapter;

public interface IClassAdapter
{
    public List<GetClassResponse> GetAllClasses();
    public GetClassResponse GetClassById(Guid classId);
    public CreateClassResponse CreateClass(CreateClassRequest classToCreateRequest);
    public void DeleteClass(Guid classToDeleteId);
    public void UpdateClass(CreateClassRequest updatedClass, Guid classToUpdateId);
    public void AddAttribute(Guid classId, Attribute attribute);
    public void AddMethod(Guid classId, Method method);
}
