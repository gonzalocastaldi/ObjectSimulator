using IAdapter;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.MethodExecutionRequests;
using Models.Responses.MethodExecutionResponse;
using Moq;
using ObjectSimulator.Controllers;

namespace WebApiTest.Controllers;

[TestClass]
public class MethodExecutionControllerTest
{
    private Mock<IMethodExecutionAdapter>? _methodExecutionAdapterMock;
    private MethodExecutionController? _methodExecutionController;
    private string? _pluginsDirectory;

    private string GetSolutionRoot()
    {
        // En GitHub Actions, usar la ruta del workspace
        var githubWorkspace = Environment.GetEnvironmentVariable("GITHUB_WORKSPACE");
        if(!string.IsNullOrEmpty(githubWorkspace))
        {
            return githubWorkspace;
        }

        // En desarrollo local, usar el directorio de ejecución actual
        var currentDirectory = Directory.GetCurrentDirectory();
        var directory = new DirectoryInfo(currentDirectory);

        // Subir hasta encontrar el directorio raíz de la solución
        while(directory != null)
        {
            if(Directory.GetFiles(directory.FullName, "*.sln").Length > 0)
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        // Si no se encuentra el archivo .sln, usar el directorio de ejecución
        return currentDirectory;
    }

    [TestInitialize]
    public void Setup()
    {
        _methodExecutionAdapterMock = new Mock<IMethodExecutionAdapter>();
        _methodExecutionController = new MethodExecutionController(_methodExecutionAdapterMock.Object);

        // Crear directorio temporal para plugins
        _pluginsDirectory = Path.Combine(Path.GetTempPath(), $"Plugins_{Guid.NewGuid()}");
        Directory.CreateDirectory(_pluginsDirectory);

        // Obtener la ruta del directorio de la solución
        var solutionRoot = GetSolutionRoot();
        Console.WriteLine($"Ruta raíz de la solución: {solutionRoot}");

        // Buscar el DLL en las ubicaciones posibles
        var possiblePaths = new[]
        {
            Path.Combine(solutionRoot, "ReflectionTextPlain", "bin", "Debug", "net8.0", "ReflectionTextPlain.dll"),
            Path.Combine(solutionRoot, "ReflectionTextPlain", "bin", "Release", "net8.0", "ReflectionTextPlain.dll"),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReflectionTextPlain.dll")
        };

        var dllFound = false;
        foreach(var path in possiblePaths)
        {
            Console.WriteLine($"Buscando DLL en: {path}");
            if(File.Exists(path))
            {
                Console.WriteLine($"DLL encontrado en: {path}");
                File.Copy(path, Path.Combine(_pluginsDirectory, "ReflectionTextPlain.dll"));
                dllFound = true;
                break;
            }
        }

        if(!dllFound)
        {
            var errorMessage = $"No se encontró el archivo ReflectionTextPlain.dll. Se buscó en:\n" +
                string.Join("\n", possiblePaths.Select(p => $"- {p}"));
            Console.WriteLine(errorMessage);
            throw new FileNotFoundException(errorMessage);
        }

        // Configurar el directorio de plugins en el TransformerManager
        var transformerManagerField = typeof(MethodExecutionController).GetField("_transformerManager",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        if(transformerManagerField != null)
        {
            Console.WriteLine($"Configurando TransformerManager con directorio: {_pluginsDirectory}");
            var transformerManager = new TransformerReflection.TransformerManager(_pluginsDirectory);
            transformerManagerField.SetValue(_methodExecutionController, transformerManager);
        }
        else
        {
            Console.WriteLine("No se pudo encontrar el campo _transformerManager en MethodExecutionController");
        }
    }

    [TestCleanup]
    public void Cleanup()
    {
        if(Directory.Exists(_pluginsDirectory))
        {
            Directory.Delete(_pluginsDirectory, true);
        }
    }

    [TestMethod]
    public void RunExecution_WhenRequestIsValid_ShouldReturnContentResult()
    {
        var executionRequest = new ExecutionRequest
        {
            ReferenceType = "ClassA",
            ObjectToCreateType = "ClassB",
            ReferenceMethodToExecute = "MethodA(param1:Type1, param2:Type2)"
        };

        var executionResponse = new ExecutionResponse
        {
            Response = "ClassA.MethodA(Type1, Type2) -> ClassB.MethodA(Type1, Type2)"
        };

        _methodExecutionAdapterMock!.Setup(adapter => adapter.ExecuteMethod(executionRequest))
            .Returns(executionResponse);

        var result = _methodExecutionController!.RunExecution(executionRequest, "text/plain");

        Assert.IsInstanceOfType(result, typeof(ContentResult));
        var contentResult = result as ContentResult;
        Assert.IsNotNull(contentResult);
        Assert.AreEqual("text/plain", contentResult.ContentType);
        Assert.AreEqual(executionResponse.Response, contentResult.Content);

        _methodExecutionAdapterMock.Verify(adapter => adapter.ExecuteMethod(executionRequest), Times.Once);
    }

    [TestMethod]
    public void RunExecution_WhenAdapterThrowsException_ShouldPropagateException()
    {
        var executionRequest = new ExecutionRequest
        {
            ReferenceType = "ClassA",
            ObjectToCreateType = "ClassB",
            ReferenceMethodToExecute = "MethodA(param1:Type1, param2:Type2)"
        };

        _methodExecutionAdapterMock!.Setup(adapter => adapter.ExecuteMethod(executionRequest))
            .Throws(new InvalidOperationException("Error executing method"));

        var exception = Assert.ThrowsException<InvalidOperationException>(
            () => _methodExecutionController!.RunExecution(executionRequest, "text/plain"));
        Assert.AreEqual("Error executing method", exception.Message);

        _methodExecutionAdapterMock.Verify(adapter => adapter.ExecuteMethod(executionRequest), Times.Once);
    }

    [TestMethod]
    public void RunExecution_WhenThereAreNoImplementations_ShouldReturnEmptyContent()
    {
        var executionRequest = new ExecutionRequest
        {
            ReferenceType = "ClassA",
            ObjectToCreateType = "ClassB",
            ReferenceMethodToExecute = "MethodA(param1:Type1, param2:Type2)"
        };

        _methodExecutionAdapterMock!.Setup(adapter => adapter.ExecuteMethod(executionRequest))
            .Returns(new ExecutionResponse { Response = string.Empty });

        var result = _methodExecutionController!.RunExecution(executionRequest, "text/plain");

        Assert.IsInstanceOfType(result, typeof(ContentResult));
        var contentResult = result as ContentResult;
        Assert.IsNotNull(contentResult);
        Assert.AreEqual("text/plain", contentResult.ContentType);
        Assert.AreEqual(string.Empty, contentResult.Content);

        _methodExecutionAdapterMock.Verify(adapter => adapter.ExecuteMethod(executionRequest), Times.Once);
    }
}
