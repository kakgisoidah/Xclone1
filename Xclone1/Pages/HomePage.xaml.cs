namespace Xclone1.Pages;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        
        Application.Current.MainPage = new CreateTweetPage();
    }

    private void ImageButton_Clicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new HomePage();
    }

    

    private void ImageButton_Clicked_2(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NotificationsPage();
    }

    private void ImageButton_Clicked_1(object sender, EventArgs e)
    {
        Application.Current.MainPage = new ProfilePage();
    }
}