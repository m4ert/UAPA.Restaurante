using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Restaurant.Client.Features.Main;
using Restaurant.Client.Services;
using System.Globalization;

namespace Restaurant.Client;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // 🔥 FORZAR ESPAÑOL EN TODA LA APP
        Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
        Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.AddHttpClient<IApiService, ApiService>(client =>
                {
                    client.BaseAddress = new Uri("https://localhost:7045/"); // Standard WebApi port or Aspire proxy
                });

                services.AddTransient<Form1>();
            })
            .Build();

        using var scope = host.Services.CreateScope();
        var services = scope.ServiceProvider;
        var mainForm = services.GetRequiredService<Form1>();

        Application.Run(mainForm);
    }
}