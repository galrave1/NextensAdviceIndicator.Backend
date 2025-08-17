using NextensAdviceIndicator.Core.Models;
using NextensAdviceIndicator.Core.Services;
using NextensAdviceIndicator.Infrastructure;

namespace NextensAdviceIndicator.Backend.Maps
{
    /// <summary>
    /// map the wealth tax reports
    /// </summary>
    public static class WealthReportsMaps
    {
        //TODO: add try/catch for error handling and logging
        public static IEndpointRouteBuilder MapWealthReports(this IEndpointRouteBuilder routes)
        {
            // Map the wealth tax reports endpoints
            RouteGroupBuilder g = routes.MapGroup("/api/reports/wealth")
                                        .WithTags("Reports");
            //create a GET endpoint to retrieve wealth tax reports
            g.MapGet("/", async (IBlobRepository repo, IWealthTaxReportService svc, CancellationToken ct) =>
                {
                    var dataBlobs = await repo.GetAllAsync(ct);
                    var res = svc.Build(dataBlobs);
                    return Results.Ok(res ?? Enumerable.Empty<WealthTaxReport>());
                })
            .WithName("GetWealthReports")
            .Produces<IEnumerable<WealthTaxReport>>(StatusCodes.Status200OK);

            return routes;
        }
    }
}
