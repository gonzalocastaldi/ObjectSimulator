using Domain;
namespace IDataAccess;

public interface IClassRepository
{
    public List<Class> GetAllClasses();
    public Class? GetClassById(Guid classId);
    public void CreateClass(Class classToCreate);
    public void DeleteClass(Class classToDelete);
    public Class? GetClassByName(string className);
    public void UpdateClass(Class classUpdated);
    public void UpdateClassWithClassToUpdateId(Class classUpdated, Guid classToUpdateId);
}
