using PuneStrayCare.ViewModels;

namespace PuneStrayCare.Views
{
    public partial class CensusPage : ContentPage
    {
        public CensusPage(CensusViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is CensusViewModel vm)
            {
                await vm.LoadAnimalsCommand.ExecuteAsync(null);
            }
        }
    }
}
