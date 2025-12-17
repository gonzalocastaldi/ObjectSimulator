using Domain;

namespace IServiceLogic;

public interface IVariableService
{
    public void CreateVariable(Variable variableToCreate);
    public List<Variable> GetAllVariables();
    public Variable GetVariableById(Guid variableId);
    public List<Variable> GetVariablesOfAMethod(Guid methodId);
    public void DeleteVariable(Variable variableToDelete);
    public void UpdateVariable(Variable variableUpdated);
}
