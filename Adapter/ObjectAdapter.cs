using Domain;
using Domain.CustomExceptions;
using Domain.Enums;
using IAdapter;
using IServiceLogic;
using Models.Requests.AttributeRequests;
using Models.Requests.ClassRequests;
using Models.Requests.InterfaceRequests;
using Models.Requests.MethodRequests;
using Models.Requests.NamespaceRequests;
using Models.Requests.ParameterRequests;
using Models.Requests.VariableRequests;
using Models.Responses.AttributeResponses;
using Models.Responses.ClassResponses;
using Models.Responses.InterfaceResponses;
using Models.Responses.MethodResponses;
using Models.Responses.NamespaceResponses;
using Models.Responses.ParameterResponses;
using Models.Responses.VariableResponses;
using Attribute = Domain.Attribute;

namespace Adapter;
public class ObjectAdapter(IClassService classService, IMethodService methodService, INamespaceService namespaceService, IInterfaceService interfaceService) : IObjectAdapter
{
    private readonly IClassService _classService = classService;
    private readonly IMethodService _methodService = methodService;
    private readonly INamespaceService _namespaceService = namespaceService;
    private readonly IInterfaceService _interfaceService = interfaceService;

    public GetClassResponse ConvertClassToGetClassResponse(Class classToConvert)
    {
        try
        {
            return new GetClassResponse
            {
                Id = classToConvert.Id,
                Name = classToConvert.Name,
                IsAbstract = classToConvert.IsAbstract,
                IsSealed = classToConvert.IsSealed,
                ParentClass = classToConvert.ParentClass != null ? ConvertClassToGetClassResponse(classToConvert.ParentClass) : null,
                Attributes = classToConvert.Attributes?.Select(ConvertAttributeToGetAttributeResponse).ToList(),
                Methods = classToConvert.Methods?.Select(ConvertMethodToGetMethodResponse).ToList(),
                Namespace = classToConvert.ClassNamespace?.Name,
                Interfaces = classToConvert.Interfaces?.Select(i => i.Name).ToList() ?? []
            };
        }
        catch(Exception e)
        {
            throw new InvalidClassException(e.Message);
        }
    }

    public Class ConvertCreateClassRequestToClass(CreateClassRequest classRequestToConvert)
    {
        try
        {
            Class? parentClass;
            if(classRequestToConvert.ParentClass != null)
            {
                parentClass = _classService.GetClassByName(classRequestToConvert.ParentClass);
            }
            else
            {
                parentClass = null;
            }

            var classToReturn = new Class
            {
                Id = Guid.NewGuid(),
                Name = classRequestToConvert.Name,
                IsAbstract = classRequestToConvert.IsAbstract,
                IsSealed = classRequestToConvert.IsSealed,
                ParentClass = parentClass,
                Attributes = classRequestToConvert.Attributes?.Select(ConvertCreateAttributeRequestToAttribute).ToList(),
                Methods = [],
                ClassNamespace = _namespaceService.GetNamespaceByName(classRequestToConvert.Namespace),
                Interfaces = classRequestToConvert.Interfaces?.Select(_interfaceService.GetInterfaceByName).ToList() ?? []
            };

            // List<Method> classMethods = [];
            if(classRequestToConvert.Methods != null)
            {
                foreach(var method in classRequestToConvert.Methods)
                {
                    var methodToAdd = ConvertCreateMethodRequestToMethod(method, classToReturn);
                    classToReturn.Methods.Add(methodToAdd);
                }

                for(var i = 0; i < classRequestToConvert.Methods.Count; i++)
                {
                    if(classRequestToConvert.Methods[i].InvokedMethods != null)
                    {
                        foreach(var invokedMethod in classRequestToConvert.Methods[i].InvokedMethods)
                        {
                            _methodService.AddInvokedMethods(classToReturn.Methods[i], classToReturn, classRequestToConvert.Methods[i].InvokedMethods!);
                        }
                    }
                }
            }

            return classToReturn;
        }
        catch(Exception e)
        {
            throw new InvalidClassException(e.Message);
        }
    }

