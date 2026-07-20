using InventoryModule.ViewModels;

namespace InventoryModule.Views
{
    public partial class InventoryDetailPage : ContentPage
    {
        public InventoryDetailPage(InventoryDetailViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
