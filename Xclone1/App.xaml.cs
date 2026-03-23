using Microsoft.Extensions.DependencyInjection;
using Xclone1.Pages;

namespace Xclone1
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NotificationsPage();  
        }

    }
}