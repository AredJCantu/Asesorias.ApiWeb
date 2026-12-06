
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

        // Agrega esta nueva propiedad
        public bool HasError => !string.IsNullOrEmpty(Error);

        // Propiedades Login
        private LoginDTO? _AlumnoLogin=new();

        public LoginDTO? AlumnoLogin
        {
            get { return _AlumnoLogin; }
            set { SetProperty(ref _AlumnoLogin, value); }
        }

        // Propiedades Registro
        private RegistroDTO? _newAlumno;

        public RegistroDTO? NewAlumno
        {
            get { return _newAlumno; }
            set { SetProperty(ref _newAlumno, value); }
        }

        // Comandos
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
            GoToRegisterCommand = new Command(async ()=> await GoToRegister());
            GoToLoginCommand = new Command(async () => await GoToLogin());
            CheckConnected();

        }
        private async void CheckConnected()
        {
            var connectado = await SecureStorage.Default.GetAsync("JwtToken");

            if (connectado is not null)
            {
                await Task.Delay(1000);
                await Shell.Current.GoToAsync("//main");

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
                        IsBusy = false;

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
                }
            }
            catch (ApiValidationException ex)
            {
                Error = string.Join("\n", ex.Errores);
            }
        }

        private async Task Register()
        {
            try
            {
                if (NewAlumno != null)
                {
                    Error = string.Empty;
                    var validation = registerValidator.Validate(NewAlumno);

                    IsBusy = true;
                    
                    var success = await _userService.Register(NewAlumno);
                    IsBusy = false;

                    if (success!=null)
                    {
                        await Shell.Current.DisplayAlertAsync("Éxito", "Usuario registrado correctamente. Ya puedes iniciar sesión.", "Ok");
                        await Shell.Current.GoToAsync(".."); // Regresa al Login
                    }
                    else
                    {
                        Error = string.Join("\n",validation.Errors);
                    }
                }

            }
            catch(ApiValidationException ex)
            {
                Error = string.Join("\n",ex.Message);
            }
            
        }
    }
}
