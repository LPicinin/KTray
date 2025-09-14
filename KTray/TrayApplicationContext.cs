using System.Net;

namespace KTray;

public class TrayApplicationContext : ApplicationContext
{
    private NotifyIcon trayIcon;
    public TrayApplicationContext()
    {
        // Initialize Tray Icon
        trayIcon = new NotifyIcon()
        {
            Icon = SystemIcons.Application,
            Text = "Webhook Printer",
            Visible = true,
            ContextMenuStrip = new ContextMenuStrip()
        };

        trayIcon.ContextMenuStrip.Items.Add("Configurações", null, (s, e) => ShowConfig());
        trayIcon.ContextMenuStrip.Items.Add("Sair", null, (s, e) => Exit());

        // Inicia servidor web em paralelo
        StartWebhookServer();
    }
    private static async void StartWebhookServer()
    {
        var listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:5000/");
        listener.Start();

        Console.WriteLine("Webhook ativo em http://localhost:5000/");

        while (true)
        {
            var context = await listener.GetContextAsync();
            var request = context.Request;

            using var reader = new StreamReader(request.InputStream, request.ContentEncoding);
            var body = await reader.ReadToEndAsync();

            // Aqui você chama sua rotina de impressão
            Console.WriteLine("Recebido: " + body);

            var responseString = "Enviado para impressão";
            var buffer = System.Text.Encoding.UTF8.GetBytes(responseString);
            context.Response.ContentLength64 = buffer.Length;
            await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
        }
    }

    private void ShowConfig()
    {
        var form = new ConfigurationForm();
        form.ShowDialog();
    }

    private void Exit()
    {
        trayIcon.Visible = false;
        Application.Exit();
    }
}