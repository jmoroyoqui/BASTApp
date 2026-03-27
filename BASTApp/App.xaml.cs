using BASTApp.Data;
using Microsoft.Extensions.DependencyInjection;

namespace BASTApp
{
    public partial class App : Application
    {
        public App(IServiceProvider serviceProvider, DataService db)
        {
            InitializeComponent();

            Task.Run(async () => await db.Init());

            var mainPage = serviceProvider.GetRequiredService<BASTApp.Views.MainPage>();

            MainPage = new NavigationPage(mainPage);
        }
    }
}
