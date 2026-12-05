using Microsoft.EntityFrameworkCore;
using WebASPProject.Data;
using WebASPProject.Endpoints;

var builder = WebApplication.CreateBuilder(args);
//Use conection string from appsettings.json
builder.Services.AddDbContext<AgencyContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("WebASPProjectDB")));

var app = builder.Build();

//Asynchronous method to seed data  into database
using(var scope= app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AgencyContext>();
        await context.Database.MigrateAsync(); 
    }
    catch(Exception ex)
    {
       Console.WriteLine($"An error was ocurred while migrating the database: {ex.Message}");
    }
}
 
app.MapGet("/", () => "");
app.MapAgencyEndpoints();
app.MapCountryEndpoints(); 
app.MapLocationEndpoints();
app.MapTypeEndpoints();

//Finish with CRUD => Create frontend (requierd)

app.Run();
