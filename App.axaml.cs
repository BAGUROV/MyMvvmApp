using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using MyMvvmApp.Services;
using MyMvvmApp.ViewModels;
using MyMvvmApp.Views;
using System;
using System.Net.Http;

namespace MyMvvmApp;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var services = new ServiceCollection();

            services.AddSingleton<IUserSession, UserSession>();
            services.AddSingleton<IAuthService, AuthService>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<HttpClient>();
            services.AddSingleton<MainViewModel>();

            services.AddTransient<AuthViewModel>();
            services.AddTransient<View1ViewModel>();
            services.AddTransient<View2ViewModel>();
            services.AddTransient<RegisterViewModel>(); 
            services.AddTransient<RegisterWindow>();

            services.AddHttpClient<IAuthService, AuthService>(client =>
            {
                client.BaseAddress = new Uri("https://fakeapifordevs.vercel.app/");
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            });

            var serviceProvider = services.BuildServiceProvider();

            desktop.MainWindow = new MainWindow
            {
                DataContext = serviceProvider.GetRequiredService<MainViewModel>()
            };
        }
        base.OnFrameworkInitializationCompleted();
    }
}