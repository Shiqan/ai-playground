using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;

// Build configuration
var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddUserSecrets<Program>()
    .Build();

var openAiConfig = configuration.GetRequiredSection("OpenAI");
var modelId = openAiConfig["ModelId"];

// Create a kernel with OpenAI chat completion
var kernelBuilder = Kernel.CreateBuilder();
#pragma warning disable SKEXP0070 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
kernelBuilder.AddOllamaChatCompletion(
    modelId: modelId,
    endpoint: new Uri("http://localhost:11434"));
#pragma warning restore SKEXP0070 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
var kernel = kernelBuilder.Build();

var agent = new ChatCompletionAgent()
{
    Instructions = "Answer questions about C# and .NET",
    Name = "C# Agent",
    Kernel = kernel
};

var chat = new ChatHistoryAgentThread(
[
    new ChatMessageContent(AuthorRole.User, "What are the 3 scopes for DI, and describe the difference of each"),
]);


await foreach (var response in agent.InvokeAsync(chat))
{
    chat.ChatHistory.Add(response);
    Console.WriteLine($"{response.Message.Role}: {response.Message.Content}");
}
