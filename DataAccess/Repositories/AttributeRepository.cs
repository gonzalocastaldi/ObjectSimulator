using Domain.CustomExceptions;
using Domain.Enums;
using IDataAccess;
using Microsoft.EntityFrameworkCore;
using Attribute = Domain.Attribute;

namespace DataAccess.Repositories;

public class AttributeRepository(DbContext dbContext) : IAttributeRepository
{
    private readonly DbContext _dbContext = dbContext;

    public void Add(Attribute attribute)
    {
        if(attribute == null)
        {
            throw new ArgumentNullException(nameof(attribute), "Attribute cannot be null.");
        }

        if(string.IsNullOrEmpty(attribute.Name))
        {
            throw new InvalidAttributeException("The 'Name' field is required.");
        }

        if(!Enum.IsDefined(typeof(AccessType), attribute.AccessModifier))
        {
            throw new InvalidAttributeException("The 'AccessModifier' field is invalid.");
        }

        try
        {
            CheckIfAttributeAlreadyExists(attribute);
            _dbContext.Set<Attribute>().Add(attribute);
            _dbContext.SaveChanges();
        }
        catch(InvalidAttributeException ex)
        {
            throw new InvalidAttributeException(ex.Message);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void CheckIfAttributeAlreadyExists(Attribute attribute)
    {
        if(attribute.Class == null)
        {
            return;
        }

        var existingAttribute = _dbContext.Set<Attribute>().FirstOrDefault(a => a.Name == attribute.Name && a.Class != null && a.Class.Id == attribute.Class.Id);
        if(existingAttribute != null)
        {
            throw new InvalidAttributeException($"An attribute with ID {attribute.Id} already exists.");
        }
    }

    public void UpdateAttribute(Attribute attribute)
    {
        if(string.IsNullOrEmpty(attribute.Name))
        {
            throw new InvalidAttributeException("The 'Name' field is required.");
        }

        if(!Enum.IsDefined(typeof(AccessType), attribute.AccessModifier))
        {
            throw new InvalidAttributeException("The 'AccessModifier' field is invalid.");
        }

        try
        {
            _dbContext.Set<Attribute>().Update(attribute);
            _dbContext.SaveChanges();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void DeleteAttribute(Guid id)
    {
        var attribute = _dbContext.Set<Attribute>().Find(id);
        if(attribute == null)
        {
            throw new ObjectNotFoundException($"Attribute with ID {id} not found.");
        }

        try
        {
            _dbContext.Set<Attribute>().Remove(attribute);
            _dbContext.SaveChanges();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public IEnumerable<Attribute> GetAllAttributes()
    {
        try
        {
            return _dbContext.Set<Attribute>()
                .Include(a => a.Type)
                .Include(a => a.Class)
                .Include(a => a.Instance)
                .ToList();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public Attribute GetAttributeById(Guid id)
    {
        if(id == Guid.Empty)
        {
            throw new ArgumentException("The ID cannot be an empty GUID.", nameof(id));
        }

        try
        {
            var attribute = _dbContext.Set<Attribute>()
                .Include(a => a.Type)
                .Include(a => a.Instance)
                .Include(a => a.Class)
                .FirstOrDefault(a => a.Id == id);
            if(attribute == null)
            {
                throw new ObjectNotFoundException($"Attribute with ID {id} not found.");
            }

            return attribute;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(InvalidAttributeException)
        {
            throw;
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }
}
