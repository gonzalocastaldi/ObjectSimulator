using Domain;

namespace IServiceLogic;

public interface IParameterService
{
    public void CreateParameter(Parameter parameterToCreate);
    public List<Parameter> GetAllParameters();
    public Parameter GetParameterById(Guid parameterId);
    public List<Parameter> GetParametersOfAMethod(Guid methodId);
    public void DeleteParameter(Parameter parameterToDelete);
    public void UpdateParameter(Parameter parameterUpdated);
}
