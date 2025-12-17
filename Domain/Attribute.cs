using Domain.CustomExceptions;
using Domain.Enums;

namespace Domain;

public class Attribute
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public Class? Type { get; set; }
    public Class? Instance { get; set; }
    public AccessType AccessModifier { get; set; }
    public bool IsStatic { get; set; }
    public Class? Class { get; set; }

    public Attribute()
    {
    }

    public Attribute(string name, Class type, Class instance, AccessType accessModifier, Class classId, bool isStatic)
    {
        Name = name;
        Type = type;
        Instance = instance;
        AccessModifier = accessModifier;
        Class = classId;
        IsStatic = isStatic;
    }

    public void AttributeValidator()
    {
        NameValidation();
        TypeValidation();
        InstanceValidation();
    }

    private void NameValidation()
    {
        if(string.IsNullOrEmpty(Name))
        {
            throw new InvalidAttributeException("Name is required");
        }
    }

    private void TypeValidation()
    {
        if(Type == null)
        {
            throw new InvalidAttributeException("Type is required");
        }
    }

    private void InstanceValidation()
    {
        if(Instance == null)
        {
            throw new InvalidAttributeException("Instance is required");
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

        var other = (Attribute)obj;
        return Id == other.Id &&
               Name == other.Name &&
               AccessModifier == other.AccessModifier &&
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
