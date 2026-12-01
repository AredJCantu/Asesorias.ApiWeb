using Asesorias.Maui.Models;
using Asesorias.Maui.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Asesorias.Maui.ViewModels
{
    public class UserViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;
        private readonly ISessionService _sessionService;
        private string _error;
        private string _loginMatricula;
        private string _loginPassword;
        private string _registerNombre;
        private string _registerMatricula;
        private string _registerPassword;
        private string _registerConfirmPassword;

        public string Error
        {
            get => _error;
            set
            {
                SetProperty(ref _error, value);
                OnPropertyChanged(nameof(HasError)); // <--- Agrega esto
            }
        }

        // Agrega esta nueva propiedad
        public bool HasError => !string.IsNullOrEmpty(Error);

        // Propiedades Login
        public string LoginMatricula { get => _loginMatricula; set => SetProperty(ref _loginMatricula, value); }
        public string LoginPassword { get => _loginPassword; set => SetProperty(ref _loginPassword, value); }

        // Propiedades Registro
        public string RegisterNombre { get => _registerNombre; set => SetProperty(ref _registerNombre, value); }
        public string RegisterMatricula { get => _registerMatricula; set => SetProperty(ref _registerMatricula, value); }
        public string RegisterPassword { get => _registerPassword; set => SetProperty(ref _registerPassword, value); }
        public string RegisterConfirmPassword { get => _registerConfirmPassword; set => SetProperty(ref _registerConfirmPassword, value); }

        // Comandos
        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }
        public ICommand GoToRegisterCommand { get; }
        public ICommand GoToLoginCommand { get; }

        public UserViewModel(IAuthService authService, ISessionService sessionService)
        {
            _authService = authService;
            LoginCommand = new Command(async () => await Login());
            RegisterCommand = new Command(async () => await Register());
            GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("register"));
            GoToLoginCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
            _sessionService = sessionService;
        }

        private async Task Login()
        {
            if (string.IsNullOrWhiteSpace(LoginMatricula) || string.IsNullOrWhiteSpace(LoginPassword))
            {
                Error = "Por favor, ingresa tu matrícula y contraseña.";
                return;
            }

            IsBusy = true;
            Error = string.Empty;

            var user = await _authService.LoginAsync(LoginMatricula, LoginPassword);
            IsBusy = false;

            if (user != null)
            {
                if (user != null)
                {
                    _sessionService.CurrentUser = user; // <-- GUARDAMOS LA SESIÓN
                    await Shell.Current.GoToAsync("//main");
                }
            }
            else
            {
                Error = "Matrícula o contraseña incorrectas.";
            }
        }

        private async Task Register()
        {
            if (string.IsNullOrWhiteSpace(RegisterNombre) || string.IsNullOrWhiteSpace(RegisterMatricula) || string.IsNullOrWhiteSpace(RegisterPassword))
            {
                Error = "Todos los campos son obligatorios.";
                return;
            }

            if (RegisterPassword != RegisterConfirmPassword)
            {
                Error = "Las contraseñas no coinciden.";
                return;
            }

            IsBusy = true;
            Error = string.Empty;

            var newUser = new User { Nombre = RegisterNombre, Matricula = RegisterMatricula, Password = RegisterPassword };
            var success = await _authService.RegisterAsync(newUser);
            IsBusy = false;

            if (success)
            {
                await Shell.Current.DisplayAlert("Éxito", "Usuario registrado correctamente. Ya puedes iniciar sesión.", "Ok");
                await Shell.Current.GoToAsync(".."); // Regresa al Login
            }
            else
            {
                Error = "La matrícula ya está registrada.";
            }
        }
    }
}
