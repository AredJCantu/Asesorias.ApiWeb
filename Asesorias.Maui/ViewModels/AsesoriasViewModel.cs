using Asesorias.Maui.Helpers;
using Asesorias.Maui.Services;
using AsesoriasCore.Common;
using AsesoriasCore.DTOs;
using AsesoriasCore.Validators;
using System.Collections.ObjectModel;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Windows.Input;

namespace Asesorias.Maui.ViewModels
{
    public class AsesoriasViewModel : BaseViewModel
    {
        private readonly AsesoriaService _asesoriaService;
        private readonly InscripcionesService _inscripcionService;
        private readonly CreateEditAsesoriaValidator _createAsesoriaValidator;

        // --- PROPIEDADES GLOBALES Y DE USUARIO ---
        private string _username = string.Empty;
        public string Username { get => _username; set => SetProperty(ref _username, value); }

        private bool _isMenuVisible;
        public bool IsMenuVisible { get => _isMenuVisible; set => SetProperty(ref _isMenuVisible, value); }

        // --- PROPIEDADES PARA FILTROS (VISTA MAIN) ---
        public List<string> MateriasDisponibles { get; set; } = new();
        public ObservableCollection<AsesoriaDTO> AsesoriasFiltradas { get; set; } = new();

        private string _filtroMateria = "Todas";
        public string FiltroMateria
        {
            get => _filtroMateria;
            set
            {
                if (SetProperty(ref _filtroMateria, value)) _ = LoadData(); // Recarga al cambiar
            }
        }

        private DateTime? _filtroFecha;
        public DateTime? FiltroFecha
        {
            get => _filtroFecha;
            set
            {
                if (SetProperty(ref _filtroFecha, value)) _ = LoadData(); // Recarga al cambiar
            }
        }

        // --- PROPIEDADES PARA "MIS ASESORÍAS" (TUTOR) ---
        public ObservableCollection<DetallesAsesoriaTutorDTO> MisAsesorias { get; } = new();

        // --- PROPIEDADES PARA "MI AGENDA" (ALUMNO) ---
        public ObservableCollection<InscripcionDTO> MiAgenda { get; set; } = new();

        // --- PROPIEDADES DEL MODAL UNIFICADO ---
        private DetallesAsesoriaTutorDTO _asesoriaSeleccionada = new();
        public DetallesAsesoriaTutorDTO AsesoriaSeleccionada { get => _asesoriaSeleccionada; set => SetProperty(ref _asesoriaSeleccionada, value); }

        private bool _isModalVisible;
        public bool IsModalVisible { get => _isModalVisible; set => SetProperty(ref _isModalVisible, value); }

        private bool _isTutorMode;
        public bool IsTutorMode { get => _isTutorMode; set => SetProperty(ref _isTutorMode, value); }

        // --- PROPIEDADES PARA AGREGAR/EDITAR ASESORÍA ---
        public List<string> Lugares { get; } = new() { "Laboratorio CCA3", "Salón 102", "Biblioteca Central", "Virtual (Zoom)" };
        public List<string> Horas { get; } = new() { "07:00", "08:00", "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00", "18:00", "19:00", "20:00" };

        private string _tituloPagina = "Nueva asesoria";
        public string TituloPagina { get => _tituloPagina; set => SetProperty(ref _tituloPagina, value); }
        // Agrega estas 2 propiedades para que el XAML las use:
        public DateTime FechaSeleccionada
        {
            get => CreateAsesoria?.Fecha?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Now;
            set
            {
                if (CreateAsesoria != null) CreateAsesoria.Fecha = DateOnly.FromDateTime(value);
                OnPropertyChanged();
            }
        }

        public string HoraSeleccionada
        {
            get => CreateAsesoria?.Hora?.ToString("00") + ":00"; // Ej: "15:00"
            set
            {
                if (CreateAsesoria != null && int.TryParse(value.Replace(":00", ""), out int h))
                    CreateAsesoria.Hora = h;
                OnPropertyChanged();
            }
        }

        private CreateEditAsesoriaDTO? _createAsesoria = new();
        public CreateEditAsesoriaDTO? CreateAsesoria { get => _createAsesoria; set => SetProperty(ref _createAsesoria, value); }

        // Guardamos el ID si estamos editando para saber si hacemos POST o PUT
        private int? _idAsesoriaAEditar = null;

