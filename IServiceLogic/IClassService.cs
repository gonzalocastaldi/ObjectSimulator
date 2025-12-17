using Domain;
using Attribute = Domain.Attribute;

namespace IServiceLogic;

public interface IClassService
{
    public List<Class> GetAllClasses();
    public Class GetClassById(Guid classId);
    public void CreateClass(Class classToCreate);
    public void DeleteClass(Class classToDelete);
    public void UpdateClass(Class updatedClass, Guid classToUpdateId);
    public void AddAttribute(Guid classId, Attribute attribute);
    public void AddMethod(Guid classId, Method method);
    public Class GetClassByName(string className);
}
