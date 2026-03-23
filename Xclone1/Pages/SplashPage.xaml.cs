namespace Xclone1.Pages;

public partial class SplashPage : ContentPage
{
	public SplashPage()
	{
		InitializeComponent();

	}

    //navigate to login page after 3 seconds
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await Task.Delay(3000); // Wait for 3 seconds
		Application.Current.MainPage = new LoginPage(); // Navigate to LoginPage
    }


}