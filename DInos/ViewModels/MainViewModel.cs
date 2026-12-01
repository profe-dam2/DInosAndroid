using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DialogHostAvalonia;
using DInos.Models;
using DInos.Service;
using DInos.Views.Dialogs;

namespace DInos.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private static readonly ProxyService proxyLogin = new();
    private static readonly ProxyService proxyApi = new();
    
    private SQLiteService sqliteService =new();
    [ObservableProperty] private Dinosaurio _dino =new();
    [ObservableProperty] private AvaloniaList<Dinosaurio> _listaDinosaurios = new();
    
    public MainViewModel()
    { 
        proxyLogin.Iniciar(8081, "192.168.22.14", 8081);
        proxyApi.Iniciar(8082, "192.168.22.14", 8082);
        Cargar(); 
    }

    [RelayCommand]
    public void CerrarLoginDialog()
    {
        DialogHost.Close("LoginDialog");
    }

    [RelayCommand]
    private void AbrirLogin()
    {
        var loginDialog =  new LoginDialog() { DataContext = this };
        DialogHost.Show(loginDialog, "LoginDialog");
    }
    
    [RelayCommand]
    private void Cargar()
    {
        ListaDinosaurios = sqliteService.ObtenerTodos();
    }

    [RelayCommand]
    private void Insertar()
    {
        sqliteService.Insertar(Dino);
        Dino = new();
        Cargar();
    }
}