    public Class ConvertUpdateClassRequestToClass(UpdateClassRequest updatedClassRequest, Class classToUpdate)
    {
        try
        {
            Class parentClass = null;
            if(updatedClassRequest.ParentClass != null)
            {
                parentClass = _classService.GetClassByName(updatedClassRequest.ParentClass);
            }

            classToUpdate.Name = updatedClassRequest.Name;
            classToUpdate.IsAbstract = updatedClassRequest.IsAbstract ?? classToUpdate.IsAbstract;
            classToUpdate.IsSealed = updatedClassRequest.IsSealed ?? classToUpdate.IsSealed;
            classToUpdate.ParentClass = updatedClassRequest.ParentClass != null ? parentClass : classToUpdate.ParentClass;

            if(updatedClassRequest.Attributes != null)
            {
                classToUpdate.Attributes = updatedClassRequest.Attributes.Select(attributeRequest =>
                {
                    if(attributeRequest.Type == null)
                    {
                        throw new InvalidClassException("Attribute type cannot be null.");
                    }

                    return ConvertCreateAttributeRequestToAttribute(attributeRequest);
                }).ToList();
            }

            List<Method> classMethods = [];
            if(updatedClassRequest.Methods != null)
            {
                foreach(var method in updatedClassRequest.Methods)
                {
                    var methodToAdd = ConvertCreateMethodRequestToMethod(method, classToUpdate);
                    classMethods.Add(methodToAdd);
                }
            }

            classToUpdate.Methods = classMethods;

            return classToUpdate;
        }
        catch(Exception e)
        {
            throw new InvalidClassException(e.Message);
        }
    }

    public Method ConvertUpdateMethodRequestToMethod(UpdateMethodRequest updatedMethodRequest, Method methodToUpdate)
    {
        try
        {
            methodToUpdate.Name = updatedMethodRequest.Name ?? methodToUpdate.Name;
            methodToUpdate.ReturnType = updatedMethodRequest.ReturnType ?? methodToUpdate.ReturnType;
            methodToUpdate.IsAbstract = updatedMethodRequest.IsAbstract;
            methodToUpdate.IsSealed = updatedMethodRequest.IsSealed;
            methodToUpdate.IsStatic = updatedMethodRequest.IsStatic;
            methodToUpdate.IsVirtual = updatedMethodRequest.IsVirtual;
            methodToUpdate.IsOverride = updatedMethodRequest.IsOverride;
            methodToUpdate.AccessModifier = updatedMethodRequest.AccessModifier != null ? ConvertAccessTypeStringToEnum(updatedMethodRequest.AccessModifier) : methodToUpdate.AccessModifier;
            if(updatedMethodRequest.Parameters != null)
            {
                methodToUpdate.Parameters = updatedMethodRequest.Parameters.Select(ConvertCreateParameterRequestToParameter).ToList();
            }
            else
            {
                methodToUpdate.Parameters = null;
            }

            if(updatedMethodRequest.LocalVariables != null)
            {
                methodToUpdate.LocalVariables = updatedMethodRequest.LocalVariables.Select(ConvertCreateVariableRequestToVariable).ToList();
            }
            else
            {
                methodToUpdate.LocalVariables = null;
            }

            if(updatedMethodRequest.InvokedMethods != null && updatedMethodRequest.InvokedMethods.Any())
            {
                foreach(var invokedMethod in updatedMethodRequest.InvokedMethods)
                {
                    _methodService.AddInvokedMethods(methodToUpdate, methodToUpdate.Class!, updatedMethodRequest.InvokedMethods!);
                }
            }

            return methodToUpdate;
        }
        catch(Exception e)
        {
            throw new InvalidMethodException(e.Message);
        }
    }

    public Attribute ConvertUpdateAttributeRequestToAttribute(UpdateAttributeRequest updatedAttributeRequest, Attribute attributeToUpdate)
    {
        try
        {
            Class type = null;
            if(updatedAttributeRequest.Type != null)
            {
                type = _classService.GetClassByName(updatedAttributeRequest.Type);
            }

            attributeToUpdate.Name = updatedAttributeRequest.Name;
            attributeToUpdate.Type = updatedAttributeRequest.Type != null
                ? type
                : attributeToUpdate.Type;
            attributeToUpdate.AccessModifier = updatedAttributeRequest.AccessModifier != null ? ConvertAccessTypeStringToEnum(updatedAttributeRequest.AccessModifier) : attributeToUpdate.AccessModifier;
            attributeToUpdate.Instance = _classService.GetClassByName(updatedAttributeRequest.Instance!);

            return attributeToUpdate;
        }
        catch(Exception e)
        {
            throw new InvalidAttributeException(e.Message);
        }
    }

