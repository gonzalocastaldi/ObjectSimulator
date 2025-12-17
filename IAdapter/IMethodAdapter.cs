using Domain;
using Models.Requests.MethodRequests;
using Models.Responses.MethodResponses;

namespace IAdapter;

public interface IMethodAdapter
{
    public List<GetMethodResponse> GetAllMethods();
    public GetMethodResponse GetMethodById(Guid methodId);
    public CreateMethodResponse CreateMethod(CreateMethodRequest methodToCreateRequest, Guid classId);
    public void DeleteMethod(Guid methodToDeleteId);
    public void UpdateMethod(UpdateMethodRequest updatedMethod, Guid methodToUpdateId);
    public void AddParameter(Guid methodId, Parameter parameter);

    // public void AddInvokedMethods(Method method, List<string> invokedMethodsModel);
    public void AddVariable(Guid methodId, Variable variable);
}
