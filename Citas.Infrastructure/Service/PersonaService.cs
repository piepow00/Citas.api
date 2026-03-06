using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;

namespace Citas.Infrastructure.Service
{
    using Citas.Domain.Contracts;

    public class PersonaService : IPersonaService
    {
        private readonly HttpClient _httpClient;

        public PersonaService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:44303/") };
        }

        private void CopyAuthorizationFromCurrentRequest()
        {
            var ctx = HttpContext.Current;
            if (ctx == null)
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
                return;
            }

            var authHeader = ctx.Request.Headers["Authorization"];
            if (string.IsNullOrWhiteSpace(authHeader))
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
                return;
            }

            if (AuthenticationHeaderValue.TryParse(authHeader, out var parsed))
            {
                _httpClient.DefaultRequestHeaders.Authorization = parsed;
            }
            else
            {
                var parts = authHeader.Split(new[] { ' ' }, 2);
                if (parts.Length == 2)
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(parts[0], parts[1]);
            }
        }

        public async Task<bool> ExistePaciente(int pacienteId)
        {
            CopyAuthorizationFromCurrentRequest();

            var response = await _httpClient.GetAsync($"api/personas/{pacienteId}").ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
                return false;

            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            return content.Any();
        }

        public async Task<bool> ExisteMedico(int medicoId)
        {
            CopyAuthorizationFromCurrentRequest();

            var response = await _httpClient.GetAsync($"api/personas/{medicoId}").ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
                return false;

            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            return content.Any();
        }
    }
}