    public GetMethodResponse ConvertMethodToGetMethodResponse(Method methodToConvert)
    {
        if(methodToConvert == null)
        {
            throw new InvalidMethodException("Method cannot be null.");
        }

        if(string.IsNullOrEmpty(methodToConvert.Name))
        {
            throw new InvalidMethodException("Method name cannot be null or empty.");
        }

        return new GetMethodResponse
        {
            Id = methodToConvert.Id,
            Name = methodToConvert.Name,
            ReturnType = methodToConvert.ReturnType,
            IsAbstract = methodToConvert.IsAbstract,
            IsSealed = methodToConvert.IsSealed,
            IsStatic = methodToConvert.IsStatic,
            IsVirtual = methodToConvert.IsVirtual,
            IsOverride = methodToConvert.IsOverride,
            AccessModifier = methodToConvert.AccessModifier,
            Parameters = methodToConvert.Parameters?.Select(ConvertParameterToGetParameterResponse).ToList() ?? [],
            LocalVariables = methodToConvert.LocalVariables?.Select(variable =>
            {
                if(variable.Type == null || variable.Instance == null)
                {
                    throw new InvalidMethodException("Variable type or instance cannot be null.");
                }

                return ConvertVariableToGetVariableResponse(variable);
            }).ToList() ?? [],
            InvokedMethods = methodToConvert.InvokedMethods?.Select(m => m.Name).ToList() ?? []
        };
    }

    public GetInterfaceMethodResponse ConvertMethodToGetInterfaceMethodResponse(Method methodToConvert)
    {
        try
        {
            return new GetInterfaceMethodResponse
            {
                Name = methodToConvert.Name,
                ReturnType = methodToConvert.ReturnType,
                Parameters = methodToConvert.Parameters?.Select(ConvertParameterToGetParameterResponse).ToList(),
            };
        }
        catch(Exception e)
        {
            throw new InvalidMethodException(e.Message);
        }
    }

    public Method ConvertCreateMethodRequestToMethod(CreateMethodRequest methodRequestToConvert, Class methodClass)
    {
        try
        {
            var returnType = _classService.GetClassByName(methodRequestToConvert.ReturnType);
            var methodToReturn = new Method
            {
                Id = Guid.NewGuid(),
                Name = methodRequestToConvert.Name,
                ReturnType = methodRequestToConvert.ReturnType,
                IsAbstract = methodRequestToConvert.IsAbstract,
                IsSealed = methodRequestToConvert.IsSealed,
                IsStatic = methodRequestToConvert.IsStatic,
                IsVirtual = methodRequestToConvert.IsVirtual,
                IsOverride = methodRequestToConvert.IsOverride,
                AccessModifier = ConvertAccessTypeStringToEnum(methodRequestToConvert.AccessModifier),
                Parameters = methodRequestToConvert.Parameters?.Select(ConvertCreateParameterRequestToParameter).ToList(),
                LocalVariables = methodRequestToConvert.LocalVariables?.Select(ConvertCreateVariableRequestToVariable).ToList(),
                InvokedMethods = []
            };

            return methodToReturn;
        }
        catch(Exception e)
        {
            throw new InvalidMethodException(e.Message);
        }
    }

    public Method ConvertCreateMethodRequestOnlyToMethod(CreateMethodRequest methodRequestToConvert, Guid classId)
    {
        try
        {
            var returnType = _classService.GetClassByName(methodRequestToConvert.ReturnType);
            var methodClass = _classService.GetClassById(classId);
            var methodToReturn = new Method
            {
                Id = Guid.NewGuid(),
                Name = methodRequestToConvert.Name,
                ReturnType = methodRequestToConvert.ReturnType,
                IsAbstract = methodRequestToConvert.IsAbstract,
                IsSealed = methodRequestToConvert.IsSealed,
                IsStatic = methodRequestToConvert.IsStatic,
                IsVirtual = methodRequestToConvert.IsVirtual,
                IsOverride = methodRequestToConvert.IsOverride,
                AccessModifier = ConvertAccessTypeStringToEnum(methodRequestToConvert.AccessModifier),
                Parameters = methodRequestToConvert.Parameters?.Select(ConvertCreateParameterRequestToParameter).ToList(),
                LocalVariables = methodRequestToConvert.LocalVariables?.Select(ConvertCreateVariableRequestToVariable).ToList(),
                InvokedMethods = [],
                Class = methodClass,
            };

            if(methodRequestToConvert.InvokedMethods != null)
            {
                foreach(var invokedMethod in methodRequestToConvert.InvokedMethods)
                {
                    _methodService.AddInvokedMethods(methodToReturn, methodClass, methodRequestToConvert.InvokedMethods!);
                }
            }

            return methodToReturn;
        }
        catch(Exception e)
        {
            throw new InvalidMethodException(e.Message);
        }
    }

