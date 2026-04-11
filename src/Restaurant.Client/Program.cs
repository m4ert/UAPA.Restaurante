using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Restaurant.Client.Features.Admin;
using Restaurant.Client.Features.Auth;
using Restaurant.Client.Features.Kitchen;
using Restaurant.Client.Features.Main;
using Restaurant.Client.Features.Sales;
using Restaurant.Client.Services;
using System.Globalization;

namespace Restaurant.Client;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // Force Spanish locale throughout the app
        Thread.CurrentThread.CurrentCulture   = new CultureInfo("es-ES");
        Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // HTTP Client — SessionContext is injected so ApiService can attach JWT
                services.AddSingleton<SessionContext>();

                services.AddHttpClient<IApiService, ApiService>(client =>
                {
                    client.BaseAddress = new Uri("http://localhost:5049/");
                })
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                });

                // Singleton services
                services.AddSingleton<PdfReportService>();

                // Transient forms (resolved fresh each time they're needed)
                services.AddTransient<LoginForm>();
                services.AddTransient<Form1>();
                services.AddTransient<Restaurant.Client.Features.Users.UsuariosForm>();
                services.AddTransient<Restaurant.Client.Features.Products.InventarioForm>();
                services.AddTransient<VentasForm>();
                services.AddTransient<ReportesForm>();
                services.AddTransient<ConfiguracionForm>();
                services.AddTransient<KitchenDisplayForm>();
            })
            .Build();

        using var scope   = host.Services.CreateScope();
        var services      = scope.ServiceProvider;

        var loginForm = services.GetRequiredService<LoginForm>();
        if (loginForm.ShowDialog() == DialogResult.OK)
        {
            var mainForm = services.GetRequiredService<Form1>();
            Application.Run(mainForm);
        }
    }
}