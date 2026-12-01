using Asesorias.Maui.Services;
using AsesoriasCore.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Asesorias.Maui.ViewModels
{
    // IQueryAttributable nos permite recibir el objeto desde la navegación
    public class AgregarEditarAsesoriaViewModel : BaseViewModel, IQueryAttributable
    {
        private readonly IAsesoriaService _asesoriaService;
        private readonly ISessionService _sessionService;

        public List<string> Materias { get; } = new() { "Cálculo", "Programación orientada a objetos", "Física", "Inglés" };
        public List<string> Lugares { get; } = new() { "Laboratorio CCA3", "Salón 102", "Biblioteca Central", "Virtual (Zoom)" };
        public List<string> Horas { get; } = new() { "07:00", "08:00", "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00", "18:00", "19:00", "20:00" };

        private string _tituloPagina = "Nueva asesoria";
        public string TituloPagina { get => _tituloPagina; set => SetProperty(ref _tituloPagina, value); }

        private string _materiaSeleccionada;
        public string MateriaSeleccionada { get => _materiaSeleccionada; set => SetProperty(ref _materiaSeleccionada, value); }

        private DateTime _fecha = DateTime.Now.AddDays(1);
        public DateTime Fecha { get => _fecha; set => SetProperty(ref _fecha, value); }

        private string _horaSeleccionada;
        public string HoraSeleccionada { get => _horaSeleccionada; set => SetProperty(ref _horaSeleccionada, value); }

        private string _cupoTexto;
        public string CupoTexto { get => _cupoTexto; set => SetProperty(ref _cupoTexto, value); }

        private string _lugarSeleccionado;
        public string LugarSeleccionado { get => _lugarSeleccionado; set => SetProperty(ref _lugarSeleccionado, value); }

        private string _descripcion;
        public string Descripcion { get => _descripcion; set => SetProperty(ref _descripcion, value); }

        public ICommand PublicarCommand { get; }
        public ICommand CancelarCommand { get; }

        public AgregarEditarAsesoriaViewModel(IAsesoriaService asesoriaService, ISessionService sessionService)
        {
            _asesoriaService = asesoriaService;
            _sessionService = sessionService;

            PublicarCommand = new Command(async () => await Publicar());
            CancelarCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        // Este método recibe la asesoría desde MisAsesoriasViewModel
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.ContainsKey("AsesoriaSeleccionada") && query["AsesoriaSeleccionada"] is DetallesAsesoriaTutorDTO asesoria)
            {
                TituloPagina = "Editar asesoria";
                MateriaSeleccionada = asesoria.Materia;
                Fecha = asesoria.Fecha?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Now;
                HoraSeleccionada = $"{asesoria.Hora:00}:00";
                CupoTexto = asesoria.Cupo.ToString();
                LugarSeleccionado = asesoria.Lugar;
                Descripcion = asesoria.Descripcion;
            }
        }

        private async Task Publicar()
        {
            // Aquí podrías agregar validaciones básicas
            await _asesoriaService.GuardarAsesoriaAsync(new CreateEditAsesoriaDTO { Materia = MateriaSeleccionada });
            await Shell.Current.GoToAsync(".."); // Regresa a Mis Asesorias
        }
    }
}
