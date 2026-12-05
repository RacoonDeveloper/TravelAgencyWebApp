using FrontedBlazor.Models;

namespace FrontedBlazor.Clients
{
    public class CountryClient(HttpClient httpClient)
    {
        public async Task<Country[]> GetCountriesAsync() => await httpClient.GetFromJsonAsync<Country[]>("/country") ?? [];
    }
}
