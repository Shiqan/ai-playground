using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.AI;
using Qdrant.Client.Grpc;

// This assumes you're already running:
//
// - Ollama with "all-minilm" available (e.g. `ollama pull all-minilm` then `ollama serve`)
// - Qdrant in Docker (e.g., `docker run -p 6333:6333 -p 6334:6334 -v qdrant_storage:/qdrant/storage:z -d qdrant/qdrant`)

var embeddingGenerator =
    new OllamaEmbeddingGenerator(new Uri("http://127.0.0.1:11434"), modelId: "all-minilm");

var qdrantClient = new Qdrant.Client.QdrantClient("127.0.0.1");
if (!await qdrantClient.CollectionExistsAsync("artwork"))
{
    await qdrantClient.CreateCollectionAsync("artwork", new VectorParams { Size = 384, Distance = Distance.Cosine });
}

// Define the CSV file path
var artworkCsvPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "./artwork-data.csv"));

// Read and process the CSV file
using var reader = new StreamReader(artworkCsvPath);
using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

// Register the custom mapping for Artwork
csv.Context.RegisterClassMap<ArtworkMap>();
var artworks = csv.GetRecords<Artwork>().ToList();

using var httpClient = new HttpClient();

const int batchSize = 32;

ulong artworkPointId = 0;

for (var i = 0; i < artworks.Count; i += batchSize)
{
    var batch = artworks.Skip(i).Take(batchSize).ToList();

    // Download images and generate embeddings in parallel
    var tasks = batch.Select(async artwork =>
    {
        try
        {
            using var response = await httpClient.GetAsync(artwork.ImageUrl);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Failed to download image for '{artwork.Title}': {response.StatusCode} {response.ReasonPhrase}");
                return null;
            }
            var imageBytes = await response.Content.ReadAsByteArrayAsync();
            var imageBase64 = Convert.ToBase64String(imageBytes);
            var embeddings = await embeddingGenerator.GenerateAsync([imageBase64]);
            var embedding = embeddings[0];

            return new PointStruct
            {
                Id = ++artworkPointId,
                Vectors = embedding.Vector.ToArray(),
                Payload =
                {
                    ["title"] = artwork.Title,
                    ["author"] = artwork.Author,
                    ["image_url"] = artwork.ImageUrl
                }
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing '{artwork.Title}': {ex.Message}");
            return null;
        }
    });

    // Limit parallelism
    var results = await Task.WhenAll(tasks);

    var validPoints = results.Where(p => p is not null).ToList();
    if (validPoints.Count > 0)
    {
        await qdrantClient.UpsertAsync("artwork", validPoints);
        Console.WriteLine($"Uploaded batch of {validPoints.Count} artworks.");
    }
}

// Artwork class to map CSV data
public record Artwork
{
    public string Title { get; init; }
    public string Author { get; init; }
    public string ImageUrl { get; init; }
}

// Custom mapping for Artwork
public sealed class ArtworkMap : ClassMap<Artwork>
{
    public ArtworkMap()
    {
        Map(a => a.Title).Name("title");
        Map(a => a.Author).Name("author");
        Map(a => a.ImageUrl).Name("image_url");
    }
}
