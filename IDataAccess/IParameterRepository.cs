using Domain;

namespace IDataAccess;

public interface IParameterRepository
{
    void Add(Parameter parameter);
    bool Exists(string name);
    List<Parameter> GetAllParameters();
    public void DeleteParameter(Parameter parameterToDelete);
    public Parameter? GetParameterById(Guid parameterId);
    public List<Parameter> GetParametersOfMethod(Guid methodId);
    public void UpdateParameter(Parameter parameterUpdated);
}
