using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DInos.Models;
using DInos.Service;

namespace DInos.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private SQLiteService sqliteService =new();
    [ObservableProperty] private Dinosaurio _dino =new();
    [ObservableProperty] private AvaloniaList<Dinosaurio> _listaDinosaurios = new();
    
    public MainViewModel()
    {
       Cargar(); 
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