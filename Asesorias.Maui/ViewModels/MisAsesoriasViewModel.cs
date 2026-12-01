using Asesorias.Maui.Services;
using AsesoriasCore.DTOs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace Asesorias.Maui.ViewModels
{
    public class MisAsesoriasViewModel : BaseViewModel
    {
        private readonly IAsesoriaService _asesoriaService;
        private readonly ISessionService _sessionService;

        public ObservableCollection<DetallesAsesoriaTutorDTO> MisAsesorias { get; } = new();

        private DetallesAsesoriaTutorDTO _asesoriaSeleccionada = new();
        public DetallesAsesoriaTutorDTO AsesoriaSeleccionada 
        {
            get => _asesoriaSeleccionada;
            set => SetProperty(ref _asesoriaSeleccionada, value);
        }

        private bool _isModalVisible;
        public bool IsModalVisible { get => _isModalVisible; set => SetProperty(ref _isModalVisible, value); }

        private bool _isMenuVisible;
        public bool IsMenuVisible { get => _isMenuVisible; set => SetProperty(ref _isMenuVisible, value); }

        public ICommand NuevoCommand { get; }
        public ICommand AbrirModalCommand { get; }
        public ICommand CerrarModalCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand AceptarSolicitudCommand { get; }
        public ICommand RechazarSolicitudCommand { get; }
        public ICommand ToggleMenuCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand GoToMainCommand { get; }
        public ICommand GoToAgendaCommand { get; }

        public MisAsesoriasViewModel(IAsesoriaService asesoriaService, ISessionService sessionService)
        {
            _asesoriaService = asesoriaService;
            _sessionService = sessionService;

            NuevoCommand = new Command(async () => await IrAgregarEditar(null));
            AbrirModalCommand = new Command<DetallesAsesoriaTutorDTO>(AbrirModal);
            CerrarModalCommand = new Command(() => IsModalVisible = false);
            EditarCommand = new Command<DetallesAsesoriaTutorDTO>(async (a) => await IrAgregarEditar(a));
            EliminarCommand = new Command<DetallesAsesoriaTutorDTO>(async (a) => await EliminarAsesoria(a));
            AceptarSolicitudCommand = new Command<AlumnosInscritosDTO>(async (alumno) => await GestionarSolicitud(alumno, true));
            RechazarSolicitudCommand = new Command<AlumnosInscritosDTO>(async (alumno) => await GestionarSolicitud(alumno, false));

            IsModalVisible = false;
            IsMenuVisible = false;

            ToggleMenuCommand = new Command(() => IsMenuVisible = !IsMenuVisible);
            LogoutCommand = new Command(async () => await Logout());
            GoToMainCommand = new Command(async () => await Shell.Current.GoToAsync("//main"));
            GoToAgendaCommand = new Command(async () => await Shell.Current.GoToAsync("agenda"));
        }

        public async Task LoadData()
        {
            if (_sessionService.CurrentUser == null) return;
            IsBusy = true;
            var lista = await _asesoriaService.GetMisAsesoriasAsync(_sessionService.CurrentUser.Nombre);

            MisAsesorias.Clear();
            foreach (var item in lista) MisAsesorias.Add(item);
            IsBusy = false;
        }

        private void AbrirModal(DetallesAsesoriaTutorDTO asesoria)
        {
            AsesoriaSeleccionada = asesoria;
            IsModalVisible = true;
            IsMenuVisible = false;
        }

        private async Task IrAgregarEditar(DetallesAsesoriaTutorDTO asesoria)
        {
            var parametros = new Dictionary<string, object>();
            if (asesoria != null) parametros.Add("AsesoriaSeleccionada", asesoria);

            IsModalVisible = false;
            await Shell.Current.GoToAsync("agregareditar", parametros);
        }

        private async Task EliminarAsesoria(DetallesAsesoriaTutorDTO asesoria)
        {
            bool confirm = await Shell.Current.DisplayAlert("Cancelar Asesoría", "¿Estás seguro de que deseas cancelar esta asesoría?", "Sí", "No");
            if (confirm && asesoria != null)
            {
                await _asesoriaService.EliminarAsesoriaAsync(asesoria.Id);
                MisAsesorias.Remove(asesoria);
                IsModalVisible = false;
            }
        }

        private async Task GestionarSolicitud(AlumnosInscritosDTO alumno, bool aceptar)
        {
            if (AsesoriaSeleccionada == null || alumno == null) return;

            IsBusy = true;
            bool exito = aceptar
                ? await _asesoriaService.AceptarSolicitudAsync(AsesoriaSeleccionada.Id, alumno.Id)
                : await _asesoriaService.RechazarSolicitudAsync(AsesoriaSeleccionada.Id, alumno.Id);

            if (exito)
            {
                // Recargamos para actualizar los estados visuales
                await LoadData();
                // Actualizamos la referencia del modal
                AsesoriaSeleccionada = MisAsesorias.FirstOrDefault(a => a.Id == AsesoriaSeleccionada.Id);
            }
            IsBusy = false;
        }

        private async Task Logout()
        {
            IsMenuVisible = false;
            _sessionService.CurrentUser = null;
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
