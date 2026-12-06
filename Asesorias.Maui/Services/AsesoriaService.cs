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
        }

        private async Task InsertToken()
        {
            var token = await GetToken();
            _client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
        }
        public async Task<DetallesAsesoriaDTO> GetByIdAsync(int id)
        {
            try
            {
                var response = await SendAndRefreshAsync(() => _client.GetAsync($"api/asesorias/{id}"));
                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response); 
                }
                var data = await response.Content.ReadFromJsonAsync<DetallesAsesoriaDTO>();
                return data ?? throw new AsesoriasException("No se encontraron detalles para esta asesoría.");
            }
            catch (JsonException) { throw new AsesoriasException("El servidor devolvió una respuesta no válida."); }
            catch (HttpRequestException) { throw new AsesoriasException("No se pudo conectar con el servidor. Verifique su conexión de red."); }
            catch (TaskCanceledException) { throw new AsesoriasException("La solicitud excedió el tiempo de espera. Intente nuevamente."); }
        }

        private async Task<HttpResponseMessage> SendAndRefreshAsync(Func<Task<HttpResponseMessage>> request)
        {
            var token = await GetToken();
            _client.DefaultRequestHeaders.Authorization = new("Bearer", token);

            var response = await request();
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var rtoken = await SecureStorage.GetAsync("RefreshToken");
                var result = await _client.PostAsJsonAsync<RefreshRequestDTO>("api/auth/refresh", new RefreshRequestDTO() { RefreshToken = rtoken });
                if (result.IsSuccessStatusCode)
                {
                    var dto = await result.Content.ReadFromJsonAsync<LoginResponseDTO>();

                    if (dto != null)
                    {
                        await SecureStorage.SetAsync("RefreshToken", dto.RefreshToken);
                        await SecureStorage.SetAsync("JwtToken", dto.Jwt);

                        token = dto.Jwt;
                        _client.DefaultRequestHeaders.Remove("Authorization");

                        _client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                        return await request();
                    }
                }
                return response;
            }
            return response;
        }

        public async Task<string> GetToken() {
            var token = await SecureStorage.GetAsync("JwtToken");
            return token?? "";
        }

        public async Task<List<AsesoriaDTO>> GetAllAsync(string? materia = null, DateOnly? fecha = null) {
            try
            {// Construimos la URL con los filtros opcionales
                var url = "api/asesorias";
                var queryParams = new List<string>();
                if (!string.IsNullOrEmpty(materia)) queryParams.Add($"materia={materia}");
                if (fecha.HasValue) queryParams.Add($"fecha={fecha.Value:yyyy-MM-dd}");
                if (queryParams.Any()) url += "?" + string.Join("&", queryParams);

                var response = await SendAndRefreshAsync(() => _client.GetAsync(url));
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



        // 2. Agrega el nuevo método GetOfrecidasAsync
        public async Task<List<DetallesAsesoriaTutorDTO>> GetOfrecidasAsync()
        {
            try
            {
                var response = await SendAndRefreshAsync(() => _client.GetAsync("api/asesorias/ofrecidas"));
                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response);
                }
                var data = await response.Content.ReadFromJsonAsync<List<DetallesAsesoriaTutorDTO>>();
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
                var response = await SendAndRefreshAsync(()=> _client.PostAsJsonAsync<CreateEditAsesoriaDTO>("api/asesorias",dto));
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
                var response = await SendAndRefreshAsync(()=>_client.PutAsJsonAsync<CreateEditAsesoriaDTO>($"api/asesorias/{id}", dto));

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
                var response = await  SendAndRefreshAsync(() => _client.PutAsync($"api/asesorias/{id}/cancelar", null));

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
                var response = await SendAndRefreshAsync(() => _client.PutAsJsonAsync<int>($"api/asesorias/{id}/realizada", id));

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
