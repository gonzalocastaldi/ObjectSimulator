using Domain;
using Domain.CustomExceptions;
using Domain.Enums;
using IDataAccess;
using IServiceLogic;
using Attribute = Domain.Attribute;

namespace ServiceLogic;

public class MethodService(IMethodRepository methodRepository, IParameterService parameterService, IVariableService variableService) : IMethodService
{
    private readonly IMethodRepository _methodRepository = methodRepository;
    private readonly IParameterService _parameterService = parameterService;
    private readonly IVariableService _variableService = variableService;

    public void CreateMethod(Method methodToCreate)
    {
        if(methodToCreate.Class == null)
        {
            throw new InvalidMethodException("The method must belong to a class.");
        }

        try
        {
            methodToCreate.MethodValidator();
            CheckIfMethodHasRepeatedVariables(methodToCreate);
            CheckIfMethodHasRepeatedParameters(methodToCreate);
            if(methodToCreate.IsOverride)
            {
                CheckIfOverrideIsCorrect(methodToCreate);
            }

            ValidateMethod(methodToCreate);
            _methodRepository.Add(methodToCreate);
        }
        catch(InvalidMethodException exceptionCaught)
        {
            throw new InvalidMethodException(exceptionCaught.Message);
        }
    }

    public void DeleteMethod(Method methodToDelete)
    {
        try
        {
            if(ValidateIfMethodIsInvoked(methodToDelete))
            {
                throw new InvalidMethodException("El método no se puede eliminar porque está invocado en otro método.");
            }

            _methodRepository.DeleteMethod(methodToDelete);
        }
        catch(InvalidMethodException exceptionCaught)
        {
            throw new InvalidMethodException(exceptionCaught.Message);
        }
    }

    public void AddParameter(Guid methodId, Parameter parameter)
    {
        try
        {
            var methodInRepository = _methodRepository.GetMethodById(methodId);
            CheckIfParameterIsAlreadyAdded(methodInRepository, parameter);

            if(parameter != null && methodInRepository != null)
            {
                methodInRepository.Parameters!.Add(parameter); // en Domain.Method se podria agregar la logica de agregar el parametro a la lista
                _methodRepository.UpdateMethod(methodInRepository);
            }
        }
        catch(InvalidMethodException exceptionCaught)
        {
            throw new InvalidMethodException(exceptionCaught.Message);
        }
    }

    public void AddVariable(Guid methodId, Variable variable)
    {
        try
        {
            var methodInRepository = _methodRepository.GetMethodById(methodId);
            CheckIfVariableIsAlreadyAdded(methodInRepository, variable);

            if(variable != null && methodInRepository != null)
            {
                methodInRepository.LocalVariables!.Add(variable); // en Domain.Method se podria agregar la logica de agregar la variable a la lista
                _methodRepository.UpdateMethod(methodInRepository);
            }
        }
        catch(InvalidMethodException exceptionCaught)
        {
            throw new InvalidMethodException(exceptionCaught.Message);
        }
    }

    public void AddInvokedMethod(Method method, Method invokedMethod)
    {
        try
        {
            if(invokedMethod != null && method != null)
            {
                method.InvokedMethods!.Add(invokedMethod);
                _methodRepository.UpdateMethod(method);
            }
            else
            {
                throw new InvalidMethodException("El método no existe o no tiene métodos invocados.");
            }
        }
        catch(InvalidMethodException exceptionCaught)
        {
            throw new InvalidMethodException(exceptionCaught.Message);
        }
    }

    public Method GetMethodById(Guid methodId)
    {
        Method? methodFound;
        try
        {
            methodFound = _methodRepository.GetMethodById(methodId);
            if(methodFound == null)
            {
                throw new ObjectNotFoundException($"El método con el ID {methodId} no existe.");
            }

            var parameters = _parameterService.GetParametersOfAMethod(methodId);
            methodFound.Parameters = parameters;
            var variables = _variableService.GetVariablesOfAMethod(methodId);
            methodFound.LocalVariables = variables;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }

        return methodFound;
    }

