using Asesorias.Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asesorias.Maui.Services
{
    public interface ISessionService
    {
        User CurrentUser { get; set; }
    }

    public class SessionService : ISessionService
    {
        public User CurrentUser { get; set; }
    }
}
