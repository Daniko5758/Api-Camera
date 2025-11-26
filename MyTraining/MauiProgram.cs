using Microsoft.Extensions.Logging;
using MyTraining.Services;
using MyTraining.Shared.Services;   

namespace MyTraining
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {

            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // Add device-specific services used by the MyTraining.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            builder.Services.AddSingleton<ICameraService, MyTraining.Services.MauiCameraService>();


            builder.Services.AddMauiBlazorWebView();
            //builder.Services.AddHttpClient<ApiService>(client =>
            //{
            //    // sesuaikan dengan port backend kamu
            //    client.BaseAddress = new Uri("https://172.20.10.2:7055");
            //});

            string baseAddress;

#if ANDROID
            baseAddress = "http://172.20.10.2:5013";
#else
            // KHUSUS WINDOWS & iOS: Gunakan Localhost
            // Windows lebih stabil menggunakan localhost daripada IP sendiri
            baseAddress = "http://localhost:5013"; 
#endif

            builder.Services.AddHttpClient<ApiService>(client =>
            {
                client.BaseAddress = new Uri(baseAddress);
            })
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                // Bypass SSL Certificate (Penting untuk Android & Windows Localhost)
                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                return handler;
            });

            // === AKHIR KONFIGURASI ===

            return builder.Build();
        }
    }
}
