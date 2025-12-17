using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class ClassRepository(DbContext dbContext) : IClassRepository
{
    private readonly DbContext _dbContext = dbContext;

    public List<Class> GetAllClasses()
    {
        try
        {
            return _dbContext.Set<Class>()
                .Include(c => c.ParentClass)
                .Include(c => c.Attributes)
                .Include(c => c.Methods)
                .ThenInclude(m => m.Parameters)
                .Include(c => c.Methods)
                .ThenInclude(m => m.LocalVariables)
                .Include(c => c.ClassNamespace)
                .ThenInclude(n => n.Classes)
                .Include(c => c.ClassNamespace)
                .ThenInclude(n => n.Interfaces)
                .Include(c => c.ClassNamespace)
                .ThenInclude(n => n.Children)
                .ToList();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public Class? GetClassById(Guid classId)
    {
        try
        {
            return _dbContext.Set<Class>()
                .Include(c => c.ParentClass)
                .Include(c => c.Attributes)
                .Include(c => c.Methods)
                .Include(c => c.ClassNamespace)
                .ThenInclude(n => n.Classes)
                .Include(c => c.ClassNamespace)
                .ThenInclude(n => n.Interfaces)
                .Include(c => c.ClassNamespace)
                .ThenInclude(n => n.Children)
                .FirstOrDefault(c => c.Id == classId);
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void CreateClass(Class classToCreate)
    {
        try
        {
            foreach(var method in classToCreate.Methods ?? Enumerable.Empty<Method>())
            {
                for(var i = 0; i < (method.InvokedMethods?.Count ?? 0); i++)
                {
                    var invokedMethod = method.InvokedMethods[i];
                    if(invokedMethod == null)
                    {
                        continue;
                    }

                    // Si el método invocado ya existe en la base, adjúntalo
                    if(_dbContext.Set<Method>().Any(m => m.Id == invokedMethod.Id))
                    {
                        _dbContext.Attach(invokedMethod);
                    }
                    else
                    {
                        // Si es nuevo, agrégalo explícitamente
                        _dbContext.Add(invokedMethod);
                    }
                }
            }

            _dbContext.Set<Class>().Add(classToCreate);
            _dbContext.SaveChanges();
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void UpdateClass(Class classUpdated)
    {
        try
        {
            var classToUpdate = _dbContext.Set<Class>().FirstOrDefault(c => c.Id == classUpdated.Id);

            if(classToUpdate != null)
            {
                classToUpdate.Name = classUpdated.Name;
                classToUpdate.IsAbstract = classUpdated.IsAbstract;
                classToUpdate.IsSealed = classUpdated.IsSealed;
                classToUpdate.ParentClass = classUpdated.ParentClass;
                classToUpdate.Attributes = classUpdated.Attributes;
                classToUpdate.Methods = classUpdated.Methods;
                _dbContext.SaveChanges();
            }
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void UpdateClassWithClassToUpdateId(Class classUpdated, Guid classToUpdateId)
    {
        try
        {
            var classToUpdate = _dbContext.Set<Class>()
                .Include(c => c.ParentClass)
                .Include(c => c.Attributes)
                .Include(c => c.Methods)
                .Include(c => c.ClassNamespace)
                .ThenInclude(n => n.Classes)
                .ThenInclude(n => n.Interfaces)
                .FirstOrDefault(c => c.Id == classToUpdateId);

            if(classToUpdate != null)
            {
                classToUpdate.Name = classUpdated.Name;
                classToUpdate.IsAbstract = classUpdated.IsAbstract;
                classToUpdate.IsSealed = classUpdated.IsSealed;
                classToUpdate.ParentClass = classUpdated.ParentClass;
                _dbContext.SaveChanges();
            }
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public void DeleteClass(Class classToDelete)
    {
        try
        {
            if(classToDelete != null)
            {
                _dbContext.Set<Class>().Remove(classToDelete);
                _dbContext.SaveChanges();
            }
        }
        catch(Exception exception)
        {
            throw new UnknownRepositoryException(exception.Message);
        }
    }

    public Class? GetClassByName(string className)
    {
        try
        {
            var classEntity = _dbContext.Set<Class>()
                .Include(c => c.ParentClass)
                .ThenInclude(pc => pc.Attributes)
                .ThenInclude(a => a.Type)
                .Include(c => c.ParentClass)
                .ThenInclude(pc => pc.Methods)
                .Include(c => c.ParentClass)
                .ThenInclude(pc => pc.ChildClasses)
                .Include(c => c.Attributes)
                .ThenInclude(a => a.Type)
                .Include(c => c.Methods)
                .Include(c => c.ClassNamespace)
                .ThenInclude(n => n.Classes)
                .Include(c => c.ClassNamespace)
                .ThenInclude(n => n.Interfaces)
                .Include(c => c.ClassNamespace)
                .ThenInclude(n => n.Children)
                .FirstOrDefault(c => c.Name == className);

            return classEntity;
        }
        catch(Exception e)
        {
            throw new UnknownRepositoryException(e.Message);
        }
    }
}
