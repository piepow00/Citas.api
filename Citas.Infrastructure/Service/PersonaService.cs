using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Citas.Infrastructure.Service
{
    using Citas.Domain.Contracts;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    public class PersonaService : IPersonaService
    {
        private readonly HttpClient _httpClient;

        public PersonaService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:44303/");
        }

        public async Task<bool> ExistePaciente(int pacienteId)
        {
            var response = await _httpClient.GetAsync($"api/personas/{pacienteId}");

            if (!response.IsSuccessStatusCode)
                return false;

            var content = await response.Content.ReadAsStringAsync();

            return content.Any();
        }

        public async Task<bool> ExisteMedico(int medicoId)
        {
            var response = await _httpClient.GetAsync($"api/personas/{medicoId}");

            if (!response.IsSuccessStatusCode)
                return false;

            var content = await response.Content.ReadAsStringAsync();

            return content.Any();
        }
    }
}
