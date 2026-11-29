using Avalonia.Controls;
using MyMvvmApp.ViewModels;

namespace MyMvvmApp.Views;

public partial class RegisterWindow : Window
{
    public RegisterWindow()
    {
        InitializeComponent();
    }
    
    protected override void OnDataContextChanged(System.EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (DataContext is RegisterViewModel vm)
        {
            vm.RequestClose += (sender, result) => Close(result);
        }
    }
}