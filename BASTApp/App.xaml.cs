using BASTApp.Data;

namespace BASTApp
{
    public partial class App : Application
    {
        public App(DataService db)
        {
            InitializeComponent();

            MainPage = new AppShell();
            Task.Run(async () => await db.Init());
        }
    }
}
