using Microsoft.EntityFrameworkCore;
using WebASPProject.Data;
using WebASPProject.Entities;

namespace WebASPProject.Endpoints
{
    public static class AgencyEndpoints
    {
        //Extension Method
        public static RouteGroupBuilder MapAgencyEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("vacation").WithParameterValidation();

            //GET /vacations 
            group.MapGet("/",  async (AgencyContext agencyContext) => await agencyContext.Vacations
            .Include("Type")
            .Include("Location")
            .Include("Country")
            .ToListAsync());

            //GET /vacations{id}
            group.MapGet("/{id}", async (AgencyContext agencyContext, int id) =>
            {
                Vacation? vacation = await agencyContext.Vacations
                .Include("Country")
                .Include("Type")
                .Include("Location")
                .FirstOrDefaultAsync(x => x.Id == id);

                return vacation is null? Results.NotFound() : Results.Ok(vacation);
            });


            //POST /vacation
            group.MapPost("/", async (Vacation newVacation, AgencyContext agencyContext) =>
            {
                newVacation.Country = await agencyContext.Countries.FirstOrDefaultAsync(x => x.Id == newVacation.CountryId);
                agencyContext.Vacations.Add(newVacation);
                await agencyContext.SaveChangesAsync();
                return Results.Created($"/vacation/{newVacation.Id}", newVacation);
            });

            //PUT /vacation/{id}
            group.MapPut("/{id}", async (int id, Vacation updateVacation, AgencyContext agencyContext) =>
            {
                Vacation? vacation = await agencyContext.Vacations.FindAsync(id);

                //Checking if vacation exists in database
                if (vacation is null)
                {
                    return Results.NotFound();
                }

                //vacationContext.Entry(vacation).CurrentValues.SetValues(upadeVacation);

                //Checking updateing property 
                if (updateVacation == null)
                {
                    return Results.BadRequest("Data is missing");
                }
                //Checking vacation property for update 
                if (updateVacation is not null) { vacation.Country = updateVacation.Country; }
                if (updateVacation.LocationId != 0) { vacation.LocationId = updateVacation.LocationId; vacation.Location = agencyContext.Locations.Find(updateVacation.LocationId); }
                if (updateVacation.TypeId != 0) { vacation.TypeId = updateVacation.TypeId; vacation.Type = agencyContext.VacationTypes.Find(updateVacation.TypeId); }
                if (updateVacation.Duration != 0 ) { vacation.Duration = updateVacation.Duration; }
                if (updateVacation.Price !=0 ) { vacation.Price = updateVacation.Price; }
                if (updateVacation.PublishDate != default) { vacation.PublishDate = updateVacation.PublishDate; }

                agencyContext.Vacations.Update(vacation);
                await agencyContext.SaveChangesAsync();
                return Results.NoContent();
            });

            //DELETE/{id}
            group.MapDelete("/{id}", async (int id, AgencyContext agencyContext) => 
            {
                // vacations.RemoveAll(vacation => vacation.Id == id);
                Vacation? vacation = await agencyContext.Vacations.FindAsync(id);
                if (vacation is null)
                {
                    return Results.NotFound();
                }

                agencyContext.Vacations.Remove(vacation);
                await agencyContext.SaveChangesAsync();

                return Results.NoContent();
            });

            return group;
        }
    }
}
