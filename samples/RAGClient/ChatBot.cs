using Microsoft.Extensions.AI;
using Microsoft.Extensions.Hosting;
using Qdrant.Client;

namespace RAGClient;

public class Chatbot(
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    QdrantClient qdrantClient)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        Console.ForegroundColor = ConsoleColor.Green;

        while (true)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\nYou: ");
            var userMessage = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(userMessage))
            {
                continue;
            }

            var filePath = userMessage.Trim();
            if (!File.Exists(filePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("File not found. Please provide a valid image path.");
                continue;
            }

            var searchResults = await SearchAsync(filePath);


            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Assistant: {string.Join<SearchResult>("\n", searchResults)}\n");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task<SearchResult[]> SearchAsync(string filePath)
    {
        var imageBytes = await File.ReadAllBytesAsync(filePath);
        var imageBase64 = Convert.ToBase64String(imageBytes);

        var embeddings = await embeddingGenerator.GenerateAsync([imageBase64]);
        var embedding = embeddings[0];

        var closestChunks = await qdrantClient.SearchAsync(
            collectionName: "artwork",
            vector: embedding.Vector.ToArray(),
            limit: 5);

        return [.. closestChunks.Select(c => new SearchResult(c.Score, (int)c.Id.Num, c.Payload["author"].StringValue, c.Payload["title"].StringValue, c.Payload["image_url"].StringValue))];
    }

    private record SearchResult(float Score, int Id, string Author, string Title, string ImageUrl);
}