        // --- COMANDOS ---
        public ICommand LoadCommand { get; }
        public ICommand LoadAgendaCommand { get; }
        public ICommand LoadMisAsesoriasCommand { get; }

        public ICommand ToggleMenuCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand GoToMainCommand { get; }
        public ICommand GoToMisAsesoriasCommand { get; }
        public ICommand GoToAgendaCommand { get; }

        public ICommand AbrirModalCommand { get; }
        public ICommand CerrarModalCommand { get; }

        public ICommand InscribirseCommand { get; }
        public ICommand CancelarInscripcionCommand { get; }

        public ICommand NuevoCommand { get; }
        public ICommand EditarTutorCommand { get; }
        public ICommand EliminarTutorCommand { get; }
        public ICommand AceptarSolicitudCommand { get; }
        public ICommand RechazarSolicitudCommand { get; }

        public ICommand PublicarCommand { get; }
        public ICommand CancelarCommand { get; }

        public AsesoriasViewModel(AsesoriaService asesoriaService, InscripcionesService inscripcionService, CreateEditAsesoriaValidator createAsesoriaValidator)
        {
            _asesoriaService = asesoriaService;
            _inscripcionService = inscripcionService;
            _createAsesoriaValidator = createAsesoriaValidator;

            MateriasDisponibles.AddRange(CatalogoMaterias.Todas);

            // Inicialización de comandos
            LoadCommand = new Command(async () => await LoadData());
            LoadAgendaCommand = new Command(async () => await LoadAgenda());
            LoadMisAsesoriasCommand = new Command(async () => await LoadMisAsesorias());

            ToggleMenuCommand = new Command(() => IsMenuVisible = !IsMenuVisible);
            LogoutCommand = new Command(async () => await Logout());
            GoToMainCommand = new Command(async () => await Shell.Current.GoToAsync("//main"));
            GoToMisAsesoriasCommand = new Command(async () => await Shell.Current.GoToAsync("misasesorias"));
            GoToAgendaCommand = new Command(async () => await Shell.Current.GoToAsync("agenda"));
            
            AbrirModalCommand = new Command<object>(async (i)=> await AbrirModal(i));
            CerrarModalCommand = new Command(() => IsModalVisible = false);

            InscribirseCommand = new Command(async () => await Inscribirse());
            CancelarInscripcionCommand = new Command<InscripcionDTO>(async (i) => await CancelarInscripcion(i));

            NuevoCommand = new Command(async () => await IrAgregarEditar(null));
            EditarTutorCommand = new Command<DetallesAsesoriaTutorDTO>(async (a) => await IrAgregarEditar(a));
            EliminarTutorCommand = new Command<DetallesAsesoriaTutorDTO>(async (a) => await EliminarAsesoriaTutor(a));
            AceptarSolicitudCommand = new Command<AlumnosInscritosDTO>(async (a) => await GestionarSolicitud(a, true));
            RechazarSolicitudCommand = new Command<AlumnosInscritosDTO>(async (a) => await GestionarSolicitud(a, false));

            PublicarCommand = new Command(async () => await Publicar());
            CancelarCommand = new Command(async () => await Shell.Current.GoToAsync(".."));

        }

        private async Task GetUsername()
        {
            try
            {
                var token = await SecureStorage.GetAsync("JwtToken");
                if (!string.IsNullOrEmpty(token))
                {
                    var handler = new JwtSecurityTokenHandler().ReadJwtToken(token);
                    Username = handler.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value ?? "Alumno";
                }
                else
                {
                    Username = "Alumno";
                }
            }
            catch
            {
                Username = "Alumno";
            }
        }  

        // ==========================================
        // CARGA DE DATOS
        // ==========================================

        public async Task LoadData()
        {
            IsBusy = true;
            try
            {
                await GetUsername();
                
                // Filtramos en el servicio (API)
                string? materia = FiltroMateria == "Todas" ? null : FiltroMateria;
                DateOnly? fecha = FiltroFecha.HasValue ? DateOnly.FromDateTime(FiltroFecha.Value) : null;

                var lista = await _asesoriaService.GetAllAsync(materia, fecha);

                AsesoriasFiltradas.Clear();
                foreach (var item in lista) AsesoriasFiltradas.Add(item);
            }
            catch (AsesoriasException ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "Ok");
            }
            finally { IsBusy = false; }
        }

