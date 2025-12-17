using Domain;
using Domain.Enums;
using Models.Responses.ParameterResponses;
using Models.Responses.VariableResponses;

namespace Models.Responses.MethodResponses;

public class GetMethodResponse
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string ReturnType { get; set; }
    public required bool IsAbstract { get; set; }
    public required bool IsSealed { get; set; }
    public bool IsStatic { get; set; }
    public bool IsVirtual { get; set; }
    public bool IsOverride { get; set; }
    public required AccessType AccessModifier { get; set; }
    public List<GetParameterResponse>? Parameters { get; set; }
    public List<GetVariableResponse>? LocalVariables { get; set; }
    public List<string?>? InvokedMethods { get; set; }

    public bool AreMethodsEquivalent(Method method, GetMethodResponse response)
    {
        if(method == null || response == null)
        {
            return false;
        }

        return AreBasicPropertiesEquivalent(method, response) &&
               AreParametersEquivalent(method.Parameters ?? [], response.Parameters ?? []) &&
               AreLocalVariablesEquivalent(method.LocalVariables ?? [], response.LocalVariables ?? []) &&
               AreInvokedMethodsEquivalent(method.InvokedMethods ?? [], response.InvokedMethods ?? []);
    }

    private static bool AreBasicPropertiesEquivalent(Method method, GetMethodResponse response)
    {
        return method.Id == response.Id &&
               method.Name == response.Name &&
               method.ReturnType == response.ReturnType &&
               method.IsAbstract == response.IsAbstract &&
               method.IsSealed == response.IsSealed &&
               method.AccessModifier == response.AccessModifier;
    }

    private static bool AreParametersEquivalent(List<Parameter>? methodParameters, List<GetParameterResponse>? responseParameters)
    {
        if(methodParameters == null && responseParameters == null)
        {
            return true;
        }

        if(methodParameters == null || responseParameters == null || methodParameters.Count != responseParameters.Count)
        {
            return false;
        }

        return methodParameters.Zip(responseParameters, (param, resp) =>
            param.Id == resp.Id && param.Name == resp.Name && param.Type?.Name == resp.Type).All(x => x);
    }

    private static bool AreLocalVariablesEquivalent(List<Variable> methodVariables, List<GetVariableResponse> responseVariables)
    {
        if(methodVariables.Count != responseVariables.Count)
        {
            return false;
        }

        return methodVariables.Zip(responseVariables, (variable, resp) =>
            variable.Id == resp.Id && variable.Name == resp.Name && variable.Type?.Name == resp.Type).All(x => x);
    }

    private bool AreInvokedMethodsEquivalent(List<Method> methodInvoked, List<string> responseInvoked)
    {
        if(methodInvoked.Count != responseInvoked.Count)
        {
            return false;
        }

        return methodInvoked.Zip(responseInvoked, (method, invokedName) => method.Name == invokedName).All(x => x);
    }
}
