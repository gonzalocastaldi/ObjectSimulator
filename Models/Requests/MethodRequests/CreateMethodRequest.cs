using Domain;
using Models.Requests.ParameterRequests;
using Models.Requests.VariableRequests;

namespace Models.Requests.MethodRequests;

public class CreateMethodRequest
{
    public required string Name { get; set; }
    public required string ReturnType { get; set; }
    public required bool IsAbstract { get; set; }
    public required bool IsSealed { get; set; }
    public bool IsStatic { get; set; }
    public bool IsVirtual { get; set; }
    public bool IsOverride { get; set; }
    public required string AccessModifier { get; set; }
    public List<CreateParameterRequest>? Parameters { get; set; }
    public List<CreateVariableRequest>? LocalVariables { get; set; }
    public List<string>? InvokedMethods { get; set; }

    public bool AreMethodsEquivalent(Method method, CreateMethodRequest response)
    {
        if(method == null || response == null)
        {
            return false;
        }

        return AreBasicPropertiesEquivalent(method, response) &&
               AreParametersEquivalent(method.Parameters, response.Parameters) &&
               AreLocalVariablesEquivalent(method.LocalVariables, response.LocalVariables) &&
               AreInvokedMethodsEquivalent(method.InvokedMethods, response.InvokedMethods);
    }

    private static bool AreBasicPropertiesEquivalent(Method method, CreateMethodRequest response)
    {
        return method.Name == response.Name &&
               method.ReturnType == response.ReturnType &&
               method.IsAbstract == response.IsAbstract &&
               method.IsSealed == response.IsSealed;
    }

    private static bool AreParametersEquivalent(List<Parameter>? methodParameters, List<CreateParameterRequest>? responseParameters)
    {
        if(methodParameters == null && responseParameters == null)
        {
            return true;
        }

        if(methodParameters == null || responseParameters == null || methodParameters.Count != responseParameters.Count)
        {
            return false;
        }

        return methodParameters.Zip(responseParameters, (param, resp) => param.Name == resp.Name).All(x => x);
    }

    private static bool AreLocalVariablesEquivalent(List<Variable>? methodVariables, List<CreateVariableRequest>? responseVariables)
    {
        if(methodVariables == null && responseVariables == null)
        {
            return true;
        }

        if(methodVariables == null || responseVariables == null || methodVariables.Count != responseVariables.Count)
        {
            return false;
        }

        return methodVariables.Zip(responseVariables, (variable, resp) =>
            variable.Name == resp.Name).All(x => x);
    }

    private bool AreInvokedMethodsEquivalent(List<Method>? methodInvoked, List<string>? responseInvoked)
    {
        if(methodInvoked == null && responseInvoked == null)
        {
            return true;
        }

        if(methodInvoked == null || responseInvoked == null || methodInvoked.Count != responseInvoked.Count)
        {
            return false;
        }

        return methodInvoked.Zip(responseInvoked, (method, resp) =>
            method.Name == resp).All(x => x);
    }
}