        public async Task LoadMisAsesorias()
        {
            IsBusy = true;
            try
            {
                await GetUsername();
               
                var lista = await _asesoriaService.GetOfrecidasAsync();

                MisAsesorias.Clear();
                foreach (var item in lista) MisAsesorias.Add(item);
            }
            catch (AsesoriasException ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "Ok");
            }
            finally { IsBusy = false; }
        }

        public async Task LoadAgenda()
        {
            IsBusy = true;
            try
            {
                await GetUsername();
                
                var lista = await _inscripcionService.GetAgendaAsync();

                // Ordenar: Pendiente (1), Aceptado (2), Rechazado (3)
                var listaOrdenada = lista.OrderBy(x =>
                {
                    if (x.EstadoInscripcion == "Pendiente") return 1;
                    if (x.EstadoInscripcion == "Aceptado") return 2;
                    return 3;
                }).ToList();

                MiAgenda.Clear();
                foreach (var item in listaOrdenada) MiAgenda.Add(item);
            }
            catch (AsesoriasException ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "Ok");
            }
            finally { IsBusy = false; }
        }

        // ==========================================
        // LÓGICA DEL MODAL
        // ==========================================

        private async Task AbrirModal(object item)
        {
            IsBusy = true;
            try
            {
                IsModalVisible = false;
                AsesoriaSeleccionada = new();

                if (item is DetallesAsesoriaTutorDTO tutorDto)
                {
                    AsesoriaSeleccionada = tutorDto;
                    IsTutorMode = true;
                }
                else if (item is InscripcionDTO inscripcionDto)
                {
                    var detalleCompleto = await _inscripcionService.GetInscripcionByIdAsync(inscripcionDto.Id);
                    if (detalleCompleto != null)
                    {
                        AsesoriaSeleccionada = new DetallesAsesoriaTutorDTO
                        {
                            Id = detalleCompleto.Id,
                            Materia = detalleCompleto.Materia,
                            Tutor = detalleCompleto.Tutor,
                            NumeroAlumnos = detalleCompleto.NumeroAlumnos,
                            Cupo = detalleCompleto.Cupo,
                            Fecha = detalleCompleto.Fecha,
                            Hora = detalleCompleto.Hora,
                            Lugar = detalleCompleto.Lugar,
                            Descripcion = detalleCompleto.Descripcion
                        };
                    }
                    IsTutorMode = false;
                }
                else if (item is AsesoriaDTO asesoriaDto)
                {
                    var detalleCompleto = await _asesoriaService.GetByIdAsync(asesoriaDto.Id);
                    if (detalleCompleto != null)
                    {
                        AsesoriaSeleccionada = new DetallesAsesoriaTutorDTO
                        {
                            Id = detalleCompleto.Id,
                            Materia = detalleCompleto.Materia,
                            Tutor = detalleCompleto.Tutor,
                            NumeroAlumnos = detalleCompleto.NumeroAlumnos,
                            Cupo = detalleCompleto.Cupo,
                            Fecha = detalleCompleto.Fecha,
                            Hora = detalleCompleto.Hora,
                            Lugar = detalleCompleto.Lugar,
                            Descripcion = detalleCompleto.Descripcion
                        };
                    }
                    IsTutorMode = false;
                }

                IsModalVisible = true; // Solo se abre si todo salió bien
            }
            catch (AsesoriasException ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "Ok");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error inesperado", ex.Message, "Ok");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // ==========================================
        // ACCIONES DEL ALUMNO (INSCRIBIRSE / CANCELAR)
        // ==========================================

        private async Task Inscribirse()
        {
            try
            {
                if (AsesoriaSeleccionada == null) return;

                IsBusy = true;
                var inscripcion = await _inscripcionService.PedirLugarAsync(AsesoriaSeleccionada.Id);

                if (inscripcion != null)
                {
                    await Shell.Current.DisplayAlertAsync("Éxito", "Solicitud enviada. Estado: Pendiente", "Ok");
                    IsModalVisible = false;
                    await LoadData(); // Refresca la vista principal
                }
            }
            catch (AsesoriasException ex)
            {
                await Shell.Current.DisplayAlertAsync("No se pudo inscribir", ex.Message, "Ok");
            }
            finally { IsBusy = false; }
        }

        private async Task CancelarInscripcion(InscripcionDTO inscripcion)
        {
            try
            {
                bool confirm = await Shell.Current.DisplayAlertAsync("Cancelar Inscripción", $"¿Seguro que deseas cancelar tu inscripción a {inscripcion.Materia}?", "Sí", "No");
                if (confirm)
                {
                    IsBusy = true;
                    await _inscripcionService.CancelarAscync(inscripcion.Id);
                    await LoadAgenda(); // Recargar la lista
                }
            }
            catch (AsesoriasException ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "Ok");
            }
            finally { IsBusy = false; }
        }

        // ==========================================
        // ACCIONES DEL TUTOR (MIS ASESORÍAS)
        // ==========================================

        private async Task GestionarSolicitud(AlumnosInscritosDTO alumno, bool aceptar)
        {
            if (AsesoriaSeleccionada == null || alumno == null) return;

            try
            {
                IsBusy = true;
                if (aceptar)
                    await _inscripcionService.AceptarAsync(alumno.Id);
                else
                    await _inscripcionService.RechazarAscyn(alumno.Id);

                // Recargamos la lista de mis asesorías para actualizar los estados
                await LoadMisAsesorias();

                // Actualizamos la referencia del modal con los datos frescos
                var actualizada = MisAsesorias.FirstOrDefault(a => a.Id == AsesoriaSeleccionada.Id);
                if (actualizada != null) AsesoriaSeleccionada = actualizada;
            }
            catch (AsesoriasException ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "Ok");
            }
            finally { IsBusy = false; }
        }

        private async Task EliminarAsesoriaTutor(DetallesAsesoriaTutorDTO asesoria)
        {
            try
            {
                bool confirm = await Shell.Current.DisplayAlertAsync("Cancelar Asesoría", "¿Estás seguro de que deseas cancelar esta asesoría?", "Sí", "No");
                if (confirm && asesoria != null)
                {
                    IsBusy = true;
                    await _asesoriaService.CancelarAsync(asesoria.Id);
                    await LoadMisAsesorias();
                    IsModalVisible = false;
                }
            }
            catch (AsesoriasException ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "Ok");
            }
            finally { IsBusy = false; }
        }

        // ==========================================
        // CREAR / EDITAR ASESORÍA
        // ==========================================

        private async Task IrAgregarEditar(DetallesAsesoriaTutorDTO? asesoria)
        {
            var parametros = new Dictionary<string, object>();

            if (asesoria != null)
            {
                // MODO EDICIÓN
                TituloPagina = "Editar asesoria";
                _idAsesoriaAEditar = asesoria.Id;
                CreateAsesoria = new CreateEditAsesoriaDTO
                {
                    Materia = asesoria.Materia,
                    Fecha = asesoria.Fecha,
                    Hora = asesoria.Hora,
                    Cupo = asesoria.Cupo,
                    Lugar = asesoria.Lugar,
                    Descripcion = asesoria.Descripcion
                };
            }
            else
            {
                // MODO CREACIÓN
                TituloPagina = "Nueva asesoria";
                _idAsesoriaAEditar = null;
                CreateAsesoria = new CreateEditAsesoriaDTO();
            }

            IsModalVisible = false;
            await Shell.Current.GoToAsync("agregareditar");
        }

        private async Task Publicar()
        {
            try
            {
                if (CreateAsesoria != null)
                {
                    var res = _createAsesoriaValidator.Validate(CreateAsesoria);

                        if (res.IsValid)
                    {
                        IsBusy = true;
                        if (_idAsesoriaAEditar.HasValue)
                        {
                            // Actualizar (PUT)
                            await _asesoriaService.UpdateAsync(_idAsesoriaAEditar.Value, CreateAsesoria);
                        }
                        else
                        {
                            // Crear (POST)
                            await _asesoriaService.PostAsync(CreateAsesoria);
                        }

                        await Shell.Current.GoToAsync(".."); // Regresa a Mis Asesorias
                    }
                    else
                    {
                        await Shell.Current.DisplayAlertAsync("Error de validación", string.Join("\n", res.Errors.Select(e => e.ErrorMessage)), "Ok");
                    }
                }
            }
            catch (AsesoriasException ex)
            {
                await Shell.Current.DisplayAlertAsync("Error al guardar", ex.Message, "Ok");
            }
            finally { IsBusy = false; }
        }

        // ==========================================
        // LOGOUT
        // ==========================================
        private async Task Logout()
        {
            IsMenuVisible = false;
            Username = string.Empty;
            SecureStorage.Default.RemoveAll();
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}