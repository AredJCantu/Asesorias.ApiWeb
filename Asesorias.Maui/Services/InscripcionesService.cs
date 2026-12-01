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
            var token = GetToken().Result;
            _client.DefaultRequestHeaders.Add("Authorization","Bearer"+token);
        }

        public async Task<string> GetToken()
        {
            var token = await SecureStorage.GetAsync("JwtToken");
            return token ?? "";
        }

        //Get agenda
        public async Task<List<InscripcionDTO>> GetAgendaAsync() {
            try
            {
                var response = await _client.GetAsync("api/solicitudes/mias");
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
                var response = await _client.PostAsync($"api/asesorias/{id}/solicitudes", null);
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
                var response = await _client.PostAsync($"solicitudes/{id}/aceptar", null);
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
                var response = await _client.PostAsync($"solicitudes/{id}/rechazar", null);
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
                var response = await _client.PostAsync($"solicitudes/{id}/cancelar", null);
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
