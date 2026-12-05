using Microsoft.EntityFrameworkCore;
using WebASPProject.Data;
using WebASPProject.Entities;

namespace WebASPProject.Endpoints
{
    public static class CountryEndpoints
    {
        public static RouteGroupBuilder MapCountryEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("country").WithParameterValidation();

            //GET/country
            group.MapGet("/", async (AgencyContext agencyContext) => await agencyContext.Countries.ToListAsync());

            //GET/country/{id}
            group.MapGet("/{id}", async (AgencyContext agencyContext, int id) =>
            {
                Country? country = await agencyContext.Countries.FirstOrDefaultAsync(x => x.Id == id);
                return country is null ? Results.NotFound() : Results.Ok(country);
            });

            //GET/country/{name}
            group.MapGet("/name/{name}", async (AgencyContext agencyContext, string name) =>
            {
                Country? country = await agencyContext.Countries.FirstOrDefaultAsync(x => x.Name == name);
                return country is null ? Results.NotFound() : Results.Ok(country);
            });

            return group;
        }
    }
}
    