using Models.Responses.MethodExecutionResponse;

namespace TransformerReflection;

public class TransformerManager
{
    private readonly LoadAssembly<ITransform> _loadAssembly;
    private readonly string _pluginsPath;
    private readonly Dictionary<string, ITransform> _transformers;

    public TransformerManager(string? customPluginsPath = null)
    {
        if(string.IsNullOrEmpty(customPluginsPath))
        {
            var currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var solutionRoot = Directory.GetParent(currentDirectory)?.Parent?.Parent?.Parent?.Parent?.FullName;
            _pluginsPath = Path.Combine(solutionRoot ?? currentDirectory, "Plugins");
        }
        else
        {
            _pluginsPath = customPluginsPath;
        }

        if(!Directory.Exists(_pluginsPath))
        {
            Directory.CreateDirectory(_pluginsPath);
        }

        _loadAssembly = new LoadAssembly<ITransform>(_pluginsPath);
        _transformers = [];
        LoadTransformers();
    }

    private void LoadTransformers()
    {
        try
        {
            var implementations = _loadAssembly.GetImplementations();

            if(implementations.Count == 0)
            {
                Console.WriteLine("No se encontraron implementaciones de transformadores");
                return;
            }

            for(var i = 0; i < implementations.Count; i++)
            {
                try
                {
                    var transformer = _loadAssembly.GetImplementation(i);
                    if(transformer == null)
                    {
                        Console.WriteLine($"No se pudo crear la instancia del transformador {implementations[i]}");
                        continue;
                    }

                    var formatName = transformer.GetFormatName();
                    _transformers[formatName] = transformer;
                }
                catch(Exception ex)
                {
                    Console.WriteLine($"Error al cargar transformador {implementations[i]}: {ex.Message}");
                }
            }
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Error al cargar transformadores: {ex.Message}");
        }
    }

    public List<string> GetAvailableFormats()
    {
        return _transformers.Keys.ToList();
    }

    public string TransformResponse(ExecutionResponse response, string format)
    {
        LoadTransformers();

        if(_transformers.TryGetValue(format, out var transformer))
        {
            return transformer.Transform(response);
        }

        throw new ArgumentException($"No se encontró un transformador para el formato: {format}");
    }
}
