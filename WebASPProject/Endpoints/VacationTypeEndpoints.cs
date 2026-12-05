using Microsoft.EntityFrameworkCore;
using WebASPProject.Data;
using WebASPProject.Entities;

namespace WebASPProject.Endpoints
{
    public static class VacationTypeEndpoints
    {
        public static RouteGroupBuilder MapTypeEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("type").WithParameterValidation();

            //GET/type
            group.MapGet("/", async (AgencyContext agencyContext) => await agencyContext.VacationTypes.ToListAsync());

            //GET/type/{id}
            group.MapGet("/{id}", async (AgencyContext agencyContext, int id) =>
            {
                VacationType? type = await agencyContext.VacationTypes.FirstOrDefaultAsync(x => x.Id == id);
                return type is null ? Results.NotFound() : Results.Ok(type);
            });
            return group;
        }
    }
}
