using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyMvvmApp.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MyMvvmApp.ViewModels
{
    public partial class RegisterViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly IUserSession _userSession;

        [ObservableProperty] private string _email = string.Empty;
        [ObservableProperty] private string _name = string.Empty;
        [ObservableProperty] private string _password = string.Empty;
        [ObservableProperty] private string _errorMessage = string.Empty;
        [ObservableProperty] private bool _isBusy;

        public event EventHandler<bool>? RequestClose;

        public RegisterViewModel(IAuthService authService, IUserSession userSession)
        {
            _authService = authService;
            _userSession = userSession;
        }

        [RelayCommand]
        private async Task RegisterAsync()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Заполните все поля.";
                return;
            }

            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                var response = await _authService.RegisterAsync(Email, Name, Password);

                if (response != null)
                {
                    _userSession.SetUser(response, string.Empty, string.Empty);
                    RequestClose?.Invoke(this, true);
                }
                else
                {
                    ErrorMessage = "Ошибка регистрации. Возможно, email уже занят.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сети: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            RequestClose?.Invoke(this, false);
        }
    }
}
