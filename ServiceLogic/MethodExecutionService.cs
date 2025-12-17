using System.Text.RegularExpressions;
using Domain;
using Domain.CustomExceptions;
using IServiceLogic;
using Models.Responses.MethodExecutionResponse;

namespace ServiceLogic;

public class MethodExecutionService(IClassService classService, IMethodService methodService) : IMethodExecutionService
{
    private readonly IClassService _classService = classService;
    private readonly IMethodService _methodService = methodService;

    public ExecutionResponse CreateMethodExecution(string referenceType, string objectToCreateType, string referenceMethodToExecute)
    {
        var referenceTypeClass = _classService.GetClassByName(referenceType);
        var objectToCreateTypeClass = _classService.GetClassByName(objectToCreateType);

        if(referenceTypeClass == null || objectToCreateTypeClass == null)
        {
            throw new UnknownServiceException("The class does not exist.");
        }

        if(!referenceMethodToExecute.Contains("(") && !referenceMethodToExecute.Contains(")"))
        {
            throw new InvalidMethodExecutionException("El metodo debe tener parentesis.");
        }

        if(referenceTypeClass.Methods != null)
        {
            var referenceMethodToExecuteMethod = GetReferenceMethodToExecuteMethod(referenceMethodToExecute, objectToCreateTypeClass);
            var methodParameters = referenceMethodToExecute.Split('(')[1].Split(')')[0];
            CheckParametersAreValid(methodParameters, referenceMethodToExecuteMethod);

            if(referenceTypeClass == null)
            {
                throw new UnknownServiceException("referenceTypeClass es null.");
            }

            if(referenceMethodToExecuteMethod == null)
            {
                throw new InvalidMethodExecutionException("referenceMethodToExecuteMethod es null.");
            }

            if(objectToCreateTypeClass == null)
            {
                throw new InvalidMethodExecutionException("objectToCreateTypeClass es null.");
            }

            var methodName = GetMethodName(referenceMethodToExecute);

            var responseString = referenceTypeClass.Name + "." + referenceMethodToExecuteMethod.Name + "(" + GetMethodParameters(referenceMethodToExecuteMethod) + ")"
                + " -> " + (CheckIfClassHasMethod(objectToCreateTypeClass, methodName) ? objectToCreateTypeClass.Name : referenceTypeClass.Name) + "." + referenceMethodToExecuteMethod.Name + "(" + GetParameterTypes(referenceMethodToExecute) + ")";

            responseString += "\n" + GenerateExecutionResponse(referenceMethodToExecuteMethod, objectToCreateTypeClass);
            var response = new ExecutionResponse()
            {
                Response = responseString,
            };
            return response;
        }
        else
        {
            throw new InvalidMethodExecutionException("El metodo no existe");
        }
    }

    private Method GetReferenceMethodToExecuteMethod(string referenceMethodToExecute, Class objectToCreateTypeClass)
    {
        var methodName = referenceMethodToExecute.Split("(")[0];
        var methodParameters = referenceMethodToExecute.Split("(")[1].Split(")")[0];
        var parameterList = new List<string>();
        if(methodParameters != string.Empty)
        {
            parameterList = methodParameters.Split(",").Select(p => p.Trim()).ToList();
        }

        var toReturn = objectToCreateTypeClass.Methods!
    .FirstOrDefault(m => m.Name == methodName);

        if(toReturn == null && objectToCreateTypeClass.ParentClass != null)
        {
            toReturn = objectToCreateTypeClass.ParentClass.Methods!
                .FirstOrDefault(m => m.Name == methodName);
        }

        if(toReturn == null)
        {
            throw new InvalidMethodExecutionException(" El metodo no existe en la clase especificada ni en su clase padre .");
        }

        var methodToReturn = _methodService.GetMethodById(toReturn.Id);
        return methodToReturn;
    }

    private string GenerateExecutionResponse(Method referenceMethodToExecuteMethod, Class objectToCreateTypeClass, HashSet<Guid> visitedMethods = null, int indentLevel = 1)
    {
        if(visitedMethods == null)
        {
            visitedMethods = [];
        }

        if(visitedMethods.Contains(referenceMethodToExecuteMethod.Id))
        {
            return string.Empty;
        }

        visitedMethods.Add(referenceMethodToExecuteMethod.Id);

        var result = string.Empty;
        if(referenceMethodToExecuteMethod.InvokedMethods == null || referenceMethodToExecuteMethod.InvokedMethods.Count == 0)
        {
            return result;
        }

        var orderedInvokedMethods = OrderInvokedMethods(referenceMethodToExecuteMethod, objectToCreateTypeClass);

        for(var i = 0; i < referenceMethodToExecuteMethod.InvokedMethodsString.Count; i++)
        {
            var invokedMethodReferenceName = GetFirstPartOfMessageBeforeDot(referenceMethodToExecuteMethod.InvokedMethodsString[i]);
            var invokedMethod = orderedInvokedMethods[i];

            invokedMethod = _methodService.GetMethodById(invokedMethod.Id);
            if(invokedMethod.Class != null)
            {
                result += $"{new string('\t', indentLevel)}{invokedMethodReferenceName}.{invokedMethod.Name}({GetMethodParameters(invokedMethod)})"
                          + $" -> {invokedMethod.Class.Name}.{invokedMethod.Name}({GetMethodParameters(invokedMethod)})\n";

                result += GenerateExecutionResponse(invokedMethod, objectToCreateTypeClass, visitedMethods, indentLevel + 1);
            }
        }

        return result.TrimEnd('\n') + "\n";
    }

