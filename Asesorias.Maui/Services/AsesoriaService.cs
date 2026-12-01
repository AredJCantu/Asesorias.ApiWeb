using Asesorias.Maui.Helpers;
using AsesoriasCore.DTOs;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Asesorias.Maui.Services
{
    public class AsesoriaService
    {
        private HttpClient _client;
        public AsesoriaService(IHttpClientFactory factory)
        {
            _client = factory.CreateClient(ApiConfig.HttpClientName);
            string token = GetToken().Result;
            _client.DefaultRequestHeaders.Add("Authorization", "Bearer"+token);
        }

        public async Task<string> GetToken() {
            var token = await SecureStorage.GetAsync("JwtToken");
            return token?? "";
        }

        public async Task<List<AsesoriaDTO>> GetAllAsync() {
            try
            {
                var response = await _client.GetAsync("api/asesorias");
                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response);
                }
                var data = await response.Content.ReadFromJsonAsync<List<AsesoriaDTO>>();
                return data ?? [];
            }
            catch (JsonException)
            {
                throw new AsesoriasException("El servidor devolvió una respuesta no válida.");
            }
            catch (HttpRequestException)
            {
                throw new AsesoriasException("No se pudo conectar con el servidor. Verifique su conexión de red.");
            }
            catch (TaskCanceledException)
            {
                throw new AsesoriasException("La solicitud excedió el tiempo de espera. Intente nuevamente.");
            }
        }
        public async Task<DetallesAsesoriaDTO> PostAsync(CreateEditAsesoriaDTO dto) {
            try
            {
                var response = await _client.PostAsJsonAsync<CreateEditAsesoriaDTO>("api/asesorias",dto);
                if (!response.IsSuccessStatusCode) {
                    throw await BuildExceptionAsync(response);
                }
                var obj = await response.Content.ReadFromJsonAsync<DetallesAsesoriaDTO>();
                return obj ?? throw new AsesoriasException("Falló la conversión de la respuesta en POST api/asesorias");
            }
            catch (JsonException)
            {
                throw new AsesoriasException("El servidor devolvió una respuesta no válida.");
            }
            catch (HttpRequestException)
            {
                throw new AsesoriasException("No se pudo conectar con el servidor. Verifique su conexión de red.");
            }
            catch (TaskCanceledException)
            {
                throw new AsesoriasException("La solicitud excedió el tiempo de espera. Intente nuevamente.");
            }
        }

        public async Task<DetallesAsesoriaDTO> UpdateAsync(int id,CreateEditAsesoriaDTO dto) {
            try
            {
                var response = await _client.PutAsJsonAsync<CreateEditAsesoriaDTO>($"api/asesorias/{id}", dto);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    throw new AsesoriasException("La asesoría que intenta actualizar ya no existe.");

                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response);
                }
                var obj = await response.Content.ReadFromJsonAsync<DetallesAsesoriaDTO>();
                return obj ?? throw new AsesoriasException("Falló la conversión de la respuesta en PUT api/asesorias");
            }
            catch (JsonException)
            {
                throw new AsesoriasException("El servidor devolvió una respuesta no válida.");
            }
            catch (HttpRequestException)
            {
                throw new AsesoriasException("No se pudo conectar con el servidor. Verifique su conexión de red.");
            }
            catch (TaskCanceledException)
            {
                throw new AsesoriasException("La solicitud excedió el tiempo de espera. Intente nuevamente.");
            }
        }

        public async Task<DetallesAsesoriaDTO> CancelarAsync(int id) {
            try
            {
                var response = await _client.PutAsync($"api/asesorias/{id}/cancelar",null);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    throw new AsesoriasException("La asesoría que intenta actualizar ya no existe.");

                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response);
                }
                var obj = await response.Content.ReadFromJsonAsync<DetallesAsesoriaDTO>();
                return obj ?? throw new AsesoriasException("Falló la conversión de la respuesta en PUT api/asesorias/id/cancelar");

            }
            catch (JsonException)
            {
                throw new AsesoriasException("El servidor devolvió una respuesta no válida.");
            }
            catch (HttpRequestException)
            {
                throw new AsesoriasException("No se pudo conectar con el servidor. Verifique su conexión de red.");
            }
            catch (TaskCanceledException)
            {
                throw new AsesoriasException("La solicitud excedió el tiempo de espera. Intente nuevamente.");
            }
        }

        public async Task<DetallesAsesoriaDTO> CompletadaAsync(int id)
        {
            try
            {
                var response = await _client.PutAsJsonAsync<int>($"api/asesorias/{id}/realizada", id);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    throw new AsesoriasException("La asesoría que intenta actualizar ya no existe.");

                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response);
                }
                var obj = await response.Content.ReadFromJsonAsync<DetallesAsesoriaDTO>();
                return obj ?? throw new AsesoriasException("Falló la conversión de la respuesta en PUT api/asesorias/id/cancelar");

            }
            catch (JsonException)
            {
                throw new AsesoriasException("El servidor devolvió una respuesta no válida.");
            }
            catch (HttpRequestException)
            {
                throw new AsesoriasException("No se pudo conectar con el servidor. Verifique su conexión de red.");
            }
            catch (TaskCanceledException)
            {
                throw new AsesoriasException("La solicitud excedió el tiempo de espera. Intente nuevamente.");
            }
        }


        private static async Task<AsesoriasException> BuildExceptionAsync(HttpResponseMessage response)
        {
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                try
                {
                    var messages = await response.Content.ReadFromJsonAsync<List<string>>();
                    if (messages is { Count: > 0 })
                        return new AsesoriasException(messages);
                }
                catch
                {
                }

                return new AsesoriasException("Los datos enviados no son válidos.");
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
                return new AsesoriasException("El recurso solicitado no existe.");

            if ((int)response.StatusCode >= 500)
                return new AsesoriasException("Ocurrió un error en el servidor. Intente nuevamente más tarde.");

            return new AsesoriasException("No se pudo completar la operación. Intente nuevamente.");
        }


    }
}