    public GetAttributeResponse ConvertAttributeToGetAttributeResponse(Attribute attributeToConvert)
    {
        try
        {
            if(attributeToConvert.Type == null)
            {
                throw new InvalidAttributeException("Attribute type cannot be null.");
            }

            if(attributeToConvert.Instance == null)
            {
                throw new InvalidAttributeException("Attribute instance cannot be null.");
            }

            return new GetAttributeResponse
            {
                Id = attributeToConvert.Id,
                Name = attributeToConvert.Name,
                Type = attributeToConvert.Type.Name,
                Instance = attributeToConvert.Instance.Name,
                AccessModifier = attributeToConvert.AccessModifier
            };
        }
        catch(Exception e)
        {
            throw new InvalidAttributeException(e.Message);
        }
    }

    public Attribute ConvertCreateAttributeRequestToAttribute(CreateAttributeRequest attributeRequestToConvert)
    {
        try
        {
            Class type = null;
            if(attributeRequestToConvert.Type != null)
            {
                type = _classService.GetClassByName(attributeRequestToConvert.Type);
            }

            Class instance = null;
            if(attributeRequestToConvert.Instance != null)
            {
                instance = _classService.GetClassByName(attributeRequestToConvert.Instance);
            }

            return new Attribute()
            {
                Id = Guid.NewGuid(),
                Name = attributeRequestToConvert.Name,
                Type = type,
                Instance = instance,
                AccessModifier = ConvertAccessTypeStringToEnum(attributeRequestToConvert.AccessModifier)
            };
        }
        catch(Exception e)
        {
            throw new InvalidAttributeException(e.Message);
        }
    }

    public GetParameterResponse ConvertParameterToGetParameterResponse(Parameter parameterToConvert)
    {
        if(parameterToConvert == null)
        {
            throw new InvalidParameterException("Parameter cannot be null.");
        }

        if(parameterToConvert.Type == null)
        {
            throw new InvalidParameterException("Parameter type cannot be null.");
        }

        return new GetParameterResponse
        {
            Id = parameterToConvert.Id,
            Name = parameterToConvert.Name,
            Type = parameterToConvert.Type.Name,
            Instance = parameterToConvert.Instance?.Name
        };
    }

    public Parameter ConvertCreateParameterRequestToParameter(CreateParameterRequest parameterRequestToConvert)
    {
        try
        {
            if(string.IsNullOrEmpty(parameterRequestToConvert.Name) || parameterRequestToConvert.Type == null)
            {
                throw new InvalidParameterException("Parameter name or type cannot be null.");
            }

            var type = _classService.GetClassByName(parameterRequestToConvert.Type);

            var instance = _classService.GetClassByName(parameterRequestToConvert.Instance);

            return new Parameter
            {
                Id = Guid.NewGuid(),
                Name = parameterRequestToConvert.Name,
                Type = type,
                Instance = instance,
            };
        }
        catch(Exception e)
        {
            throw new InvalidParameterException(e.Message);
        }
    }

    public GetVariableResponse ConvertVariableToGetVariableResponse(Variable variableToConvert)
    {
        try
        {
            return new GetVariableResponse
            {
                Id = variableToConvert.Id,
                Name = variableToConvert.Name,
                Type = variableToConvert.Type.Name,
                Instance = variableToConvert.Instance.Name,
            };
        }
        catch(Exception e)
        {
            throw new InvalidVariableException(e.Message);
        }
    }

    public Variable ConvertCreateVariableRequestToVariable(CreateVariableRequest variableRequestToConvert)
    {
        try
        {
            Class type = null;
            if(variableRequestToConvert.Type != null)
            {
                type = _classService.GetClassByName(variableRequestToConvert.Type);
            }

            Class instance = null;
            if(variableRequestToConvert.Instance != null)
            {
                instance = _classService.GetClassByName(variableRequestToConvert.Instance);
            }

            var variableToReturn = new Variable
            {
                Id = Guid.NewGuid(),
                Name = variableRequestToConvert.Name,
                Type = type,
                Instance = instance
            };

            return variableToReturn;
        }
        catch(Exception e)
        {
            throw new InvalidVariableException(e.Message);
        }
    }

    public AccessType ConvertAccessTypeStringToEnum(string accessTypestring)
    {
        try
        {
            if(accessTypestring == "public")
            {
                return AccessType.Public;
            }
            else if(accessTypestring == "private")
            {
                return AccessType.Private;
            }
            else if(accessTypestring == "protected")
            {
                return AccessType.Protected;
            }

            throw new InvalidAccessTypeEnumException($"Invalid access type: {accessTypestring}");
        }
        catch(Exception e)
        {
            throw new InvalidAccessTypeEnumException(e.Message);
        }
    }

