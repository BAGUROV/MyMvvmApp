using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MyMvvmApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase _currentViewModel;

    public AuthViewModel AuthViewModel { get; }
    public View1ViewModel View1 { get; }
    public View2ViewModel View2 { get; }

    public MainViewModel(AuthViewModel authViewModel, View1ViewModel view1, View2ViewModel view2)
    {
        AuthViewModel = authViewModel;
        View1 = view1;
        View2 = view2;
        _currentViewModel = view1;
    }

    [RelayCommand]
    private void NavigateToView1() => CurrentViewModel = View1;

    [RelayCommand]
    private void NavigateToView2() => CurrentViewModel = View2;
}
