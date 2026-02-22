using Carter;
using Microsoft.AspNetCore.Http.HttpResults;
using TecnomBoxesApi.Application.DTOs;
using TecnomBoxesApi.Application.Interfaces;

namespace TecnomBoxesApi.Api.Modules;

public class WorkshopModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/workshops")
            .WithTags("Workshops");

        group.MapGet("", GetActiveWorkshops)
            .WithName("GetActiveWorkshops")
            .WithSummary("Get all active workshops")
            .Produces<IEnumerable<WorkshopDto>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status500InternalServerError);
    }

    private static async Task<Results<Ok<IEnumerable<WorkshopDto>>, ProblemHttpResult>> GetActiveWorkshops(
        IWorkshopService workshopService)
    {
        try
        {
            var workshops = await workshopService.GetActiveWorkshopsAsync();
            var workshopsDto = workshops.Select(w => new WorkshopDto
            {
                Id = w.Id,
                Name = w.Name,
                Address = w.Address,
                Phone = w.Phone ?? string.Empty,
                Email = w.Email ?? string.Empty,
                IsActive = w.IsActive
            });

            return TypedResults.Ok(workshopsDto);
        }
        catch (Exception e)
        {
            return TypedResults.Problem(
                title: "Internal Server Error",
                detail: $"An error occurred while retrieving workshops: {e.Message}",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}