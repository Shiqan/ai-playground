using System.ComponentModel;
using System.Net.Http.Json;
using McpServer.Models;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public class ListingTools(HttpClient httpClient, ILogger<ListingTools> logger)
{
    [McpServerTool, Description("Get the information for a particular listing on funda")]
    public async Task<string> GetListingInformation([Description("The id of the listing")] int tinyId, 
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Fetching listing information for tinyId: {TinyId}", tinyId);
        var response = await httpClient.GetFromJsonAsync<ListingResponse?>($"{tinyId}", cancellationToken);

        if (response is null)
        {
            return "No information found for this particular listing.";
        }

        return Format(response);
    }

    private static string Format(ListingResponse response)
    {
        return $"""
            Address: {response.AddressDetails.Title}
            Price: {response.Price.SellingPrice}
            Living area: {response.FastView.LivingArea ?? "N/A"}
            Plot area: {response.FastView.PlotArea ?? "N/A"}
            Number of bedrooms: {response.FastView.NumberOfBedrooms ?? "N/A"}
            Energy Label: {response.FastView.EnergyLabel ?? "N/A"}
        """;
    }
}
