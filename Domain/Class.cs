using Domain.CustomExceptions;

namespace Domain;

public class Class
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public bool IsAbstract { get; set; }
    public bool IsSealed { get; set; }
    public Class? ParentClass { get; set; }
    public List<Attribute>? Attributes { get; set; }
    public List<Method>? Methods { get; set; }
    public List<Interface>? Interfaces { get; set; }
    public List<Class>? ChildClasses { get; set; } = [];
    public Namespace? ClassNamespace { get; set; }

    public Class()
    {
    }

    public Class(string name, bool isAbstract, bool isSealed, Class? parentClass, List<Attribute>? attributes, List<Method>? methods, Namespace classNamespace, List<Interface> interfaces)
    {
        Name = name;
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        ParentClass = parentClass;
        Attributes = attributes;
        Methods = methods;
        ClassNamespace = classNamespace;
        Interfaces = interfaces;
    }

    public void ClassValidator()
    {
        NameValidation();
        NamespaceValidation();
        IsAbstractAndSealedValidation();
    }

    private void IsAbstractAndSealedValidation()
    {
        if(IsAbstract && IsSealed)
        {
            throw new InvalidClassException("A class cannot be both abstract and sealed");
        }
    }

    private void NameValidation()
    {
        if(string.IsNullOrEmpty(Name))
        {
            throw new InvalidClassException("Name is required");
        }
    }

    private void NamespaceValidation()
    {
        if(ClassNamespace == null)
        {
            throw new InvalidClassException("Namespace is required");
        }
    }

    public override bool Equals(object? obj)
    {
        if(obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        var other = (Class)obj;

        if(Id != other.Id || Name != other.Name || IsAbstract != other.IsAbstract || IsSealed != other.IsSealed)
        {
            return false;
        }

        if((ParentClass == null) != (other.ParentClass == null) ||
            (ParentClass != null && ParentClass.Id != other.ParentClass.Id))
        {
            return false;
        }

        if(!AreListsEqual(Attributes, other.Attributes))
        {
            return false;
        }

        if(!AreListsEqual(Methods, other.Methods))
        {
            return false;
        }

        if(!AreListsEqual(Interfaces, other.Interfaces))
        {
            return false;
        }

        return true;
    }

    private static bool AreListsEqual<T>(List<T>? list1, List<T>? list2)
    {
        if(list1 == null && list2 == null)
        {
            return true;
        }

        if(list1 == null || list2 == null || list1.Count != list2.Count)
        {
            return false;
        }

        return list1.SequenceEqual(list2);
    }

    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }
}