    public GetNamespaceResponse ConvertNamespaceToGetNamespaceResponse(Namespace namespaceToConvert)
    {
        try
        {
            if(string.IsNullOrEmpty(namespaceToConvert.Name))
            {
                throw new InvalidNamespaceException("El nombre del namespace no puede ser nulo o vacio.");
            }

            return new GetNamespaceResponse
            {
                Id = namespaceToConvert.Id,
                Name = namespaceToConvert.Name,
                Classes = namespaceToConvert.Classes?.Select(ConvertClassToGetClassResponse)
                    .ToList(),
                Parent = namespaceToConvert.Parent != null ? namespaceToConvert.Parent.Name : null,
                Interfaces = namespaceToConvert.Interfaces?.Select(ConvertInterfaceToGetInterfaceResponse).ToList()
            };
        }
        catch(Exception e)
        {
            throw new InvalidNamespaceException(e.Message);
        }
    }

    public Namespace ConvertCreateNamespaceRequestToNamespace(CreateNamespaceRequest namespaceRequestToConvert)
    {
        try
        {
            Namespace? parentNamespace = null;
            if(namespaceRequestToConvert.Parent != null)
            {
                parentNamespace = _namespaceService.GetNamespaceByName(namespaceRequestToConvert.Parent);
            }

            return new Namespace
            {
                Id = Guid.NewGuid(),
                Name = namespaceRequestToConvert.Name,
                Parent = parentNamespace,
                Classes = [],
                Interfaces = [],
                Children = []
            };
        }
        catch(Exception e)
        {
            throw new InvalidNamespaceException(e.Message);
        }
    }

    public GetInterfaceResponse ConvertInterfaceToGetInterfaceResponse(Interface interfaceToConvert)
    {
        try
        {
            if(interfaceToConvert == null)
            {
                throw new ArgumentNullException(nameof(interfaceToConvert), "Interface cannot be null.");
            }

            return new GetInterfaceResponse
            {
                Id = interfaceToConvert.Id,
                Name = interfaceToConvert.Name,
                InterfaceMethods = interfaceToConvert.InterfaceMethods?.Select(ConvertMethodToGetInterfaceMethodResponse).ToList(),
                InterfaceNamespace = interfaceToConvert.InterfaceNamespace?.Name
            };
        }
        catch(ArgumentNullException)
        {
            throw;
        }
        catch(Exception e)
        {
            throw new InvalidInterfaceException(e.Message);
        }
    }

    public Interface ConvertCreateInterfaceRequestToInterface(CreateInterfaceRequest interfaceRequestToConvert)
    {
        try
        {
            if(interfaceRequestToConvert == null)
            {
                throw new ArgumentNullException(nameof(interfaceRequestToConvert), "Interface request cannot be null.");
            }

            List<Method> methods = [];
            if(interfaceRequestToConvert.InterfaceMethods != null)
            {
                foreach(var methodRequest in interfaceRequestToConvert.InterfaceMethods)
                {
                    var method = new Method
                    {
                        Id = Guid.NewGuid(),
                        Name = methodRequest.Name,
                        ReturnType = methodRequest.ReturnType,
                        IsAbstract = true,
                        IsSealed = false,
                        IsStatic = false,
                        IsOverride = false,
                        AccessModifier = AccessType.Public,
                        InvokedMethods = [],
                        Parameters = methodRequest.Parameters?.Select(p => new Parameter
                        {
                            Id = Guid.NewGuid(),
                            Name = p.Name,
                            Type = _classService.GetClassByName(p.Type)
                        }).ToList() ?? [],
                    };
                    methods.Add(method);
                }
            }

            var interfaceToReturn = new Interface
            {
                Id = Guid.NewGuid(),
                Name = interfaceRequestToConvert.Name,
                InterfaceMethods = methods,
                InterfaceNamespace = _namespaceService.GetNamespaceByName(interfaceRequestToConvert.Namespace)
            };

            foreach(var method in interfaceToReturn.InterfaceMethods)
            {
                method.Interface = interfaceToReturn;
            }

            return interfaceToReturn;
        }
        catch(ArgumentNullException)
        {
            throw;
        }
        catch(Exception e)
        {
            throw new InvalidInterfaceException($"Failed to convert interface request: {e.Message}");
        }
    }
}
