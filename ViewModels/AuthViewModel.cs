using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyMvvmApp.Models;
using MyMvvmApp.Services;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MyMvvmApp.ViewModels
{
    public partial class AuthViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly IUserSession _userSession;
        private readonly IDialogService _dialogService;

        [ObservableProperty] private string _email = string.Empty;
        [ObservableProperty] private string _password = string.Empty;
        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private string _errorMessage = string.Empty;

        public bool IsAuthenticated => _userSession.IsAuthenticated;

        public AuthViewModel(IAuthService authService, IUserSession userSession, IDialogService dialogService)
        {
            _authService = authService;
            _userSession = userSession;
            _dialogService = dialogService;
            _userSession.AuthStateChanged += () => OnPropertyChanged(nameof(IsAuthenticated));
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password)) 
                return;

            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                var response = await _authService.LoginAsync(Email, Password);
                if (response != null && response.User != null)
                {
                    _userSession.SetUser(response.User, response.AccessToken, response.RefreshToken);
                    Email = string.Empty; Password = string.Empty;
                }
                else
                    ErrorMessage = "Неверный email или пароль.";
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "Ошибка сервера. Попробуйте позже.";
            }
            catch (Exception)
            {
                ErrorMessage = "Неизвестная ошибка.";
            }
            finally
            {
                IsBusy = false; 
            }
        }

        [RelayCommand]
        private void Logout() => _userSession.Clear();

        [RelayCommand]
        private async Task OpenRegisterDialogAsync() => await _dialogService.ShowRegisterDialogAsync();
    }
}
