using Domain.CustomExceptions;

namespace Domain;

public class Variable
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public Class? Type { get; set; }
    public Class? Instance { get; set; }
    public Method? Method { get; set; }

    public Variable()
    {
    }

    public Variable(string name, Class type, Class instance, Method method)
    {
        Name = name;
        Type = type;
        Instance = instance;
        Method = method;
    }

    public void VariableValidator()
    {
        NameValidation();
        TypeValidation();
        InstanceValidation();
    }

    private void NameValidation()
    {
        if(string.IsNullOrEmpty(Name))
        {
            throw new InvalidVariableException("Name is required");
        }
    }

    private void TypeValidation()
    {
        if(Type == null)
        {
            throw new InvalidVariableException("Type is required");
        }
    }

    private void InstanceValidation()
    {
        if(Instance == null)
        {
            throw new InvalidVariableException("Instance is required");
        }

        if(Instance != Type && Instance.ParentClass != Type)
        {
            throw new InvalidVariableException("The instance must be of the same type as the variable or a parent class of the type.");
        }
    }

    public override bool Equals(object? obj)
    {
        if(obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        var other = (Variable)obj;
        return Id == other.Id &&
               Name == other.Name &&
               ((Type == null && other.Type == null) ||
                (Type != null && other.Type != null && Type.Id == other.Type.Id)) &&
               ((Instance == null && other.Instance == null) ||
                (Instance != null && other.Instance != null && Instance.Id == other.Instance.Id));
    }

    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }
}
