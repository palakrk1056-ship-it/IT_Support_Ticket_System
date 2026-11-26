using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TicketSystem.Web.Models;

namespace TicketSystem.Web.Services
{
    public class TicketApiService
    {
        private readonly HttpClient _httpClient;

        public TicketApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<TicketViewModel>> GetAllTicketsAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<TicketViewModel>>("api/Tickets") 
                ?? new List<TicketViewModel>();
        }

        public async Task<TicketViewModel?> GetTicketByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<TicketViewModel>($"api/Tickets/{id}");
        }

        public async Task<bool> CreateTicketAsync(TicketViewModel ticket)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Tickets", ticket);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateTicketAsync(int id, TicketViewModel ticket)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Tickets/{id}", ticket);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTicketAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Tickets/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
