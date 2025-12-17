using Domain.CustomExceptions;

namespace Domain;

public class Namespace : INamespaceComponent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public Namespace? Parent { get; set; }
    public List<Namespace>? Children { get; set; }
    public List<Class>? Classes { get; set; }
    public List<Interface>? Interfaces { get; set; }

    public Namespace()
    {
    }

    public Namespace(string name, Namespace? parent)
    {
        Name = name;
        Parent = parent ?? null;
        Children = [];
        Classes = [];
        Interfaces = [];
    }

    public void AddNamespace(Namespace namespaceComponent)
    {
        if(namespaceComponent == null)
        {
            throw new InvalidNamespaceException("El namespaceComponent no puede ser nulo.");
        }

        if(Children != null && Children.Any(c => c.Name == namespaceComponent.Name))
        {
            throw new InvalidNamespaceException($"Ya existe un namespace con el nombre '{namespaceComponent.Name}' en este nivel.");
        }

        namespaceComponent.Parent = this;
        Children.Add(namespaceComponent);
    }

    public void AddClass(Class classToAdd)
    {
        if(classToAdd == null)
        {
            throw new InvalidNamespaceException("La clase a agregar no puede ser nula.");
        }

        if(Classes != null && Classes.Any(c => c.Name == classToAdd.Name))
        {
            throw new InvalidNamespaceException($"Ya existe una clase con el nombre '{classToAdd.Name}' en este namespace.");
        }

        Classes.Add(classToAdd);
    }

    public void AddInterface(Interface interfaceToAdd)
    {
        if(interfaceToAdd == null)
        {
            throw new InvalidNamespaceException("La interfaz a agregar no puede ser nula.");
        }

        if(Interfaces != null && Interfaces.Any(i => i.Name == interfaceToAdd.Name))
        {
            throw new InvalidNamespaceException($"Ya existe una interfaz con el nombre '{interfaceToAdd.Name}' en este namespace.");
        }

        Interfaces.Add(interfaceToAdd);
    }

    public override bool Equals(object? obj)
    {
        if(obj is not Namespace otherNamespace)
        {
            return false;
        }

        return Name == otherNamespace.Name &&
               Equals(Parent, otherNamespace.Parent) &&
               Children != null &&
               otherNamespace.Children != null &&
               Children.SequenceEqual(otherNamespace.Children) &&
               Classes != null &&
               otherNamespace.Classes != null &&
               Classes.SequenceEqual(otherNamespace.Classes) &&
               Interfaces != null &&
               otherNamespace.Interfaces != null &&
               Interfaces.SequenceEqual(otherNamespace.Interfaces);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            Name,
            Parent,
            Children.Count,
            Classes.Count,
            Interfaces.Count);
    }

    public void NamespaceValidator()
    {
        NameValidation();
    }

    private void NameValidation()
    {
        if(string.IsNullOrEmpty(Name))
        {
            throw new InvalidNamespaceException("Name is required");
        }
    }
}
