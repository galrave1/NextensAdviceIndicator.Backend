using NextensAdviceIndicator.Core.Models;
using NextensAdviceIndicator.Infrastructure;

namespace NextensAdviceIndicator.Backend.Maps
{
    /// <summary>
    /// used for testing purposes only, will return all data
    /// </summary>
    public static class DataMaps
    {
        public static IEndpointRouteBuilder MapData(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/data")
                              .WithTags("Data");

            group.MapGet("/", async (IBlobRepository repo, CancellationToken ct) =>
            {
                var blobs = await repo.GetAllAsync(ct);
                return Results.Ok(blobs);
            })
            .WithName("GetData")
            .Produces<IEnumerable<ClientYear>>(StatusCodes.Status200OK);

            return routes;
        }
    }
}
