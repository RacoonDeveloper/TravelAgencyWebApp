using Microsoft.EntityFrameworkCore;
using WebASPProject.Data;
using WebASPProject.Entities;

namespace WebASPProject.Endpoints
{
    public static class LocationEndpoints
    {
        public static RouteGroupBuilder MapLocationEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("location").WithParameterValidation();

            //GET/location
            group.MapGet("/", async (AgencyContext agencyContext) => await agencyContext.Locations.ToListAsync());

            //GET/location/{id}
            group.MapGet("/{id}", async (AgencyContext agencyContext, int id) =>
            {
                Location? location = await agencyContext.Locations.FirstOrDefaultAsync(x => x.Id == id);
                return location is null ? Results.NotFound() : Results.Ok(location);
            });

            //GET/location/{name}
            group.MapGet("/name/{name}", async (AgencyContext agencyContext, string name) =>
            {
                Location? location = await agencyContext.Locations.FirstOrDefaultAsync(x => x.Name == name);
                return location is null ? Results.NotFound() : Results.Ok(location);
            });

            return group;
        }
    }
}
