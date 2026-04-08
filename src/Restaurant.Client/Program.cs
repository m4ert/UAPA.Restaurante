using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Restaurant.Client.Features.Main;
using Restaurant.Client.Features.Auth;
using Restaurant.Client.Features.Sales;
using Restaurant.Client.Features.Admin;
using Restaurant.Client.Services;
using System.Globalization;

namespace Restaurant.Client;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // Forzar español en toda la app
        Thread.CurrentThread.CurrentCulture   = new CultureInfo("es-ES");
        Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // HTTP Client apuntando a la WebAPI
                services.AddHttpClient<IApiService, ApiService>(client =>
                {
                    client.BaseAddress = new Uri("http://localhost:5049/");
                })
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                });

                // Sesión compartida durante toda la vida de la aplicación
                services.AddSingleton<SessionContext>();

                // Servicio de generación de PDFs (centralizado)
                services.AddSingleton<PdfReportService>();

                // Formularios registrados en DI para recibir sus dependencias
                services.AddTransient<LoginForm>();
                services.AddTransient<Form1>();
                services.AddTransient<Restaurant.Client.Features.Users.UsuariosForm>();
                services.AddTransient<Restaurant.Client.Features.Products.InventarioForm>();
                services.AddTransient<VentasForm>();
                services.AddTransient<ReportesForm>();
            })
            .Build();

        using var scope    = host.Services.CreateScope();
        var services       = scope.ServiceProvider;

        var loginForm = services.GetRequiredService<LoginForm>();
        if (loginForm.ShowDialog() == DialogResult.OK)
        {
            var mainForm = services.GetRequiredService<Form1>();
            Application.Run(mainForm);
        }
    }
}