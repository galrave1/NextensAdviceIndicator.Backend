using NextensAdviceIndicator.Core.Models;
using NextensAdviceIndicator.Core.Services;
using NextensAdviceIndicator.Infrastructure;

namespace NextensAdviceIndicator.Backend.Maps
{
    /// <summary>
    /// map the property growth reports
    /// </summary>
    public static class PropertyGrowthReportsMaps
    {
        //TODO: add try/catch for error handling and logging
        public static IEndpointRouteBuilder MapPropertyGrowthReports(this IEndpointRouteBuilder routes)
        {
            // map the property growth reports endpoints (create a GET endpoint to retrieve property growth reports)
            RouteGroupBuilder g = routes.MapGroup("/api/reports/property-growth")
                                        .WithTags("Reports");
           
            g.MapGet("/", async (IBlobRepository repo, IPropertyGrowthReportService svc, CancellationToken ct) =>
                {
                    var blobs = await repo.GetAllAsync(ct);
                    var res = svc.Build(blobs);
                    return Results.Ok(res ?? Enumerable.Empty<PropertyGrowthReport>());
                })
            .WithName("GetPropertyGrowthReports")
            .Produces<IEnumerable<PropertyGrowthReport>>(StatusCodes.Status200OK);

            return routes;
        }
    }
}
