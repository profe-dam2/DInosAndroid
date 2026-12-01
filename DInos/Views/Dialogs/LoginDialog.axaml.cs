using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.SimplePreferences;
using DInos.ViewModels;

namespace DInos.Views.Dialogs;

public partial class LoginDialog : UserControl
{
    public LoginDialog()
    {
        InitializeComponent();
    }
    
    private async void Navegador_LoginCompletado(object? sender, WebViewNavigationCompletedEventArgs e)
    {
        var gestor = NavegadorWeb.TryGetCookieManager();

        if (gestor == null)
        {
            return;
        }

        var cookies = await gestor.GetCookiesAsync();
        var cookie = cookies.FirstOrDefault(c => c.Name == "AUTH_TOKEN");
        if (cookie == null)
        {
            return;
        }
        Preferences.Set("token", cookie);
        MainViewModel vm = (MainViewModel)DataContext;
        vm.CerrarLoginDialogCommand.Execute(null);
    } 
}