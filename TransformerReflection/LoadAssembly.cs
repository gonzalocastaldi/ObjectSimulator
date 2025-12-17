using System.Reflection;

namespace TransformerReflection;

public sealed class LoadAssembly<TInterface>(string path)
    where TInterface : class
{
    private readonly DirectoryInfo directory = new(path);
    private List<Type> implementations = [];

    public List<string> GetImplementations()
    {
        try
        {
            var files = directory.GetFiles("*.dll").ToList();
            implementations = [];

            foreach(var file in files)
            {
                try
                {
                    Console.WriteLine($"Intentando cargar assembly: {file.FullName}");
                    var assemblyLoaded = Assembly.LoadFrom(file.FullName);
                    var loadedTypes = assemblyLoaded
                        .GetTypes()
                        .Where(t => t.IsClass && typeof(TInterface).IsAssignableFrom(t))
                        .ToList();

                    if(loadedTypes.Count == 0)
                    {
                        Console.WriteLine($"No se encontraron implementaciones de {typeof(TInterface).Name} en {file.Name}");
                        continue;
                    }

                    Console.WriteLine($"Implementaciones encontradas en {file.Name}: {string.Join(", ", loadedTypes.Select(t => t.FullName))}");
                    implementations = implementations
                        .Union(loadedTypes)
                        .ToList();
                }
                catch(Exception ex)
                {
                    Console.WriteLine($"Error al cargar {file.Name}: {ex.Message}");
                    Console.WriteLine($"Stack trace: {ex.StackTrace}");
                }
            }

            return implementations.ConvertAll(t => t.Name);
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Error al cargar implementaciones: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            return [];
        }
    }

    public TInterface GetImplementation(int index, params object[] args)
    {
        try
        {
            if(index < 0 || index >= implementations.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), $"El índice {index} está fuera de rango. Total de implementaciones: {implementations.Count}");
            }

            var type = implementations.ElementAt(index);
            Console.WriteLine($"Creando instancia de: {type.FullName}");
            var instance = Activator.CreateInstance(type, args) as TInterface;

            if(instance == null)
            {
                throw new InvalidOperationException($"No se pudo crear una instancia de {type.FullName}");
            }

            return instance;
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Error al crear instancia: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }
}
