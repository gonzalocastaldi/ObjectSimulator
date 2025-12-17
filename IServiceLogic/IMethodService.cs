using Domain;

namespace IServiceLogic;

public interface IMethodService
{
    public void CreateMethod(Method methodToCreate);
    public void DeleteMethod(Method methodToDelete);
    public void AddParameter(Guid methodId, Parameter parameter);
    public void AddVariable(Guid methodId, Variable variable);
    public void AddInvokedMethod(Method method, Method invokedMethod);
    public void AddInvokedMethods(Method method, Class methodClass, List<string> invokedMethodsModel);
    public Method GetMethodById(Guid methodId);
    public void UpdateMethod(Method methodUpdated);
    public List<Method> GetAllMethods();
    public void ValidateMethod(Method method);
    public Method GetAccessibleMethodByName(string invokedMethod, Class methodClass, Method method);
    public void CheckIfOverrideIsCorrectWithClassToCreate(Method method, Class classToCreate);
}
