using FrontedBlazor.Models;

namespace FrontedBlazor.Clients
{
    public class LocationClient(HttpClient httpClient)
    {
        public async Task<Location[]> GetLocationsAsync() => await httpClient.GetFromJsonAsync<Location[]>("/location") ?? [];
    }
}
