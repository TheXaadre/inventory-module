using InventoryModule.ViewModels;

namespace InventoryModule.Views
{
    public partial class InventoryListPage : ContentPage
    {
        private readonly InventoryListViewModel _viewModel;

        public InventoryListPage(InventoryListViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadItemsCommand.ExecuteAsync(null);
        }
    }
}
