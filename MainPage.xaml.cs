using System.Diagnostics;
using PuneStrayCare.ViewModels;

namespace PuneStrayCare;

public partial class MainPage : ContentPage
{
	public MainPage(MainViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		try
		{
			if (BindingContext is MainViewModel vm)
			{
				await vm.LoadDashboardStatsCommand.ExecuteAsync(null);
			}
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"MainPage OnAppearing Error: {ex.Message}");
		}
	}
}