    private bool CheckIfClassHasMethod(Class classToCheck, string methodName)
    {
        if(classToCheck == null)
        {
            throw new InvalidMethodExecutionException("The class to check is null.");
        }

        if(classToCheck.Methods == null || classToCheck.Methods.Count == 0)
        {
            return false;
        }

        var method = classToCheck.Methods.FirstOrDefault(m => m.Name == methodName);
        if(method != null)
        {
            return true;
        }

        return false;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0051:Remove unused private members", Justification = "Método reservado para uso futuro.")]
    private Method GetMethodFromInvokedMethods(string methodName, List<Method> invokedMethods)
    {
        if(invokedMethods == null)
        {
            throw new InvalidMethodExecutionException("The invoked methods list is null.");
        }

        var method = invokedMethods.FirstOrDefault(m => m.Name == methodName);
        if(method == null)
        {
            throw new InvalidMethodExecutionException("The method does not exist.");
        }

        return method;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0051:Remove unused private members", Justification = "Método reservado para uso futuro.")]
    private bool CheckIfMethodInvokedItself(Method method)
    {
        if(method.InvokedMethodsString == null || !method.InvokedMethodsString.Any())
        {
            return false;
        }

        foreach(var invokedMethodString in method.InvokedMethodsString)
        {
            var firstPartOfInvokedMethod = GetFirstPartOfMessageBeforeDot(invokedMethodString);
            var methodName = ExtractNameMethod(invokedMethodString);

            if(firstPartOfInvokedMethod == "this" && methodName == method.Name)
            {
                return true;
            }
        }

        return false;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0051:Remove unused private members", Justification = "Método reservado para uso futuro.")]
    private List<string> ObtenerRepeatedMethodNames(List<string> invokedMethodsString, List<Method> invokedMethods)
    {
        var repeatedMethodsNames = new List<string>();
        List<string> methodNames = [];
        foreach(var invokedMethod in invokedMethodsString)
        {
            var methodName = ExtractNameMethod(invokedMethod);
            methodNames.Add(methodName);
        }

        var nameCounts = methodNames
            .GroupBy(name => name)
            .ToDictionary(group => group.Key, group => group.Count());

        var methodCounts = invokedMethods
            .GroupBy(m => m.Name)
            .ToDictionary(group => group.Key, group => group.Count());

        foreach(var pair in nameCounts)
        {
            var name = pair.Key;
            var stringCount = pair.Value;
            var methodCount = methodCounts.ContainsKey(name) ? methodCounts[name] : 0;

            if(stringCount > methodCount)
            {
                repeatedMethodsNames.Add(name);
            }
        }

        return repeatedMethodsNames;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0051:Remove unused private members", Justification = "Método reservado para uso futuro.")]
    private List<string> CheckIfThereIsRepeatedMethodInInvokedMethods(List<string> invokedMethodsString, List<Method> invokedMethods)
    {
        if(invokedMethods == null)
        {
            throw new ArgumentNullException(nameof(invokedMethods), "The invoked methods list cannot be null.");
        }

        var methodNamesInString = invokedMethodsString
            .Select(ExtractNameMethod)
            .GroupBy(name => name)
            .ToDictionary(group => group.Key, group => group.Count());

        var repeatedMethodNames = new List<string>();

        if(invokedMethods.Count == 0)
        {
            repeatedMethodNames.AddRange(methodNamesInString
                .Where(pair => pair.Value > 1)
                .Select(pair => pair.Key));
        }
        else
        {
            var methodNamesInList = invokedMethods
                .GroupBy(method => method.Name)
                .ToDictionary(group => group.Key, group => group.Count());

            foreach(var pair in methodNamesInString)
            {
                var methodName = pair.Key;
                var countInString = pair.Value;
                var countInList = methodNamesInList.ContainsKey(methodName) ? methodNamesInList[methodName] : 0;

                if(countInString > countInList)
                {
                    repeatedMethodNames.Add(methodName);
                }
            }
        }

        return repeatedMethodNames;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0051:Remove unused private members", Justification = "Método reservado para uso futuro.")]
    private int CountMethodNameInInvokedMethods(List<string> invokedMethods, string methodNameToCount)
    {
        var methodNames = new List<string>();
        foreach(var invokedMethod in invokedMethods)
        {
            var methodName = invokedMethod;
            if(methodName != null)
            {
                methodNames.Add(methodName);
            }
        }

        var count = methodNames.Count(m => m == methodNameToCount);

        return count;
    }

    private string ExtractNameMethod(string invokedMethod)
    {
        var match = Regex.Match(invokedMethod, @"\.(\w+)\(.*\)");
        if(match.Success)
        {
            return match.Groups[1].Value;
        }
        else if(!string.IsNullOrEmpty(invokedMethod) && !invokedMethod.Contains("."))
        {
            return invokedMethod;
        }
        else
        {
            throw new ArgumentException("El formato del string no es válido. Se esperaba algo como 'objeto.Metodo()'");
        }
    }

    private List<Method> OrderInvokedMethods(Method referenceMethodToExecuteMethod, Class objectToCreateTypeClass)
    {
        if(referenceMethodToExecuteMethod.Class == null)
        {
            throw new InvalidMethodExecutionException("The method's class is null.");
        }

        if(referenceMethodToExecuteMethod.InvokedMethodsString == null)
        {
            throw new InvalidMethodExecutionException("The method's invoked methods string is null.");
        }

        var referenceClass = _classService.GetClassByName(objectToCreateTypeClass.Name!);
        var orderedInvokedMethods = new List<Method>();

        foreach(var invokedMethod in referenceMethodToExecuteMethod.InvokedMethodsString)
        {
            var method = _methodService.GetAccessibleMethodByName(invokedMethod, referenceClass, referenceMethodToExecuteMethod);
            if(method != null)
            {
                orderedInvokedMethods.Add(method);
            }
        }

        return orderedInvokedMethods;
    }

    private string GetMethodName(string methodSignature)
    {
        var index = methodSignature.IndexOf('(');
        if(index > 0)
        {
            return methodSignature.Substring(0, index);
        }
        else
        {
            throw new ArgumentException("El string no contiene paréntesis.");
        }
    }

    private string GetFirstPartOfMessageBeforeDot(string message)
    {
        var index = message.IndexOf(".");
        if(index == -1)
        {
            return message;
        }

        return message.Substring(0, index);
    }

    private string GetMethodParameters(Method method)
    {
        var parameters = method.Parameters;
        if(parameters == null || parameters.Count == 0)
        {
            return " ";
        }

        var parameterList = new List<string>();
        foreach(var parameter in parameters)
        {
            if(parameter.Name != null)
            {
                if(parameter.Type.Name != null)
                {
                    parameterList.Add(parameter.Type.Name);
                }
            }
        }

        return string.Join(", ", parameterList);
    }

    private void CheckParametersAreValid(string parameters, Method referenceMethod)
    {
        var parametersList = parameters.Split(',')
            .Select(p => p.Contains(":") ? p.Split(':').Last().Trim() : p.Trim())
            .Where(p => !string.IsNullOrEmpty(p))
            .ToArray();

        if(parametersList.Length != referenceMethod.Parameters.Count)
        {
            throw new InvalidMethodExecutionException("El método no tiene la cantidad de parámetros correctos.");
        }

        for(var i = 0; i < parametersList.Length; i++)
        {
            var parameterMethod = referenceMethod.Parameters[i];
            var parameterTypeToCheck = _classService.GetClassByName(parametersList[i]);

            if(parameterTypeToCheck.Name != parameterMethod.Type.Name &&
                (parameterTypeToCheck.ParentClass == null || parameterTypeToCheck.ParentClass.Name != parameterMethod.Type.Name))
            {
                throw new InvalidMethodExecutionException("El método no recibe los parámetros correctos.");
            }
        }
    }

    private string GetParameterTypes(string methodSignature)
    {
        var startIndex = methodSignature.IndexOf('(');
        var endIndex = methodSignature.IndexOf(')');

        if(startIndex < 0 || endIndex < 0 || endIndex <= startIndex)
        {
            throw new ArgumentException("El string no contiene un tipo de parámetro válido.");
        }

        var parametersSection = methodSignature.Substring(startIndex + 1, endIndex - startIndex - 1);
        if(string.IsNullOrWhiteSpace(parametersSection))
        {
            return string.Empty;
        }

        var parameters = parametersSection.Split(',');
        var parameterTypes = new List<string>();

        foreach(var parameter in parameters)
        {
            var typeSeparatorIndex = parameter.IndexOf(':');
            if(typeSeparatorIndex > 0)
            {
                parameterTypes.Add(parameter.Substring(typeSeparatorIndex + 1).Trim());
            }
            else
            {
                parameterTypes.Add(parameter.Trim());
            }
        }

        return string.Join(", ", parameterTypes);
    }
}
