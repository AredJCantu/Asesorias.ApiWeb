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
    }

    public class MockAsesoriaService : IAsesoriaService
    {
        private List<DetallesAsesoriaDTO> _asesorias;

        public MockAsesoriaService()
        {
            // Mock Data inicial
            _asesorias = new List<DetallesAsesoriaDTO>
            {
                new DetallesAsesoriaDTO { Id = 1, Materia = "Cálculo Integral", Tutor = "Frida Aranda", NumeroAlumnos = 8, Cupo = 10, Fecha = DateOnly.FromDateTime(DateTime.Now.AddDays(1)), Hora = 15, Lugar = "Laboratorio CCA3", Descripcion = "Repaso de integrales por partes." },
                new DetallesAsesoriaDTO { Id = 2, Materia = "POO", Tutor = "Jared Abisai", NumeroAlumnos = 10, Cupo = 10, Fecha = DateOnly.FromDateTime(DateTime.Now.AddDays(1)), Hora = 10, Lugar = "Salón 102", Descripcion = "Dudas de herencia y polimorfismo." },
                new DetallesAsesoriaDTO { Id = 3, Materia = "Física", Tutor = "Carlos Perez", NumeroAlumnos = 2, Cupo = 10, Fecha = DateOnly.FromDateTime(DateTime.Now.AddDays(2)), Hora = 12, Lugar = "Biblioteca", Descripcion = "Ejercicios de cinemática." },
            };
        }

        public async Task<List<DetallesAsesoriaDTO>> GetAsesoriasAsync()
        {
            await Task.Delay(500); // Simular red
            return _asesorias;
        }

        public async Task<bool> InscribirseAsync(int idAsesoria)
        {
            await Task.Delay(300);
            var asesoria = _asesorias.FirstOrDefault(a => a.Id == idAsesoria);
            if (asesoria != null && asesoria.NumeroAlumnos < asesoria.Cupo)
            {
                asesoria.NumeroAlumnos++; // Aumentamos el cupo ocupado
                return true;
            }
            return false; // Lleno o no existe
        }
    }
}
