using BASTApp.Models;
using BASTApp.Services;

namespace BASTApp.Views;

public partial class AddEditTopicPage : ContentPage
{
    private readonly TopicService _service;

    public AddEditTopicPage(TopicService service)
    {
        InitializeComponent();
        _service = service;
    }

    private async void OnSave(object sender, EventArgs e)
    {
        var topic = new Topic
        {
            Name = NameEntry.Text
        };

        await _service.Add(topic);

        await Navigation.PopAsync();
    }
}