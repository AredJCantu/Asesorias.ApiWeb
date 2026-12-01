using System;
using System.Collections.Generic;
using System.Text;
using AsesoriasCore.DTOs;

namespace Asesorias.Maui.Services
{
    public interface IAsesoriaService
    {
        Task<List<DetallesAsesoriaDTO>> GetAsesoriasAsync();
        Task<bool> InscribirseAsync(int idAsesoria);
        Task<List<InscripcionDTO>> GetMiAgendaAsync(string nombreAlumno);
        Task<bool> CancelarInscripcionAsync(int idAsesoria, string nombreAlumno);

        // Nuevos métodos para el tutor
        Task<List<DetallesAsesoriaTutorDTO>> GetMisAsesoriasAsync(string nombreTutor);
        Task<bool> GuardarAsesoriaAsync(CreateEditAsesoriaDTO dto);
        Task<bool> EliminarAsesoriaAsync(int idAsesoria);
        Task<bool> AceptarSolicitudAsync(int idAsesoria, int idAlumno);
        Task<bool> RechazarSolicitudAsync(int idAsesoria, int idAlumno);
    }

    public class MockAsesoriaService : IAsesoriaService
    {
        public async Task<List<InscripcionDTO>> GetMiAgendaAsync(string nombreAlumno)
        {
            await Task.Delay(500);
            var agenda = new List<InscripcionDTO>();

            foreach (var asesoria in _asesoriasTutor)
            {
                var alumno = asesoria.ListaAlumnos?.FirstOrDefault(x => x.Nombre == nombreAlumno);
                if (alumno != null)
                {
                    agenda.Add(new InscripcionDTO
                    {
                        Id = asesoria.Id,
                        Materia = asesoria.Materia,
                        Tutor = asesoria.Tutor,
                        NumeroAlumnos = asesoria.NumeroAlumnos,
                        Cupo = asesoria.Cupo,
                        Fecha = asesoria.Fecha,
                        Hora = asesoria.Hora,
                        EstadoInscripcion = alumno.EstadoInscripcion
                    });
                }
            }
            return agenda;
        }

        public async Task<bool> CancelarInscripcionAsync(int idAsesoria, string nombreAlumno)
        {
            await Task.Delay(300);
            var asesoria = _asesoriasTutor.FirstOrDefault(a => a.Id == idAsesoria);
            var alumno = asesoria?.ListaAlumnos?.FirstOrDefault(x => x.Nombre == nombreAlumno);

            if (alumno != null)
            {
                // Si ya estaba aceptado, liberamos el cupo
                if (alumno.EstadoInscripcion == "Aceptado")
                {
                    asesoria.NumeroAlumnos--;
                }

                asesoria.ListaAlumnos.Remove(alumno); // O cambiar estado a "Cancelado"
                return true;
            }
            return false;
        }
        // Almacenamiento en memoria de las asesorías con sus alumnos (Mock)
        private List<DetallesAsesoriaTutorDTO> _asesoriasTutor = new()
        {
            new DetallesAsesoriaTutorDTO
            {
                Id = 1, Materia = "Cálculo Integral", Tutor = "Alumno de Prueba", NumeroAlumnos = 1, Cupo = 10, Fecha = DateOnly.FromDateTime(DateTime.Now.AddDays(1)), Hora = 15, Lugar = "Laboratorio CCA3", Descripcion = "Repaso de integrales por partes.",
                ListaAlumnos = new List<AlumnosInscritosDTO>
                {
                    new AlumnosInscritosDTO { Id = 1, Nombre = "Jared Abisai", EstadoInscripcion = "Aceptado" },
                    new AlumnosInscritosDTO { Id = 2, Nombre = "Maria Lopez", EstadoInscripcion = "Pendiente" },
                    new AlumnosInscritosDTO { Id = 3, Nombre = "Carlos Ruiz", EstadoInscripcion = "Pendiente" }
                }
            },
            new DetallesAsesoriaTutorDTO
            {
                Id = 2, Materia = "POO", Tutor = "Alumno de Prueba", NumeroAlumnos = 0, Cupo = 5, Fecha = DateOnly.FromDateTime(DateTime.Now.AddDays(2)), Hora = 10, Lugar = "Salón 102", Descripcion = "Dudas de herencia y polimorfismo.",
                ListaAlumnos = new List<AlumnosInscritosDTO>()
            }
        };

