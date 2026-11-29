using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Microsoft.Extensions.DependencyInjection;
using MyMvvmApp.ViewModels;
using MyMvvmApp.Views;

namespace MyMvvmApp.Services;

public class DialogService : IDialogService
{
    private readonly IServiceProvider _serviceProvider;

    public DialogService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<bool> ShowRegisterDialogAsync()
    {
        var mainWindow = (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
        if (mainWindow == null) 
            return false;

        var window = _serviceProvider.GetRequiredService<RegisterWindow>();
        var viewModel = _serviceProvider.GetRequiredService<RegisterViewModel>();
        window.DataContext = viewModel;

        return await window.ShowDialog<bool>(mainWindow);
    }
}
