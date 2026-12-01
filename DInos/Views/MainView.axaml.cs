using System;
using System.Linq;
using System.Net;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.SimplePreferences;

namespace DInos.Views;

public partial class MainView : UserControl
{
    // Evitar que diferentes instancias abran el mismo puerto simultáneamente.
    private static bool iniciandoSesion;
    public MainView()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            // Si ya hay un intento o un token, no abrir otra vez el navegador.
            if (iniciandoSesion ||
                !string.IsNullOrEmpty(Preferences.Get("token", "")))
                return;

            iniciandoSesion = true;

            try
            {
                // Escuchar antes de abrir Chrome.
                using var listener = new HttpListener();
                listener.Prefixes.Add("http://localhost:7891/retorno/");
                listener.Start();

                await TopLevel.GetTopLevel(this)!.Launcher
                    .LaunchUriAsync(new Uri("http://localhost:8081/login"));

                // Limitar la espera para no dejar el receptor abierto indefinidamente.
                var context = await listener.GetContextAsync()
                    .WaitAsync(TimeSpan.FromMinutes(3));

                // Prueba de recepción de la cookie, sin mostrar su contenido.
                string? token = context.Request.Cookies["AUTH_TOKEN"]?.Value;

                if (!string.IsNullOrEmpty(token))
                {
                    // Almacenamiento experimental del proyecto de clase.
                    Preferences.Set("token", token);
                    Console.WriteLine("JWT recibido: " + token.Length);

                    // Solicitar a Android volver a la actividad principal.
                    context.Response.Redirect("androidexample://login");
                }
                else
                {
                    context.Response.StatusCode = 400;
                    Console.WriteLine("Cookie AUTH_TOKEN ausente");
                }

                context.Response.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR LOGIN: " + ex.Message);
            }
            finally
            {
                iniciandoSesion = false;
            }
        };
        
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
  
}