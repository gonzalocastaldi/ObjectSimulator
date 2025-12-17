using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class VariableRepository(DbContext dbContext) : IVariableRepository
{
    private readonly DbContext _dbContext = dbContext;

    public void Add(Variable variable)
    {
        try
        {
            _dbContext.Set<Variable>().Add(variable);
            _dbContext.SaveChanges();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public bool Exists(Guid variableId)
    {
        try
        {
            return _dbContext.Set<Variable>().Any(v => v.Id == variableId);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public List<Variable> GetAllVariables()
    {
        try
        {
            return _dbContext.Set<Variable>()
                .Include(v => v.Type)
                .ToList();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public Variable? GetVariableById(Guid variableId)
    {
        try
        {
            return _dbContext.Set<Variable>()
                .Include(v => v.Name)
                .Include(v => v.Type)
                .FirstOrDefault(v => v.Id == variableId);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public List<Variable> GetVariablesOfMethod(Guid methodId)
    {
        try
        {
            return _dbContext.Set<Variable>().Where(v => v.Method.Id == methodId).ToList();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void DeleteVariable(Variable variableToDelete)
    {
        try
        {
            if(variableToDelete != null)
            {
                _dbContext.Set<Variable>().Remove(variableToDelete);
                _dbContext.SaveChanges();
            }
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void UpdateVariable(Variable variableUpdated)
    {
        try
        {
            var variableToUpdate = _dbContext.Set<Variable>().FirstOrDefault(v => v.Id == variableUpdated.Id);

            if(variableToUpdate != null)
            {
                variableToUpdate.Name = variableUpdated.Name;
                variableToUpdate.Type = variableUpdated.Type;
                _dbContext.SaveChanges();
            }
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }
}
