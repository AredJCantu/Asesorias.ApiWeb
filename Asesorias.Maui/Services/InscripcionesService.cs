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
    public class InscripcionesService
    {
        private HttpClient _client;
        public InscripcionesService(IHttpClientFactory factory)
        {
            _client = factory.CreateClient(ApiConfig.HttpClientName);
        }

        private async Task InsertToken()   
        {
            var token = await GetToken();
            _client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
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

        public async Task<string> GetToken()
        {
            try
            {
                var token = await SecureStorage.GetAsync("JwtToken");
                return token ?? "";
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }

            return "";
        }

        public async Task<DetallesInscripcionDTO> GetInscripcionByIdAsync(int id)
        {
            try
            {
                var response = await SendAndRefreshAsync(() => _client.GetAsync($"api/solicitudes/{id}"));
                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response);
                }
                var data = await response.Content.ReadFromJsonAsync<DetallesInscripcionDTO>();
                return data ?? throw new AsesoriasException("No se encontraron detalles para esta inscripción.");
            }
            catch (JsonException) { throw new AsesoriasException("El servidor devolvió una respuesta no válida."); }
            catch (HttpRequestException) { throw new AsesoriasException("No se pudo conectar con el servidor. Verifique su conexión de red."); }
            catch (TaskCanceledException) { throw new AsesoriasException("La solicitud excedió el tiempo de espera. Intente nuevamente."); }
        }


        //Get agenda
        public async Task<List<InscripcionDTO>> GetAgendaAsync() {
            try
            {
                var response = await SendAndRefreshAsync(()=> _client.GetAsync("api/solicitudes/mias"));
                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response);
                }
                var asesorias = await response.Content.ReadFromJsonAsync<List<InscripcionDTO>>();
                return asesorias ?? [];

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
        //Pedir lugar
        public async Task<InscripcionDTO> PedirLugarAsync(int id) {
            try
            {
                var response = await SendAndRefreshAsync(() => _client.PostAsync($"api/asesorias/{id}/solicitudes", null));
                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response);
                }
                var data = await response.Content.ReadFromJsonAsync<InscripcionDTO>();
                return data;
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


        //Aceptar alumno
        public async Task<AlumnosInscritosDTO> AceptarAsync(int id) {
            try
            {
                var response = await SendAndRefreshAsync(() => _client.PutAsync($"api/solicitudes/{id}/aceptar", null));
                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response);
                }
                var data = await response.Content.ReadFromJsonAsync<AlumnosInscritosDTO>();
                return data;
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
        //Rechazar alumno
        public async Task<AlumnosInscritosDTO> RechazarAscyn(int id)
        {
            try
            {
                var response = await SendAndRefreshAsync(() => _client.PutAsync($"api/solicitudes/{id}/rechazar", null));
                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response);
                }
                var data = await response.Content.ReadFromJsonAsync<AlumnosInscritosDTO>();
                return data;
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
        //Cancelar solicitud
        public async Task<InscripcionDTO> CancelarAscync(int id)
        {
            try
            {
                var response = await SendAndRefreshAsync(() => _client.PutAsync($"api/solicitudes/{id}/cancelar", null));
                if (!response.IsSuccessStatusCode)
                {
                    throw await BuildExceptionAsync(response);
                }
                var data = await response.Content.ReadFromJsonAsync<InscripcionDTO>();
                return data;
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

        private async Task<AsesoriasException> BuildExceptionAsync(HttpResponseMessage response)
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