        public async Task<List<DetallesAsesoriaDTO>> GetAsesoriasAsync()
        {
            await Task.Delay(0);
            return _asesoriasTutor.Cast<DetallesAsesoriaDTO>().ToList();
        }

        public async Task<bool> InscribirseAsync(int idAsesoria)
        {
            await Task.Delay(0);
            var asesoria = _asesoriasTutor.FirstOrDefault(a => a.Id == idAsesoria);
            if (asesoria != null && asesoria.NumeroAlumnos < asesoria.Cupo)
            {
                asesoria.NumeroAlumnos++;
                return true;
            }
            return false;
        }

        public async Task<List<DetallesAsesoriaTutorDTO>> GetMisAsesoriasAsync(string nombreTutor)
        {
            await Task.Delay(0);
            return _asesoriasTutor.Where(a => a.Tutor == nombreTutor).ToList();
        }

        public async Task<bool> GuardarAsesoriaAsync(CreateEditAsesoriaDTO dto)
        {
            await Task.Delay(0);
            // NOTA: Como tu DTO no tiene un "Id", para saber si es edición busco 
            // si ya existe una asesoría con el mismo tutor, materia, fecha y hora.
            var asesoriaExistente = _asesoriasTutor.FirstOrDefault(a =>
                a.Materia == dto.Materia &&
                a.Fecha == dto.Fecha &&
                a.Hora == (byte?)dto.Hora);

            if (asesoriaExistente != null)
            {
                // --- LÓGICA DE EDICIÓN ---
                // Actualizamos los campos modificables
                asesoriaExistente.Lugar = dto.Lugar;
                asesoriaExistente.Cupo = dto.Cupo;
                asesoriaExistente.Descripcion = dto.Descripcion;

                return true;
            }
            else
            {
                // --- LÓGICA DE CREACIÓN ---
                // Generamos un nuevo ID autoincremental
                int nuevoId = _asesoriasTutor.Any() ? _asesoriasTutor.Max(a => a.Id) + 1 : 1;

                var nuevaAsesoria = new DetallesAsesoriaTutorDTO
                {
                    Id = nuevoId,
                    Materia = dto.Materia,
                    Tutor = "Alumno de Prueba", // Hardcodeado temporalmente. 
                    NumeroAlumnos = 0, // Empieza sin alumnos
                    Cupo = dto.Cupo,
                    Fecha = dto.Fecha,
                    Hora = (byte?)dto.Hora, // Convertimos de int? a byte?
                    Lugar = dto.Lugar,
                    Descripcion = dto.Descripcion,
                    Estado = "Publicada",
                    ListaAlumnos = new List<AlumnosInscritosDTO>() // Lista vacía
                };

                _asesoriasTutor.Add(nuevaAsesoria);
                return true;
            }

        }

        public async Task<bool> EliminarAsesoriaAsync(int idAsesoria)
        {
            await Task.Delay(0);
            var asesoria = _asesoriasTutor.FirstOrDefault(a => a.Id == idAsesoria);
            if (asesoria != null)
            {
                _asesoriasTutor.Remove(asesoria);
                return true;
            }
            return false;
        }

        public async Task<bool> AceptarSolicitudAsync(int idAsesoria, int idAlumno)
        {
            await Task.Delay(300);
            var asesoria = _asesoriasTutor.FirstOrDefault(a => a.Id == idAsesoria);
            var alumno = asesoria?.ListaAlumnos.FirstOrDefault(x => x.Id == idAlumno);

            if (asesoria != null && alumno != null && asesoria.NumeroAlumnos < asesoria.Cupo)
            {
                alumno.EstadoInscripcion = "Aceptado";
                asesoria.NumeroAlumnos++;

                // Regla 12: Rechazar automáticamente si se llena
                if (asesoria.NumeroAlumnos >= asesoria.Cupo)
                {
                    foreach (var pendiente in asesoria.ListaAlumnos.Where(x => x.EstadoInscripcion == "Pendiente"))
                    {
                        pendiente.EstadoInscripcion = "Rechazado";
                    }
                }
                return true;
            }
            return false;
        }

        public async Task<bool> RechazarSolicitudAsync(int idAsesoria, int idAlumno)
        {
            await Task.Delay(300);
            var asesoria = _asesoriasTutor.FirstOrDefault(a => a.Id == idAsesoria);
            var alumno = asesoria?.ListaAlumnos.FirstOrDefault(x => x.Id == idAlumno);
            if (alumno != null)
            {
                alumno.EstadoInscripcion = "Rechazado";
                return true;
            }
            return false;
        }
    }
}
