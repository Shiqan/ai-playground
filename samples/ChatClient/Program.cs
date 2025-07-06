using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;

// Build configuration
var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddUserSecrets<Program>()
    .Build();

var openAiConfig = configuration.GetRequiredSection("OpenAI");
var modelId = openAiConfig["ModelId"];
var apiKey = openAiConfig["ApiKey"];

var client = new OpenAI.Chat.ChatClient(modelId, apiKey)
    .AsIChatClient();

var raiseAlert = AIFunctionFactory.Create((string image, string alert) =>
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Image: {image}, Alert: {alert}");
    Console.ResetColor();
});
var chatOptions = new ChatOptions { Tools = [raiseAlert] };


var dir = Path.Combine(AppContext.BaseDirectory, "../../../images/");
foreach (var imagePath in Directory.GetFiles(dir, "*.jpg"))
{
    var message = new ChatMessage(ChatRole.User, $$"""
        Extract information from this image {{imagePath}}.
        Raise an alert if you think the image does not contain relevant information.
        """);
    message.Contents.Add(new DataContent(File.ReadAllBytes(imagePath), "image/jpg"));
    var result = await client.GetResponseAsync<ImageResult>([message]);

    if (result.TryGetResult(out var imageResult))
    {
        Console.WriteLine(result);
    }
    else
    {
        Console.WriteLine("No relevant information found in the image.");
    }
}

internal class ImageResult
{
    public string Description { get; set; } = "";
    public Location Location { get; set; }
    public Quality? Quality { get; set; }
}

internal enum Location
{
    LivingRoom,
    Kitchen,
    Bedroom,
    Bathroom,
    DiningRoom,
    Office,
    Garden,
    Attic,
    Garage,
    Basement,
    Balcony,
    Hallway,
    Porch,
    Terrace,
    LaundryRoom,
    Pantry,
    Closet,
    Roof,
    Playroom,
    Study,
    Sunroom,
    Workshop,
    PoolArea,
    HomeTheater
}

/// <summary>
/// Represents the quality or condition of a location (e.g., cleanliness, maintenance).
/// Only when relevant, such as when the image is of the kitchen or bathroom.
/// </summary>
internal enum Quality
{
    Excellent,
    Good,
    Fair,
    Poor
}
