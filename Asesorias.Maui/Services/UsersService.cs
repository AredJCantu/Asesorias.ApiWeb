using Asesorias.Maui.Helpers;
using AsesoriasCore.DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace Asesorias.Maui.Services
{
    public class UsersService
    {
        private HttpClient _client;
        public UsersService(IHttpClientFactory factory)
        {
            _client = factory.CreateClient(ApiConfig.HttpClientName);
        }

        public async Task<AlumnoDTO?> Register(RegistroDTO dto) {
            var result = await _client.PostAsJsonAsync<RegistroDTO>("api/Alumnos",dto);
            if (result.IsSuccessStatusCode)
            {
                return await result.Content.ReadFromJsonAsync<AlumnoDTO>();
            }
            if (result.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var err = await result.Content.ReadFromJsonAsync<List<string>>();
                throw new AsesoriasException(err ?? ["Algo pasó en userService/register.cs"]);
            }
            else
            {
                var err = await result.Content.ReadAsStringAsync();
                throw new AsesoriasException(err);
            }
        }

        public async Task<bool> Login(LoginDTO dto) {
            var result = await _client.PostAsJsonAsync<LoginDTO>("api/Auth/login",dto);
            if (result.IsSuccessStatusCode)
            {
                var token = await result.Content.ReadFromJsonAsync<LoginResponseDTO>();
                await SecureStorage.SetAsync("JwtToken",token.Jwt);
                await SecureStorage.SetAsync("RefreshToken",token.RefreshToken);
                return true;
            }
            if (result.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var err = await result.Content.ReadFromJsonAsync<List<string>>();
                throw new AsesoriasException(err ?? ["Algo pasó en userService/login.cs"]);
            }
            else
            {
                var err = await result.Content.ReadAsStringAsync();
                throw new AsesoriasException(err);
            }
        }
        //Metodo del refreshToken

    }
}
