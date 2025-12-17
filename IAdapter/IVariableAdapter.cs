using Models.Requests.VariableRequests;
using Models.Responses.VariableResponses;

namespace IAdapter;

public interface IVariableAdapter
{
    public List<GetVariableResponse> GetAllVariables();
    public GetVariableResponse GetVariableById(Guid variableId);
    public CreateVariableResponse CreateVariable(CreateVariableRequest variableToCreateRequest);
    public void DeleteVariable(Guid variableToDeleteId);
}
