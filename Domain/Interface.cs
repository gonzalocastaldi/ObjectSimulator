using Domain.CustomExceptions;

namespace Domain;

public class Interface
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public List<Method>? InterfaceMethods { get; set; }
    public Namespace? InterfaceNamespace { get; set; }

    public Interface()
    {
    }

    public Interface(string name, List<Method>? interfaceMethods, Namespace interfaceNamespace)
    {
        Name = name;
        InterfaceMethods = interfaceMethods;
        InterfaceNamespace = interfaceNamespace;
    }

    public void InterfaceValidator()
    {
        NameValidation();
        MethodsValidation();
    }

    private void NameValidation()
    {
        if(string.IsNullOrEmpty(Name))
        {
            throw new InvalidInterfaceException("Name is required");
        }
    }

    private void MethodsValidation()
    {
        if(InterfaceMethods == null || InterfaceMethods.Count == 0)
        {
            throw new InvalidInterfaceException("At least one method is required in the interface");
        }
    }

    public override bool Equals(object? obj)
    {
        if(obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        var other = (Interface)obj;
        return Id == other.Id && Name == other.Name;
    }

    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }
}
