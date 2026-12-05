using FrontedBlazor.Clients;
using FrontedBlazor.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

//Geting the URL of agency app from the configuration file
var agencyAppUrl = builder.Configuration["travelAgencyApiUrl"] ?? throw new Exception ("Api URL is not set");

builder.Services.AddHttpClient<VacationClients>(client => client.BaseAddress = new Uri(agencyAppUrl));
builder.Services.AddHttpClient<CountryClient>(client => client.BaseAddress = new Uri(agencyAppUrl));
builder.Services.AddHttpClient<LocationClient>(client => client.BaseAddress = new Uri(agencyAppUrl));
builder.Services.AddHttpClient<VacationTypeClient>(client => client.BaseAddress = new Uri(agencyAppUrl));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

//Redirection HTTP request to HTTPS
app.UseHttpsRedirection();

//Static server files in wwwroot folder
app.UseStaticFiles();

//Protects from cross-site request forgery attacks
app.UseAntiforgery();

// maps RazorComponents to the app component & enable server-side rendering of the components 
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
