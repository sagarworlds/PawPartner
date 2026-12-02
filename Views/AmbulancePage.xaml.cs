using System.Diagnostics;
using PuneStrayCare.ViewModels;

namespace PuneStrayCare.Views
{
    public partial class AmbulancePage : ContentPage
    {
        public AmbulancePage(AmbulanceViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            try
            {
                if (BindingContext is AmbulanceViewModel vm)
                {
                    await vm.LoadAmbulanceDataCommand.ExecuteAsync(null);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AmbulancePage OnAppearing Error: {ex.Message}");
            }
        }
    }
}
