using Domain.CustomExceptions;
using Domain.Enums;

namespace Domain;

public class Method
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public string? ReturnType { get; set; }
    public bool IsAbstract { get; set; }
    public bool IsSealed { get; set; }
    public bool IsStatic { get; set; }
    public bool IsVirtual { get; set; }
    public bool IsOverride { get; set; }
    public AccessType AccessModifier { get; set; }
    public List<Parameter>? Parameters { get; set; }
    public List<Variable>? LocalVariables { get; set; }
    public List<Method>? InvokedMethods { get; set; }
    public Class? Class { get; set; }
    public Interface? Interface { get; set; }

    public List<string> InvokedMethodsString { get; set; } = [];

    public Method()
    {
    }

    public Method(string name, string returnType, List<Parameter>? parameters)
    {
        Name = name;
        ReturnType = returnType;
        Parameters = parameters;
    }

    public Method(string name, string returnType, bool isAbstract, bool isSealed, bool isStatic, bool isVirtual, bool isOverride, AccessType accessModifier, List<Parameter>? parameters, List<Variable>? localVariables, List<Method>? invokedMethods, Class? classId)
    {
        Name = name;
        ReturnType = returnType;
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        IsStatic = isStatic;
        IsVirtual = isVirtual;
        IsOverride = isOverride;
        AccessModifier = accessModifier;
        Parameters = parameters;
        LocalVariables = localVariables;
        InvokedMethods = invokedMethods;
        Class = classId;
    }

    public void MethodValidator()
    {
        NameValidation();
        ReturnTypeValidation();
        CheckIfParameterListIsCorrect(this);
    }

    private void NameValidation()
    {
        if(string.IsNullOrEmpty(Name))
        {
            throw new InvalidMethodException("Name is required");
        }
    }

    private void CheckIfParameterListIsCorrect(Method methodToCreate)
    {
        var parameterNames = new HashSet<string>();
        foreach(var parameter in methodToCreate.Parameters!)
        {
            if(parameter.Name != null && !parameterNames.Add(parameter.Name))
            {
                throw new InvalidMethodException("The method cannot have two parameters with the same name.");
            }

            CheckIfPArameterNameIsEmpty(parameter);
        }
    }

    private void CheckIfPArameterNameIsEmpty(Parameter parameter)
    {
        if(string.IsNullOrEmpty(parameter.Name))
        {
            throw new InvalidMethodException("Parameter name is required");
        }
    }

    private void ReturnTypeValidation()
    {
        if(string.IsNullOrEmpty(ReturnType))
        {
            throw new InvalidMethodException("Return type is required");
        }
    }

    public override bool Equals(object? obj)
    {
        if(obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        var other = (Method)obj;
        return Id == other.Id &&
               Name == other.Name &&
               AccessModifier == other.AccessModifier &&
               ((Parameters == null && other.Parameters == null) ||
                (Parameters != null && other.Parameters != null && Parameters.Count == other.Parameters.Count)) &&
               ((LocalVariables == null && other.LocalVariables == null) ||
                (LocalVariables != null && other.LocalVariables != null && LocalVariables.Count == other.LocalVariables.Count)) &&
               ((ReturnType == null && other.ReturnType == null) ||
                (ReturnType != null && other.ReturnType != null && ReturnType == other.ReturnType));
    }

    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }
}
