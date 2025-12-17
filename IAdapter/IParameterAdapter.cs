using Models.Requests.ParameterRequests;
using Models.Responses.ParameterResponses;
using Parameter = Domain.Parameter;

namespace IAdapter;
public interface IParameterAdapter
{
    public List<GetParameterResponse> GetAllParameters();
    public GetParameterResponse GetParameterById(Guid parameterId);
    public CreateParameterResponse CreateParameter(CreateParameterRequest parameterToCreateRequest);
    public void DeleteParameter(Parameter parameterToDelete);
}
