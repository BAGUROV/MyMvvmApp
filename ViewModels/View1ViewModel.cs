using CommunityToolkit.Mvvm.ComponentModel;
using MyMvvmApp.Models;
using MyMvvmApp.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyMvvmApp.ViewModels
{
    public partial class View1ViewModel : ViewModelBase
    {
        [ObservableProperty] private AuthResponseDto? _user;
        [ObservableProperty] private bool _isAuthenticated;

        public View1ViewModel(IUserSession userSession)
        {
            userSession.AuthStateChanged += () =>
            {
                User = userSession.CurrentUser;
                IsAuthenticated = userSession.IsAuthenticated;
            };
        }
    }
}
