using Asesorias.Maui.Helpers;
using Asesorias.Maui.Models;
using Asesorias.Maui.Services;
using AsesoriasCore.Common;
using AsesoriasCore.DTOs;
using AsesoriasCore.Validators;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Asesorias.Maui.ViewModels
{
    public class UserViewModel : BaseViewModel
    {
        private readonly UsersService _userService;
        private readonly LoginValidator loginValidator;
        private readonly RegistroValidator registerValidator;
        private string _error;

        public string Error
        {
            get => _error;
            set
            {
                SetProperty(ref _error, value);
                OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrEmpty(Error);

        private LoginDTO? _AlumnoLogin = new();
        public LoginDTO? AlumnoLogin
        {
            get { return _AlumnoLogin; }
            set { SetProperty(ref _AlumnoLogin, value); }
        }

        private RegistroDTO? _newAlumno;
        public RegistroDTO? NewAlumno
        {
            get { return _newAlumno; }
            set { SetProperty(ref _newAlumno, value); }
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }
        public ICommand GoToRegisterCommand { get; }
        public ICommand GoToLoginCommand { get; }

        public UserViewModel(UsersService userService, LoginValidator loginValidator, RegistroValidator registerValidator)
        {
            _userService = userService;
            this.loginValidator = loginValidator;
            this.registerValidator = registerValidator;
            LoginCommand = new Command(async () => await Login());
            RegisterCommand = new Command(async () => await Register());
            GoToRegisterCommand = new Command(async () => await GoToRegister());
            GoToLoginCommand = new Command(async () => await GoToLogin());

            // NOTA: Es mejor llamar a CheckConnected desde el OnAppearing de la vista, 
            // no desde el constructor, para evitar crasheos al inicio.
        }

        public async Task CheckConnected()
        {
            try
            {
                var connectado = await SecureStorage.Default.GetAsync("JwtToken");
                if (connectado is not null)
                {
                    await Task.Delay(500); // Bajar el delay
                    await Shell.Current.GoToAsync("//main");
                }
            }
            catch (Exception ex)
            {
                // Si falla, silenciosamente lo dejamos en el login
                System.Diagnostics.Debug.WriteLine($"Error en CheckConnected: {ex.Message}");
            }
        }

        async Task GoToRegister()
        {
            NewAlumno = new();
            await Shell.Current.GoToAsync("register");
        }

        async Task GoToLogin()
        {
            AlumnoLogin = new();
            await Shell.Current.GoToAsync("..");
        }

        private async Task Login()
        {
            if (IsBusy) return; // Evita doble clic

            try
            {
                Error = string.Empty;
                if (AlumnoLogin != null)
                {
                    var validation = loginValidator.Validate(AlumnoLogin);
                    if (validation.IsValid)
                    {
                        IsBusy = true;
                        var result = await _userService.Login(AlumnoLogin);

                        if (result)
                        {
                            await Shell.Current.GoToAsync("//main");
                            AlumnoLogin = new();
                        }
                        else
                        {
                            Error = string.Join("\n", validation.Errors);
                        }
                    }
                    else
                    {
                        Error = string.Join("\n", validation.Errors.Select(e => e.ErrorMessage));
                    }
                }
            }
            catch (ApiValidationException ex)
            {
                Error = string.Join("\n", ex.Errores);
            }
            catch (Exception ex) // <-- Catch general para no cerrar la app
            {
                Error = $"Error inesperado: {ex.Message}";
                await Shell.Current.DisplayAlertAsync("Error", Error, "Ok");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task Register()
        {
            if (IsBusy) return; // Evita doble clic

            try
            {
                if (NewAlumno != null)
                {
                    Error = string.Empty;
                    var validation = registerValidator.Validate(NewAlumno);

                    if (validation.IsValid)
                    {
                        IsBusy = true;
                        var success = await _userService.Register(NewAlumno);

                        if (success != null)
                        {
                            await Shell.Current.DisplayAlertAsync("Éxito", "Usuario registrado correctamente. Ya puedes iniciar sesión.", "Ok");
                            await Shell.Current.GoToAsync("..");
                        }
                        else
                        {
                            Error = string.Join("\n", validation.Errors.Select(e => e.ErrorMessage));
                        }
                    }
                    else
                    {
                        Error = string.Join("\n", validation.Errors.Select(e => e.ErrorMessage));
                    }
                }
            }
            catch (ApiValidationException ex)
            {
                Error = string.Join("\n", ex.Errores);
            }
            catch (Exception ex) // <-- Catch general para no cerrar la app
            {
                Error = $"Error inesperado: {ex.Message}";
                await Shell.Current.DisplayAlertAsync("Error", Error, "Ok");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}