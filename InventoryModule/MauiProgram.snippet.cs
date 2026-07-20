// Snippet to merge into your existing MauiProgram.cs, inside CreateMauiApp()

using InventoryModule.Services;
using InventoryModule.ViewModels;
using InventoryModule.Views;

public static class MauiProgramInventoryExtensions
{
    public static MauiAppBuilder RegisterInventoryModule(this MauiAppBuilder builder)
    {
        // --- Services ---
        // Swap to InventoryApiService + AddHttpClient with a real BaseAddress
        // once a real backend is available. Using the mock here since the
        // exercise explicitly allows in-memory/mocked API interaction.
        builder.Services.AddSingleton<IInventoryApiService, MockInventoryApiService>();

        // If using the real HTTP-backed service instead:
        // builder.Services.AddHttpClient<IInventoryApiService, InventoryApiService>(client =>
        // {
        //     client.BaseAddress = new Uri("https://your-api.example.com/");
        // });

        // --- ViewModels ---
        // Transient: a new instance per navigation, avoids stale state between visits
        builder.Services.AddTransient<InventoryListViewModel>();
        builder.Services.AddTransient<InventoryDetailViewModel>();

        // --- Views ---
        builder.Services.AddTransient<InventoryListPage>();
        builder.Services.AddTransient<InventoryDetailPage>();

        return builder;
    }
}

// In MauiProgram.cs:
// var builder = MauiApp.CreateBuilder();
// builder
//     .UseMauiApp<App>()
//     .RegisterInventoryModule();

// In AppShell.xaml.cs constructor, register the route:
// Routing.RegisterRoute(nameof(InventoryDetailPage), typeof(InventoryDetailPage));
