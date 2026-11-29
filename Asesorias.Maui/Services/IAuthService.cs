using Asesorias.Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asesorias.Maui.Services
{
    public interface IAuthService
    {
        Task<User> LoginAsync(string matricula, string password);
        Task<bool> RegisterAsync(User user);
    }
}
