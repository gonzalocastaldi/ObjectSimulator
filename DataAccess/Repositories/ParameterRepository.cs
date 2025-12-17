using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class ParameterRepository(DbContext dbContext) : IParameterRepository
{
    private readonly DbContext _dbContext = dbContext;

    public void Add(Parameter parameter)
    {
        try
        {
            _dbContext.Set<Parameter>().Add(parameter);
            _dbContext.SaveChanges();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public bool Exists(string name)
    {
        try
        {
            return _dbContext.Set<Parameter>().Any(p => p.Name == name);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public List<Parameter> GetAllParameters()
    {
        try
        {
            return _dbContext.Set<Parameter>()
                .Include(p => p.Type)
                .ToList();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void DeleteParameter(Parameter parameterToDelete)
    {
        try
        {
            if(parameterToDelete != null)
            {
                _dbContext.Set<Parameter>().Remove(parameterToDelete);
                _dbContext.SaveChanges();
            }
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public Parameter? GetParameterById(Guid parameterId)
    {
        try
        {
            return _dbContext.Set<Parameter>()
                .Include(p => p.Type)
                .Include(p => p.Instance)
                .Include(p => p.Method)
                .FirstOrDefault(p => p.Id == parameterId);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public List<Parameter> GetParametersOfMethod(Guid methodId)
    {
        try
        {
            return _dbContext.Set<Parameter>().Where(p => p.Method.Id == methodId).ToList();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void UpdateParameter(Parameter parameterUpdated)
    {
        try
        {
            var parameterToUpdate = _dbContext.Set<Parameter>().FirstOrDefault(p => p.Id == parameterUpdated.Id);

            if(parameterToUpdate != null)
            {
                parameterToUpdate.Name = parameterUpdated.Name;
                parameterToUpdate.Type = parameterUpdated.Type;
                _dbContext.SaveChanges();
            }
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }
}
