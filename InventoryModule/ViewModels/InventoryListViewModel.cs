using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventoryModule.Models;
using InventoryModule.Services;
using System.Collections.ObjectModel;

namespace InventoryModule.ViewModels
{
    public partial class InventoryListViewModel : ObservableObject
    {
        private readonly IInventoryApiService _apiService;

        public InventoryListViewModel(IInventoryApiService apiService)
        {
            _apiService = apiService;
        }

        [ObservableProperty]
        private ObservableCollection<InventoryItem> items = new();

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string? errorMessage;

        [RelayCommand]
        private async Task LoadItemsAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            ErrorMessage = null;

            var result = await _apiService.GetInventoryItemsAsync();

            if (result.IsSuccess)
            {
                Items = new ObservableCollection<InventoryItem>(result.Value!);
            }
            else
            {
                ErrorMessage = result.ErrorMessage;
            }

            IsBusy = false;
        }

        [RelayCommand]
        private async Task GoToDetailAsync(InventoryItem item)
        {
            if (item is null) return;

            // Passing the ItemId as a route parameter — the detail page
            // re-fetches or receives the item via query property (see AppShell routing).
            await Shell.Current.GoToAsync($"{nameof(Views.InventoryDetailPage)}?ItemId={item.ItemId}");
        }
    }
}
