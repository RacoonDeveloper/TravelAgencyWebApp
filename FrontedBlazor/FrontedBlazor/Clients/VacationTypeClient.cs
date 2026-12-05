using FrontedBlazor.Models;

namespace FrontedBlazor.Clients
{
    public class VacationTypeClient(HttpClient httpClient)
    {
        public async Task<VacationType[]> GetVacationTypesAsync() => await httpClient.GetFromJsonAsync<VacationType[]>("/type") ?? [];
    }
}
