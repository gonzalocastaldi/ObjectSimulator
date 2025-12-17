using Domain;

namespace IDataAccess;

public interface IVariableRepository
{
    public void Add(Variable variable);
    public bool Exists(Guid variableId);
    public List<Variable> GetAllVariables();
    public Variable? GetVariableById(Guid variableId);
    public List<Variable> GetVariablesOfMethod(Guid methodId);
    public void DeleteVariable(Variable variableToDelete);
    public void UpdateVariable(Variable variableUpdated);
}
