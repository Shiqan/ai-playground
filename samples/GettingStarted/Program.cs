using System.ComponentModel;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

// Build configuration
var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddUserSecrets<Program>()
    .Build();

// Retrieve OpenAI settings using GetRequiredSection
var openAiConfig = configuration.GetRequiredSection("OpenAI");
var modelId = openAiConfig["ModelId"];
var apiKey = openAiConfig["ApiKey"];

// Create a kernel with OpenAI chat completion
var kernelBuilder = Kernel.CreateBuilder();
kernelBuilder.AddOpenAIChatCompletion(modelId: modelId, apiKey: apiKey);
kernelBuilder.Plugins.AddFromType<SuperheroFactory>();
var kernel = kernelBuilder.Build();

Console.WriteLine("Example 1: Asking for superhero creation without plugin invocation.");
Console.WriteLine(await kernel.InvokePromptAsync("Create a superhero with super strength and flight."));

OpenAIPromptExecutionSettings settings = new() { FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() };
Console.WriteLine("Example 2: Asking for superhero creation with auto function invocation.");
Console.WriteLine(await kernel.InvokePromptAsync("Create a superhero with super speed and laser vision.", new(settings)));

/// <summary>
/// A plugin that creates superheroes.
/// </summary>
public sealed class SuperheroFactory
{
    [KernelFunction]
    [Description("Creates a superhero with specified powers and attributes.")]
    public SuperheroDetails CreateSuperhero(
        [Description("The name of the superhero")] string name,
        [Description("The list of powers the superhero possesses")] string[] powers)
    {
        return new()
        {
            Name = name,
            Powers = powers,
            OriginStory = $"Born with extraordinary abilities, {name} uses their powers for the greater good."
        };
    }
}

/// <summary>
/// Semantic Kernel will automatically 'know' the properties of this class, and use them in the generated response.
/// </summary>
public class SuperheroDetails
{
    public string Name { get; init; }
    public string[] Powers { get; init; }
    public string OriginStory { get; init; }
}
