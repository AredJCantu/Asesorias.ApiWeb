using Asesorias.Maui.Services;
using AsesoriasCore.DTOs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace Asesorias.Maui.ViewModels
{
    public class AsesoriasViewModel : BaseViewModel
    {
        private readonly IAsesoriaService _asesoriaService;
        private readonly ISessionService sesionServices;

        public ObservableCollection<DetallesAsesoriaDTO> AsesoriasFiltradas { get; set; } = new();
        private List<DetallesAsesoriaDTO> _todasLasAsesorias = new();

        // Propiedades para Filtros
        public ObservableCollection<string> MateriasDisponibles { get; set; } = new() { "Todas", "Cálculo Integral", "POO", "Física" };
        private string _filtroMateria = "Todas";
        public string FiltroMateria { get => _filtroMateria; set { SetProperty(ref _filtroMateria, value); AplicarFiltros(); } }

        private DateTime? _filtroFecha;
        public DateTime? FiltroFecha { get => _filtroFecha; set { SetProperty(ref _filtroFecha, value); AplicarFiltros(); } }

        // Propiedades del Modal
        private DetallesAsesoriaDTO _asesoriaSeleccionada=new();
        public ObservableCollection<InscripcionDTO> MiAgenda { get; set; } = new();
        public DetallesAsesoriaDTO AsesoriaSeleccionada { get => _asesoriaSeleccionada; set => SetProperty(ref _asesoriaSeleccionada, value); }

        private bool _isModalVisible;
        public bool IsModalVisible { get => _isModalVisible; set => SetProperty(ref _isModalVisible, value); }

        private bool _isMenuVisible;
        public bool IsMenuVisible { get => _isMenuVisible; set => SetProperty(ref _isMenuVisible, value); }

        // Comandos
        public ICommand LoadAgendaCommand { get; }
        public ICommand CancelarInscripcionCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand AbrirModalCommand { get; }
        public ICommand CerrarModalCommand { get; }
        public ICommand InscribirseCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand ToggleMenuCommand { get; }
        public ICommand GoToMainCommand { get; }
        public ICommand GoToMisAsesoriasCommand { get; }
        public ICommand GoToAgendaCommand { get; }

        public AsesoriasViewModel(IAsesoriaService asesoriaService,ISessionService sesionServices)
        {
            _asesoriaService = asesoriaService;
            this.sesionServices = sesionServices;
            LoadCommand = new Command(async () => await LoadData());
            AbrirModalCommand = new Command<DetallesAsesoriaDTO>(AbrirModal);
            CerrarModalCommand = new Command(() => IsModalVisible = false);
            InscribirseCommand = new Command(async () => await Inscribirse());
            LogoutCommand = new Command(async () => await Logout());
            ToggleMenuCommand = new Command(() => IsMenuVisible = !IsMenuVisible);
            LoadAgendaCommand = new Command(async () => await LoadAgenda());
            CancelarInscripcionCommand = new Command<InscripcionDTO>(async (i) => await CancelarInscripcion(i));
            GoToMainCommand = new Command(async () => await Shell.Current.GoToAsync("//main"));
            GoToMisAsesoriasCommand = new Command(async () => await Shell.Current.GoToAsync("misasesorias"));
            GoToAgendaCommand = new Command(async () => await Shell.Current.GoToAsync("agenda"));
        }
        // 5. Agrega la lógica de carga y ordenamiento (Regla 4)
        public async Task LoadAgenda()
        {
            if (sesionServices.CurrentUser == null) return;
            IsBusy = true;

            var lista = await _asesoriaService.GetMiAgendaAsync(sesionServices.CurrentUser.Nombre);

            // Ordenar: Pendiente (1), Aceptado (2), Rechazado (3)
            var listaOrdenada = lista.OrderBy(x =>
            {
                if (x.EstadoInscripcion == "Pendiente") return 1;
                if (x.EstadoInscripcion == "Aceptado") return 2;
                return 3;
            }).ToList();

            MiAgenda.Clear();
            foreach (var item in listaOrdenada) MiAgenda.Add(item);

            IsBusy = false;
        }

        private async Task CancelarInscripcion(InscripcionDTO inscripcion)
        {
            if (sesionServices.CurrentUser == null || inscripcion == null) return;

            bool confirm = await Shell.Current.DisplayAlert("Cancelar Inscripción", $"¿Seguro que deseas cancelar tu inscripción a {inscripcion.Materia}?", "Sí", "No");
            if (confirm)
            {
                await _asesoriaService.CancelarInscripcionAsync(inscripcion.Id, sesionServices.CurrentUser.Nombre);
                await LoadAgenda(); // Recargar la lista
            }
        }

        public async Task LoadData()
        {
            IsBusy = true;
            _todasLasAsesorias = await _asesoriaService.GetAsesoriasAsync();
            AplicarFiltros();
            IsBusy = false;
        }

        private void AplicarFiltros()
        {
            var filtradas = _todasLasAsesorias.AsEnumerable();

            if (FiltroMateria != null && FiltroMateria != "Todas")
                filtradas = filtradas.Where(a => a.Materia == FiltroMateria);

            if (FiltroFecha.HasValue)
                filtradas = filtradas.Where(a => a.Fecha == DateOnly.FromDateTime(FiltroFecha.Value));

            AsesoriasFiltradas.Clear();
            foreach (var item in filtradas) AsesoriasFiltradas.Add(item);
        }

        private void AbrirModal(DetallesAsesoriaDTO asesoria)
        {
            AsesoriaSeleccionada = asesoria;
            IsModalVisible = true;
            IsMenuVisible = false; // Cierra menú si estaba abierto
        }

        private async Task Inscribirse()
        {
            if (AsesoriaSeleccionada == null) return;

            bool exito = await _asesoriaService.InscribirseAsync(AsesoriaSeleccionada.Id);
            if (exito)
            {
                await Shell.Current.DisplayAlert("Éxito", "Solicitud enviada. Estado: Pendiente", "Ok");
                IsModalVisible = false;
                AplicarFiltros(); // Refresca la vista
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", "La asesoría está llena.", "Ok");
            }
        }

        private async Task Logout()
        {
            IsMenuVisible = false;
            // Aquí limpiarías variables de sesión (token, usuario, etc.)
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
