using System;
using System.Collections.Generic;
using System.Text;

namespace AsesoriasCore.DTOs
{
    //Aqui van los DTOs del inicio de sesión, jwt, etc.
    public class RegistroDTO
    {
        public string? Nombre { get; set; }
        public string? Matricula { get; set; }
        public string? Contrasenia { get; set; }
        public string? ConfirmarContrasenia { get; set; }
    }

    public class LoginDTO
    {
        public string? Matricula { get; set; }
        public string? Contrasenia { get; set; }
    }
    

    public class AlumnoDTO
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Matricula { get; set; }
    }
}
