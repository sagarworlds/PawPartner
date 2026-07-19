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
            if (BindingContext is AmbulanceViewModel vm)
            {
                await vm.LoadAmbulanceDataCommand.ExecuteAsync(null);
            }
        }
    }
}
