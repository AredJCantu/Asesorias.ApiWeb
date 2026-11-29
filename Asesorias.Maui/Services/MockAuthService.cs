using Asesorias.Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asesorias.Maui.Services
{
    public class MockAuthService : IAuthService
    {
        private readonly List<User> _users = new()
        {
            new User { Nombre = "Alumno de Prueba", Matricula = "12345678", Password = "12345678" }
        };

        public async Task<User> LoginAsync(string matricula, string password)
        {
            await Task.Delay(500); // Simula latencia de red
            return _users.FirstOrDefault(u => u.Matricula == matricula && u.Password == password);
        }

        public async Task<bool> RegisterAsync(User user)
        {
            await Task.Delay(500);
            if (_users.Any(u => u.Matricula == user.Matricula)) return false;
            _users.Add(user);
            return true;
        }
    }
}
