using System.Diagnostics;
using PuneStrayCare.ViewModels;

namespace PuneStrayCare.Views
{
    public partial class FosterPage : ContentPage
    {
        public FosterPage(FosterViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            try
            {
                if (BindingContext is FosterViewModel vm)
                {
                    await vm.LoadFostersCommand.ExecuteAsync(null);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"FosterPage OnAppearing Error: {ex.Message}");
            }
        }
    }
}
