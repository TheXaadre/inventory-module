// Snippet to merge into your existing MauiProgram.cs, inside CreateMauiApp()

using InventoryModule.interfaces;
using InventoryModule.Services;
using InventoryModule.ViewModels;
using InventoryModule.Views;

public static class MauiProgramInventoryExtensions
{
    public static MauiAppBuilder RegisterInventoryModule(this MauiAppBuilder builder)
    {
        // --- Services ---
    
       
        builder.Services.AddSingleton<IInventoryApiService, MockInventoryApiService>();

        // If using the real HTTP-backed service instead:
     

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
