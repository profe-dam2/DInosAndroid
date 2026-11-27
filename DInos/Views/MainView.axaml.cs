using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.SimplePreferences;

namespace DInos.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    private async void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        
    }
    //private void DataContex()
    //{
   //     ConfigPage page = new ConfigPage();
    //    page.DataContext = DataContext;
    //    await Navegador.PushAsync(page);
  //  }
  private async void Navegador_LoginCompletado(object? sender, WebViewNavigationCompletedEventArgs e)
  {
      var gestor = NavegadorWeb.TryGetCookieManager();

      if (gestor == null)
      {
          return;
      }

      var cookies = await gestor.GetCookiesAsync();
      var cookie = cookies.FirstOrDefault(c => c.Name == "AUTH_TOKEN" && 
                                               c.Domain.TrimStart('.') == "192.168.29.12" &&
                                               !c.Expired);
      if (cookie == null)
      {
          return;
      }
      Preferences.Set("token", cookie);
      TOKEN.Text = cookie.ToString();
  }
}