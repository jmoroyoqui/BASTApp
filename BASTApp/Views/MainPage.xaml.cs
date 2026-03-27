namespace BASTApp.Views;

public partial class MainPage : ContentPage
{
    private readonly IServiceProvider _serviceProvider;
	public MainPage(IServiceProvider serviceProvider)
	{
		InitializeComponent();
        _serviceProvider = serviceProvider;
	}

    private async void OnManageClicked(object sender, EventArgs e)
    {
        var page = _serviceProvider.GetService<ManageTopicsPage>();
        await Navigation.PushAsync(page);
    }

    private async void OnStartGameClicked(object sender, EventArgs e)
    {
        var page = _serviceProvider.GetService<GameSetupPage>();
        await Navigation.PushAsync(page);
    }
}