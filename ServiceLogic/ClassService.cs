using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;
using Attribute = Domain.Attribute;

namespace ServiceLogic;

public class ClassService(IClassRepository classRepository, IMethodService methodService, IAttributeService attributeService, IParameterService parameterService, IVariableService variableService, INamespaceService namespaceService) : IClassService
{
    private readonly IClassRepository _classRepository = classRepository;
    private readonly IMethodService _methodService = methodService;
    private readonly IAttributeService _attributeService = attributeService;
    private readonly IParameterService _parameterService = parameterService;
    private readonly IVariableService _variableService = variableService;
    private readonly INamespaceService _namespaceService = namespaceService;

    public List<Class> GetAllClasses()
    {
        try
        {
            return _classRepository.GetAllClasses();
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    public Class GetClassById(Guid classId)
    {
        Class? classFound;
        try
        {
            classFound = _classRepository.GetClassById(classId);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }

        if(classFound == null)
        {
            throw new ObjectNotFoundException($"La clase con el ID {classId} no existe.");
        }

        return classFound;
    }

    public void CreateClass(Class classToCreate)
    {
        try
        {
            classToCreate.ClassValidator();
            CheckIfNamespaceIsValid(classToCreate);
            CheckIfClassImplementsInterfacesMethods(classToCreate);
            ClassAlreadyExists(classToCreate);

            if(classToCreate.ParentClass == null)
            {
                AsignParentClass(classToCreate);
            }
            else
            {
                CheckIfItsParentClassIsValid(classToCreate);
            }

            if(classToCreate.Methods.Count >= 0)
            {
                foreach(var methodToCreate in classToCreate.Methods)
                {
                    methodToCreate.MethodValidator();
                    _methodService.ValidateMethod(methodToCreate);
                    if(methodToCreate.IsOverride)
                    {
                        _methodService.CheckIfOverrideIsCorrectWithClassToCreate(methodToCreate, classToCreate);
                    }
                }
            }

            if(classToCreate.Attributes.Count >= 0)
            {
                foreach(var attributeToCreate in classToCreate.Attributes)
                {
                    attributeToCreate.Class = classToCreate;
                    attributeToCreate.AttributeValidator();
                    _attributeService.ValidateAttributeNameUniquenessInClass(attributeToCreate);
                }
            }

            _classRepository.CreateClass(classToCreate);
        }
        catch(InvalidClassException exceptionCaught)
        {
            throw new InvalidClassException(exceptionCaught.Message);
        }
        catch(InvalidMethodException)
        {
            throw;
        }
        catch(RepeatedObjectException)
        {
            throw;
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    private void CheckIfItsParentClassIsValid(Class classToCreate)
    {
        CheckIfParentClassExists(classToCreate);
        if(classToCreate.ParentClass.Name != null)
        {
            var parentClass = _classRepository.GetClassByName(classToCreate.ParentClass.Name);

            if(parentClass.IsSealed)
            {
                throw new InvalidClassException("No se puede heredar de una clase sealed.");
            }
        }
    }

    private void CheckIfNamespaceIsValid(Class classToCreate)
    {
        if(classToCreate.ClassNamespace == null || classToCreate.ClassNamespace.Name == null)
        {
            throw new InvalidClassException("El namespace de la clase no puede ser nulo.");
        }

        var namespaceInRepository = _namespaceService.GetNamespaceByName(classToCreate.ClassNamespace.Name);
        if(namespaceInRepository == null)
        {
            throw new InvalidClassException("El namespace de la clase no existe.");
        }

        classToCreate.ClassNamespace = namespaceInRepository;
    }

    private void CheckIfClassImplementsInterfacesMethods(Class classToCreate)
    {
        if(classToCreate.Interfaces != null && classToCreate.Interfaces.Any())
        {
            if(classToCreate.Methods == null)
            {
                throw new InvalidClassException("La clase debe implementar los metodos de sus interfaces.");
            }

            foreach(var interfaceToImplement in classToCreate.Interfaces)
            {
                if(interfaceToImplement.InterfaceMethods != null && interfaceToImplement.InterfaceMethods.Any())
                {
                    foreach(var method in interfaceToImplement.InterfaceMethods)
                    {
                        if(!classToCreate.Methods.Any(m =>
                                m.Name == method.Name &&
                                m.ReturnType == method.ReturnType &&
                                m.Parameters != null &&
                                method.Parameters != null &&
                                m.Parameters.Count == method.Parameters.Count &&
                                CheckParametersAreEqual(m.Parameters, method.Parameters)))
                        {
                            throw new InvalidClassException($"La clase {classToCreate.Name} no implementa el método {method.Name} de la interfaz {interfaceToImplement.Name}.");
                        }
                    }
                }
            }
        }
    }

    public bool CheckParametersAreEqual(List<Parameter> classMethodParameters,
        List<Parameter> interfaceMethodParameters)
    {
        if(classMethodParameters.Count != interfaceMethodParameters.Count)
        {
            return false;
        }

        for(var i = 0; i < classMethodParameters.Count; i++)
        {
            if(classMethodParameters[i].Name != interfaceMethodParameters[i].Name ||
               classMethodParameters[i].Type?.Name != interfaceMethodParameters[i].Type?.Name)
            {
                return false;
            }
        }

        return true;
    }

    private void CheckIfParentClassExists(Class classToCreate)
    {
        if(classToCreate.ParentClass != null && classToCreate.ParentClass.Name != null)
        {
            var parentClass = _classRepository.GetClassByName(classToCreate.ParentClass.Name);

            if(parentClass == null)
            {
                throw new InvalidClassException("La clase padre no existe.");
            }
        }
    }

    private void AsignParentClass(Class classToCreate)
    {
        var objectClass = _classRepository.GetClassByName("Object");
        classToCreate.ParentClass = objectClass;
    }

    private void ClassAlreadyExists(Class classToCreate)
    {
        if(classToCreate.Name != null)
        {
            var classInRepository = _classRepository.GetClassByName(classToCreate.Name);

            if(classInRepository != null)
            {
                throw new RepeatedObjectException();
            }
        }
    }

    public void DeleteClass(Class classToDelete)
    {
        try
        {
            CheckIfClassIsBeingUsed(classToDelete);
            _classRepository.DeleteClass(classToDelete);
        }
        catch(InvalidClassException exceptionCaught)
        {
            throw new InvalidClassException(exceptionCaught.Message);
        }
    }

    public void UpdateClass(Class classUpdated, Guid classToUpdateId)
    {
        try
        {
            if(classToUpdateId != Guid.Empty)
            {
                var classToUpdate = _classRepository.GetClassById(classToUpdateId);
                if(classToUpdate != null)
                {
                    CheckIfClassIsBeingUsed(classToUpdate);
                }

                classUpdated.Id = classToUpdateId;
                DeleteClass(classToUpdate!);
                CreateClass(classUpdated);
            }
        }
        catch(InvalidClassException exceptionCaught)
        {
            throw new InvalidClassException(exceptionCaught.Message);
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

    public void AddAttribute(Guid classId, Attribute attribute)
    {
        try
        {
            var classInRepository = _classRepository.GetClassById(classId);
            CheckIfAttributeIsAlreadyAddedd(classInRepository, attribute);

            if(attribute != null && classInRepository != null && classInRepository.Attributes != null)
            {
                classInRepository.Attributes.Add(attribute);
                _classRepository.UpdateClass(classInRepository);
            }
        }
        catch(InvalidClassException exceptionCaught)
        {
            throw new InvalidClassException(exceptionCaught.Message);
        }
    }

    public void AddMethod(Guid classId, Method method)
    {
        try
        {
            var classInRepository = _classRepository.GetClassById(classId);
            if(classInRepository == null)
            {
                throw new InvalidClassException("La clase no existe.");
            }

            if(classInRepository.Methods != null)
            {
                CheckIfMethodIsAlreadyAdded(classInRepository, method);
            }

            if(method != null && classInRepository != null && classInRepository.Methods != null)
            {
                classInRepository.Methods.Add(method);
            }
        }
        catch(InvalidClassException exceptionCaught)
        {
            throw new InvalidClassException(exceptionCaught.Message);
        }
    }

    public Class GetClassByName(string className)
    {
        Class? classFound;
        try
        {
            classFound = _classRepository.GetClassByName(className);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }

        if(classFound == null)
        {
            throw new ObjectNotFoundException("La clase con el nombre " + className + " no existe.");
        }

        return classFound;
    }

    private void CheckIfAttributeIsAlreadyAddedd(Class? classToValidate, Attribute attribute)
    {
        if(classToValidate == null)
        {
            throw new InvalidClassException("La clase no existe.");
        }

        if(classToValidate.Attributes != null && classToValidate.Attributes.Any(a => a.Id == attribute.Id || a.Name == attribute.Name))
        {
            throw new InvalidClassException("El atributo ya está agregado a la clase.");
        }
    }

    private void CheckIfMethodIsAlreadyAdded(Class? classToValidate, Method method)
    {
        if(classToValidate == null)
        {
            throw new InvalidClassException("La clase no existe.");
        }

        if(classToValidate.Methods != null && classToValidate.Methods.Any(m => m.Id == method.Id || m.Name == method.Name))
        {
            throw new InvalidClassException("El metodo ya está agregado a la clase.");
        }
    }

    private void CheckIfClassIsBeingUsed(Class classToDelete)
    {
        if(classToDelete == null)
        {
            throw new InvalidClassException("La clase no existe.");
        }

        var atributos = _attributeService.GetAllAttributes();
        if(atributos.Any(a => a.Type != null && a.Type.Name == classToDelete.Name))
        {
            throw new InvalidClassException("No se puede eliminar la clase porque está siendo utilizada como tipo en un atributo.");
        }

        var parametros = _parameterService.GetAllParameters();
        if(parametros.Any(p => p.Type != null && p.Type.Name == classToDelete.Name))
        {
            throw new InvalidClassException("No se puede eliminar la clase porque está siendo utilizada como tipo en un parámetro.");
        }

        var variables = _variableService.GetAllVariables();
        if(variables.Any(v => v.Type != null && v.Type.Name == classToDelete.Name))
        {
            throw new InvalidClassException("No se puede eliminar la clase porque está siendo utilizada como tipo en una variable.");
        }

        var classes = _classRepository.GetAllClasses().ToList();
        if(classes.Any(c => c.ParentClass != null && c.ParentClass.Name == classToDelete.Name))
        {
            throw new InvalidClassException("No se puede eliminar la clase porque está siendo utilizada como clase padre de otra clase.");
        }
    }
}
