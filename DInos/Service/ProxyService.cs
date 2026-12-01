using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace DInos.Service;

public class ProxyService
{
    private TcpListener? listener;

    public void Iniciar(int puertoLocal, string ip, int puertoRemoto)
    {
        // Una instancia por puerto; evitar iniciar dos veces el mismo servicio.
        if (listener != null)
            return;

        // Solo escuchar en el propio dispositivo.
        var servidor = new TcpListener(IPAddress.Loopback, puertoLocal);
        servidor.Start();
        listener = servidor;

        // Escuchar sin bloquear la interfaz.
        _ = Escuchar(servidor, ip, puertoRemoto);
    }

    private async Task Escuchar(TcpListener servidor, string ip, int puerto)
    {
        try
        {
            while (true)
            {
                var cliente = await servidor.AcceptTcpClientAsync();
                // Cada conexión tiene su propio destino TCP.
                _ = Redirigir(cliente, ip, puerto);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
        }
    }

    private async Task Redirigir(TcpClient cliente, string ip, int puerto)
    {
        using (cliente)
        using (var destino = new TcpClient())
        {
            try
            {
                await destino.ConnectAsync(ip, puerto);

                var origen = cliente.GetStream();
                var remoto = destino.GetStream();

                // Copiar peticiones y respuestas en ambas direcciones.
                await Task.WhenAny(
                    origen.CopyToAsync(remoto),
                    remoto.CopyToAsync(origen));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
    }

    public void Detener()
    {
        // Liberar el puerto local.
        listener?.Stop();
        listener = null;
    }
}