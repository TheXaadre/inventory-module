using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventoryModule.Models;
using InventoryModule.Services;

namespace InventoryModule.ViewModels
{
    [QueryProperty(nameof(ItemId), "ItemId")]
    public partial class InventoryDetailViewModel : ObservableObject
    {
        private readonly IInventoryApiService _apiService;

        public InventoryDetailViewModel(IInventoryApiService apiService)
        {
            _apiService = apiService;
        }

        [ObservableProperty]
        private int itemId;

        [ObservableProperty]
        private InventoryItem? item;

        [ObservableProperty]
        private int editedQuantity;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string? errorMessage;

        partial void OnItemIdChanged(int value)
        {
            // Triggered automatically by Shell when the query property is set.
            _ = LoadItemAsync(value);
        }

        private async Task LoadItemAsync(int id)
        {
            IsBusy = true;
            ErrorMessage = null;

            var result = await _apiService.GetInventoryItemsAsync();

            if (result.IsSuccess)
            {
                Item = result.Value!.FirstOrDefault(i => i.ItemId == id);
                EditedQuantity = Item?.CurrentQuantity ?? 0;
            }
            else
            {
                ErrorMessage = result.ErrorMessage;
            }

            IsBusy = false;
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (Item is null) return;

            if (EditedQuantity < 0)
            {
                ErrorMessage = "Quantity cannot be negative.";
                return;
            }

            IsBusy = true;
            ErrorMessage = null;

            var result = await _apiService.UpdateQuantityAsync(Item.ItemId, EditedQuantity);

            if (result.IsSuccess)
            {
                Item = result.Value;
                await Shell.Current.DisplayAlert("Success", "Quantity updated.", "OK");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                ErrorMessage = result.ErrorMessage;
                await Shell.Current.DisplayAlert("Error", result.ErrorMessage, "OK");
            }

            IsBusy = false;
        }
    }
}
