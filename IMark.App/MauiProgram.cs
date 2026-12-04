using IMark.App.Services;
using IMark.Shared.Interfaces;
using IMark.Shared.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace IMark.App
{
    public static class MauiProgram
    {
        private static string GetBaseAddress()
        {
            // URL definida no build (-p:ApiBaseUrl=...) vence os endereços de desenvolvimento
            var configured = typeof(MauiProgram).Assembly
                .GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(a => a.Key == "ApiBaseUrl")?.Value;
            if (!string.IsNullOrWhiteSpace(configured))
                return configured;

            #if ANDROID
                if (Android.OS.Build.Brand == "google")
                    return "https://10.0.2.2:7094"; // emulator

                return "https://localhost:7094"; // device físico (usa adb reverse tcp:7094 tcp:7094)
            #elif IOS || MACCATALYST
                return "https://localhost:7094";
            #else
                return "https://localhost:7094";
            #endif
        }

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            builder.Services.AddSingleton<TimeCheckService>();

            builder.Services.AddSingleton<ITokenStorage, SecureTokenStorage>();
            builder.Services.AddTransient<AuthTokenHandler>();
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<AuthenticationStateProvider, JwtAuthStateProvider>();
            builder.Services.AddSingleton<JwtAuthStateProvider>(sp =>
                (JwtAuthStateProvider)sp.GetRequiredService<AuthenticationStateProvider>());

            builder.Services.AddAuthorizationCore();

            builder.Services.AddSingleton(sp =>
            {
                var handler = sp.GetRequiredService<AuthTokenHandler>();

                #if DEBUG && ANDROID
                    handler.InnerHandler = new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback =
                            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                    };
                #else
                        handler.InnerHandler = new HttpClientHandler();
                #endif

                return new HttpClient(handler)
                {
                    BaseAddress = new Uri(GetBaseAddress())
                };
            });

            #if DEBUG
                        builder.Services.AddBlazorWebViewDeveloperTools();
                        builder.Logging.AddDebug();
            #endif

            return builder.Build();
        }
    }
}