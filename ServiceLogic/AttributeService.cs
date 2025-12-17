using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;
using Models.Responses.ClassResponses;
using Attribute = Domain.Attribute;

namespace ServiceLogic;

public class AttributeService(IAttributeRepository attributeRepository) : IAttributeService
{
    private readonly IAttributeRepository _attributeRepository = attributeRepository;

    public void CreateAttribute(Attribute attribute)
    {
        if(attribute == null)
        {
            throw new ArgumentNullException(nameof(attribute), "Attribute cannot be null.");
        }

        try
        {
            attribute.AttributeValidator();
            ValidateAttributeInstance(attribute);
            _attributeRepository.Add(attribute);
        }
        catch(InvalidAttributeException ex)
        {
            throw new InvalidAttributeException($"Failed to create attribute: {ex.Message}");
        }
        catch(Exception ex)
        {
            throw new InvalidOperationException("An error occurred while creating the attribute.", ex);
        }
    }

    public void UpdateAttribute(Attribute attributeToUpdate)
    {
        if(attributeToUpdate == null)
        {
            throw new ArgumentNullException(nameof(attributeToUpdate), "Attribute cannot be null.");
        }

        try
        {
            attributeToUpdate.AttributeValidator();
            ValidateAttributeInstance(attributeToUpdate);
            ValidateAttributeNameUniquenessInClass(attributeToUpdate);
            _attributeRepository.UpdateAttribute(attributeToUpdate);
        }
        catch(InvalidAttributeException ex)
        {
            throw new InvalidAttributeException($"Error al actualizar el atributo: {ex.Message}");
        }
        catch(Exception ex)
        {
            throw new InvalidOperationException("An error occurred while updating the attribute.", ex);
        }
    }

    public void ValidateAttributeNameUniquenessInClass(Attribute attributeToUpdate)
    {
        if(attributeToUpdate != null)
        {
            var attributesInClass = attributeToUpdate.Class.Attributes;
            if(attributesInClass!.Any(a => a.Name == attributeToUpdate.Name && a.Id != attributeToUpdate.Id))
            {
                throw new InvalidAttributeException("Ya existe un atributo con ese nombre en la clase");
            }
        }
    }

    public void ValidateAttributeNameUniquenessInClassWithClass(Attribute attributeToUpdate, GetClassResponse classToCheck)
    {
        if(attributeToUpdate != null)
        {
            var attributesInClass = classToCheck.Attributes;
            if(classToCheck.Attributes.Count > 0)
            {
                if(attributesInClass!.Any(a => a.Name == attributeToUpdate.Name && a.Id != attributeToUpdate.Id))
                {
                    throw new InvalidAttributeException("Ya existe un atributo con ese nombre en la clase");
                }
            }
        }
    }

    public void DeleteAttribute(Guid id)
    {
        if(id == Guid.Empty)
        {
            throw new InvalidAttributeException("The ID cannot be an empty GUID.");
        }

        try
        {
            _attributeRepository.DeleteAttribute(id);
        }
        catch(InvalidAttributeException ex)
        {
            throw new InvalidAttributeException($"Failed to delete attribute: {ex.Message}");
        }
        catch(ObjectNotFoundException ex)
        {
            throw new ObjectNotFoundException($"Attribute with ID {id} not found: {ex.Message}");
        }
        catch(Exception ex)
        {
            throw new InvalidOperationException("An unexpected error occurred while deleting the attribute.", ex);
        }
    }

    public IEnumerable<Attribute> GetAllAttributes()
    {
        try
        {
            return _attributeRepository.GetAllAttributes();
        }
        catch(Exception ex)
        {
            throw new InvalidOperationException("An error occurred while retrieving attributes:", ex);
        }
    }

    public Attribute GetAttributeById(Guid id)
    {
        Attribute attributeFound;
        try
        {
            attributeFound = _attributeRepository.GetAttributeById(id);
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception exception)
        {
            throw new InvalidOperationException($"An error occurred while retrieving the attribute with ID {id}.", exception);
        }

        if(attributeFound == null)
        {
            throw new InvalidAttributeException($"Attribute with ID {id} not found.");
        }

        return attributeFound;
    }

    private void ValidateAttributeInstance(Attribute attribute)
    {
        if(attribute.Instance != attribute.Type && attribute.Instance.ParentClass != attribute.Type)
        {
            throw new InvalidAttributeException("The instance must be of the same type as the attribute or a parent class of the type.");
        }

        if(attribute.Instance.IsAbstract)
        {
            throw new InvalidAttributeException("The instance cannot be abstract.");
        }
    }
}
