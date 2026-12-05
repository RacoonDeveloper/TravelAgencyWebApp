using FrontedBlazor.Models;

namespace FrontedBlazor.Clients
{
    public class VacationClients(HttpClient httpClient)
    {
        //GET all vacations to the page
        public async Task<Vacation[]> GetVacationsAsync() => await httpClient.GetFromJsonAsync<Vacation[]>("vacation") ?? [];

        //GET vacations by {id} to the page
        public async Task<Vacation> GetVacationByIdAsync(int id) => await httpClient.GetFromJsonAsync<Vacation>($"vacation/{id}") ?? throw new Exception("Could not find vacations by its ID.");

        //ADD a new vacation
        public async Task AddVacationsAsync(Vacation vacation) => await httpClient.PostAsJsonAsync("vacation", vacation);

        //UPDATE vacation {id} data
        public async Task UpdateVacationAsync(Vacation vacation) => await httpClient.PutAsJsonAsync($"vacation/{vacation.Id}", vacation);

        //DELETE vacation {id} 
        public async Task DeleteVacationAsync(int id) => await httpClient.DeleteAsync($"vacation/{id}");
    } 
}
