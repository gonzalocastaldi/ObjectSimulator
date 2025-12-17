using Domain;
namespace IDataAccess;

public interface IMethodRepository
{
    void Add(Method method);
    bool Exists(string methodName);
    List<Method> GetAllMethods();
    public void DeleteMethod(Method method);
    public void UpdateMethod(Method methodUpdated);
    public Method? GetMethodById(Guid methodId);
    public List<Method> GetMethodByName(string methodName);
}