    public List<Method> GetAllMethods()
    {
        try
        {
            var allMethods = _methodRepository.GetAllMethods();

            return allMethods;
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    public void UpdateMethod(Method methodUpdated)
    {
        try
        {
            methodUpdated.MethodValidator();

            _methodRepository.UpdateMethod(methodUpdated);
        }
        catch(InvalidMethodException exceptionCaught)
        {
            throw new InvalidMethodException(exceptionCaught.Message);
        }
        catch(RepeatedObjectException)
        {
            throw new RepeatedObjectException();
        }
        catch(Exception exceptionCaught)
        {
            throw new UnknownServiceException(exceptionCaught.Message);
        }
    }

    private void CheckIfVariableIsAlreadyAdded(Method? method, Variable variable)
    {
        if(method == null)
        {
            throw new InvalidMethodException("El método no existe");
        }

        if(method.LocalVariables!.Any(v => v.Id == variable.Id || v.Name == variable.Name))
        {
            throw new InvalidMethodException("La variable ya está agregada al método.");
        }
    }

    private void CheckIfMethodHasRepeatedVariables(Method? method)
    {
        if(method == null)
        {
            throw new InvalidMethodException("El método no existe");
        }

        if(method.LocalVariables == null || method.LocalVariables.Count == 0)
        {
            return;
        }

        foreach(var variable in method.LocalVariables)
        {
            if(method.LocalVariables.Count(v => v.Name == variable.Name) > 1)
            {
                throw new InvalidMethodException("Existen variables con el mismo nombre en el método.");
            }
        }
    }

    private void CheckIfMethodHasRepeatedParameters(Method? method)
    {
        if(method == null)
        {
            throw new InvalidMethodException("El método no existe");
        }

        if(method.Parameters == null || method.Parameters.Count == 0)
        {
            return;
        }

        foreach(var parameter in method.Parameters)
        {
            if(method.Parameters.Count(p => p.Name == parameter.Name) > 1)
            {
                throw new InvalidMethodException("Existen parametros con el mismo nombre en el método.");
            }
        }
    }

    private void CheckIfParameterIsAlreadyAdded(Method? method, Parameter parameter)
    {
        if(method == null)
        {
            throw new InvalidMethodException("El método no existe.");
        }

        if(method.Parameters == null || method.Parameters.Count == 0)
        {
            return;
        }

        if(method.Parameters!.Any(p => p.Id == parameter.Id || p.Name == parameter.Name))
        {
            throw new InvalidMethodException("El parámetro ya está agregado al método.");
        }
    }

    public void CheckIfOverrideIsCorrect(Method method)
    {
        var isOverrideCorrect = false;

        var parentClassMethods = _methodRepository.GetAllMethods()
            .Where(m => m.Class?.Id == method.Class.ParentClass.Id)
            .ToList();

        if(parentClassMethods == null || parentClassMethods.Count == 0)
        {
            throw new InvalidMethodException("La clase padre no tiene métodos definidos.");
        }

        foreach(var parentClassMethod in parentClassMethods)
        {
            if(parentClassMethod.Name == method.Name &&
               CheckIfParameterListAreEquals(parentClassMethod.Parameters, method.Parameters) &&
               parentClassMethod.ReturnType == method.ReturnType &&
               parentClassMethod.IsVirtual)
            {
                isOverrideCorrect = true;
            }
        }

        if(!isOverrideCorrect)
        {
            throw new InvalidMethodException("El método no es un override válido.");
        }
    }

    public void CheckIfOverrideIsCorrectWithClassToCreate(Method method, Class classToCreate)
    {
        var isOverrideCorrect = false;

        var parentClassMethods = _methodRepository.GetAllMethods()
            .Where(m => m.Class?.Id == classToCreate.ParentClass.Id)
            .ToList();

        if(parentClassMethods == null || parentClassMethods.Count == 0)
        {
            throw new InvalidMethodException("La clase padre no tiene métodos definidos.");
        }

        foreach(var parentClassMethod in parentClassMethods)
        {
            if(parentClassMethod.Name == method.Name &&
               CheckIfParameterListAreEquals(parentClassMethod.Parameters, method.Parameters) &&
               parentClassMethod.ReturnType == method.ReturnType &&
               parentClassMethod.IsVirtual)
            {
                isOverrideCorrect = true;
            }
        }

        if(!isOverrideCorrect)
        {
            throw new InvalidMethodException("El método no es un override válido.");
        }
    }

    public bool CheckIfParameterListAreEquals(List<Parameter>? firstList, List<Parameter>? secondList)
    {
        if((firstList == null && secondList != null && secondList.Count == 0) ||
           (firstList != null && firstList.Count == 0 && secondList == null))
        {
            return true;
        }

        if(firstList.Count != secondList.Count)
        {
            return false;
        }

        for(var i = 0; i < firstList.Count; i++)
        {
            if(firstList[i].Name != secondList[i].Name || firstList[i].Type != secondList[i].Type)
            {
                return false;
            }
        }

        return true;
    }

    public Method? GetAccessibleMethodByName(string invokedMethod, Class methodClass, Method method)
    {
        try
        {
            Method? methodFound = null;
            ValidateInvokedMethodFormat(invokedMethod);
            var parsedInvokedMethod = ParseInvokedMethod(invokedMethod);
            var invokedMethodReference = parsedInvokedMethod[0];
            var invokedMethodName = parsedInvokedMethod[1];

            if(invokedMethodReference == "this")
            {
                methodFound = GetAccessibleMethodFromClass(invokedMethodName, methodClass);
            }
            else if(invokedMethodReference == "base")
            {
                if(methodClass.ParentClass == null)
                {
                    throw new InvalidMethodException("La clase no tiene una clase padre.");
                }

                methodFound = GetAccessibleMethodFromParentClass(methodClass, invokedMethodName);
            }
            else if(methodClass.Attributes != null && CheckIfInvokedMethodIsFromAnAttributeClass(methodClass.Attributes!, invokedMethodReference))
            {
                methodFound = GetAccessibleMethodFromAnAttributeOfClass(methodClass.Attributes!, invokedMethodReference, invokedMethodName);
            }
            else if(methodClass.ParentClass?.Attributes != null && CheckIfInvokedMethodIsFromAnAttributeClass(methodClass.ParentClass.Attributes!, invokedMethodReference))
            {
                methodFound = GetAccessibleMethodFromAnAttributeOfClass(methodClass.ParentClass.Attributes!, invokedMethodReference, invokedMethodName);
            }
            else if(method.Parameters != null && CheckIfInvokedMethodIsFromAParameterOfMethod(method.Parameters!, invokedMethodReference))
            {
                methodFound = GetAccessibleMethodFromAParameterOfMethod(method.Parameters!, invokedMethodReference, invokedMethodName);
            }
            else if(method.LocalVariables != null && CheckIfInvokedMethodIsFromAVariableOfMethod(method.LocalVariables!, invokedMethodReference))
            {
                methodFound = GetAccessibleMethodFromAVariableOfMethod(method.LocalVariables!, invokedMethodReference, invokedMethodName);
            }
            else if(CheckIfInvokedMethodIsStatic(invokedMethodName, invokedMethodReference) != null)
            {
                methodFound = CheckIfInvokedMethodIsStatic(invokedMethodName, invokedMethodReference);
            }
            else
            {
                throw new InvalidMethodException($"No se encontró una referencia válida para el método: {invokedMethod}");
            }

            if(methodFound == null)
            {
                throw new InvalidMethodException($"El método {invokedMethodName} no fue encontrado en la referencia {invokedMethod}");
            }

            return methodFound;
        }
        catch(InvalidMethodException)
        {
            throw;
        }
        catch(Exception e)
        {
            throw new InvalidMethodException($"Error al buscar el método: {e.Message}");
        }
    }

    private Method? CheckIfInvokedMethodIsStatic(string methodName, string className)
    {
        List<Method> methodsFound = _methodRepository.GetMethodByName(methodName);

        foreach(var methodFound in methodsFound)
        {
            if(methodFound != null && methodFound.IsStatic && methodFound.Class?.Name == className)
            {
                return methodFound;
            }
        }

        return null;
    }

    private Method? GetAccessibleMethodFromClass(string invokedMethodName, Class classToGetMethod)
    {
        try
        {
            if(classToGetMethod.Methods == null)
            {
                throw new InvalidMethodException("La clase no tiene métodos definidos.");
            }

            var methodFound = classToGetMethod.Methods.FirstOrDefault(m => m.Name == invokedMethodName);

            if(methodFound == null)
            {
                var parsedInvokedMethod = ParseInvokedMethod(invokedMethodName);
                methodFound = GetAccessibleMethodFromParentClass(classToGetMethod, invokedMethodName);
            }

            if(methodFound != null)
            {
                // methodFound.Class = classToGetMethod;
                return methodFound;
            }

            return null;
        }
        catch(Exception)
        {
            throw;
        }
    }

    private Method? GetAccessibleMethodFromAnAttributeOfClass(List<Attribute> attributes, string attributeName, string invokedMethodName)
    {
        try
        {
            Method methodFound = null;
            foreach(var attribute in attributes)
            {
                if(attribute.Name != null && attribute.Name.Equals(attributeName))
                {
                    methodFound = GetAccessibleMethodFromClass(invokedMethodName, attribute.Instance!);

                    if(methodFound == null && attribute.Type != null)
                    {
                        methodFound = GetAccessibleMethodFromParentClass(attribute.Type!, invokedMethodName);
                    }

                    if(methodFound != null)
                    {
                        return methodFound;
                    }
                }
            }

            return null;
        }
        catch(Exception)
        {
            throw new InvalidMethodException($"El método {invokedMethodName} no es accesible o no existe.");
        }
    }

    private Method? GetAccessibleMethodFromAParameterOfMethod(List<Parameter> parameters, string parameterName, string invokedMethodName)
    {
        try
        {
            Method methodFound = null;
            foreach(var parameter in parameters)
            {
                if(parameter.Name != null && parameter.Name.Equals(parameterName))
                {
                    methodFound = GetAccessibleMethodFromClass(invokedMethodName, parameter.Instance!);

                    if(methodFound == null && parameter.Type != null)
                    {
                        methodFound = GetAccessibleMethodFromParentClass(parameter.Type!, invokedMethodName);
                    }

                    if(methodFound != null)
                    {
                        return methodFound;
                    }
                }
            }

            return null;
        }
        catch(Exception)
        {
            throw new InvalidMethodException($"El método {invokedMethodName} no es accesible o no existe.");
        }
    }

    private Method? GetAccessibleMethodFromAVariableOfMethod(List<Variable> variables, string variableName, string invokedMethodName)
    {
        try
        {
            Method methodFound = null;
            foreach(var variable in variables)
            {
                if(variable.Name != null && variable.Name.Equals(variableName))
                {
                    methodFound = GetAccessibleMethodFromClass(invokedMethodName, variable.Instance!);

                    if(methodFound == null && variable.Type != null)
                    {
                        methodFound = GetAccessibleMethodFromParentClass(variable.Type!, invokedMethodName);
                    }

                    if(methodFound != null)
                    {
                        return methodFound;
                    }
                }
            }

            return null;
        }
        catch(Exception)
        {
            throw new InvalidMethodException($"El método {invokedMethodName} no es accesible o no existe.");
        }
    }

    public Method GetAccessibleMethodFromParentClass(Class methodClass, string invokedMethodName)
    {
        Method methodFound = null;
        if(methodClass.ParentClass.Methods == null)
        {
            throw new InvalidMethodException($"El método {invokedMethodName} no es accesible o no existe.");
        }

        foreach(var method in methodClass.ParentClass.Methods)
        {
            if(method.Name == invokedMethodName)
            {
                if(method.IsAbstract)
                {
                    methodFound = GetAccessibleMethodFromClass(invokedMethodName, methodClass);
                    return methodFound;
                }

                methodFound = method;
                return methodFound;
            }
        }

        if(methodClass.ParentClass.Attributes == null)
        {
            throw new InvalidMethodException("La clase no tiene atributos definidos.");
        }

        foreach(var attribute in methodClass.ParentClass.Attributes)
        {
            if(attribute.AccessModifier is AccessType.Protected or AccessType.Public)
            {
                foreach(var method in attribute.Type.Methods)
                {
                    if(method.Name == invokedMethodName)
                    {
                        methodFound = method;
                        return methodFound;
                    }
                }
            }
        }

        if(methodFound == null)
        {
            throw new InvalidMethodException($"El método {invokedMethodName} no es accesible o no existe.");
        }

        return methodFound;
    }

    private bool CheckIfInvokedMethodIsFromAnAttributeClass(List<Attribute> attributes, string invokedMethodReference)
    {
        foreach(var attribute in attributes)
        {
            if(attribute.Name != null && attribute.Name.Equals(invokedMethodReference))
            {
                return true;
            }
        }

        return false;
    }

    private bool CheckIfInvokedMethodIsFromAParameterOfMethod(List<Parameter> parameters, string invokedMethodReference)
    {
        foreach(var parameter in parameters)
        {
            if(parameter.Name != null && parameter.Name.Equals(invokedMethodReference))
            {
                return true;
            }
        }

        return false;
    }

    private bool CheckIfInvokedMethodIsFromAVariableOfMethod(List<Variable> variables, string invokedMethodReference)
    {
        foreach(var variable in variables)
        {
            if(variable.Name != null && variable.Name.Equals(invokedMethodReference))
            {
                return true;
            }
        }

        return false;
    }

    private List<string> ParseInvokedMethod(string invokedMethod)
    {
        var invokedMethodParsed = new List<string>();

        if(string.IsNullOrEmpty(invokedMethod) || !invokedMethod.Contains(".") || !invokedMethod.Contains("("))
        {
            return invokedMethodParsed;
        }

        var parts = invokedMethod.Split('.');
        if(parts.Length < 2)
        {
            return invokedMethodParsed;
        }

        var beforeDot = parts[0];
        var afterDot = parts[1];

        var indexParentesis = afterDot.IndexOf('(');
        var methodName = indexParentesis >= 0 ? afterDot.Substring(0, indexParentesis) : afterDot;

        invokedMethodParsed.Add(beforeDot);
        invokedMethodParsed.Add(methodName);

        return invokedMethodParsed;
    }

    private void ValidateInvokedMethodFormat(string invokedMethod)
    {
        if(string.IsNullOrWhiteSpace(invokedMethod) ||
            !invokedMethod.Contains('.') ||
            !invokedMethod.Contains('(') ||
            !invokedMethod.Contains(')'))
        {
            throw new InvalidMethodException($"Formato inválido: {invokedMethod} debe contener un punto y paréntesis.");
        }

        var puntoIndex = invokedMethod.IndexOf('.');
        var parenIndex = invokedMethod.IndexOf('(');

        if(puntoIndex <= 0 || parenIndex - puntoIndex <= 1)
        {
            throw new InvalidMethodException("Formato inválido: debe haber texto antes del punto y entre el punto y los paréntesis.");
        }
    }

    public void AddInvokedMethods(Method method, Class methodClass, List<string> invokedMethodsModel)
    {
        try
        {
            var invokedMethods = new List<Method>();
            foreach(var invokedMethodModel in invokedMethodsModel)
            {
                var invokedMethodInDb = GetAccessibleMethodByName(invokedMethodModel, methodClass, method);
                if(invokedMethodInDb != null)
                {
                    invokedMethods.Add(invokedMethodInDb);
                    AddInvokedMethod(method, invokedMethodInDb);
                }
            }

            method.InvokedMethodsString = invokedMethodsModel;
            method.InvokedMethods = invokedMethods;
        }
        catch(InvalidMethodException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownServiceException($"Error al agregar el método invocado al método con ID {method.Id}: {ex.Message}");
        }
    }

    public bool ValidateIfMethodIsInvoked(Method methodToCheck)
    {
        var methods = GetAllMethods();

        foreach(var method in methods)
        {
            foreach(var invokedMethod in method.InvokedMethods)
            {
                if(methodToCheck.Id == invokedMethod.Id)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public void ValidateStaticMethod(Method method)
    {
        if(!method.IsStatic)
        {
            return;
        }

        if(method.InvokedMethodsString != null)
        {
            foreach(var invokedMethod in method.InvokedMethodsString)
            {
                if(invokedMethod.StartsWith("this.") || invokedMethod.StartsWith("base."))
                {
                    throw new InvalidMethodException("Un método estático no puede usar 'this' o 'base'.");
                }
            }
        }

        ValidateStaticMethodType(method);
    }

    public void ValidateStaticMethodType(Method method)
    {
        if(method.IsStatic && method.IsAbstract)
        {
            throw new InvalidMethodException("Un método estático no puede ser abstracto.");
        }

        if(method.IsStatic && method.IsSealed)
        {
            throw new InvalidMethodException("Un método estático no puede ser sellado.");
        }

        if(method.IsStatic && method.IsVirtual)
        {
            throw new InvalidMethodException("Un método estático no puede ser virtual.");
        }

        if(method.IsStatic && method.IsOverride)
        {
            throw new InvalidMethodException("Un método estático no puede ser sobreescrito.");
        }
    }

    public void ValidateMethod(Method method)
    {
        if(method == null)
        {
            throw new InvalidMethodException("El método no puede ser nulo.");
        }

        if(method.IsOverride && method.Class != null)
        {
            CheckIfOverrideIsCorrect(method);
        }

        CheckIfMethodHasRepeatedVariables(method);
        CheckIfMethodHasRepeatedParameters(method);
        ValidateStaticMethod(method);

        if(method.Parameters != null && method.Parameters.Count > 0)
        {
            foreach(var param in method.Parameters)
            {
                param.ParameterValidator();
            }
        }

        if(method.LocalVariables != null && method.LocalVariables.Count > 0)
        {
            foreach(var variable in method.LocalVariables)
            {
                variable.VariableValidator();
            }
        }
    }
}
