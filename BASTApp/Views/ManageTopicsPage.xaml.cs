using BASTApp.Models;
using BASTApp.Services;
using System.Collections.Generic;

namespace BASTApp.Views;

public partial class ManageTopicsPage : ContentPage
{
    private readonly TopicService _service;
    private readonly IServiceProvider _serviceProvider;

    public ManageTopicsPage(TopicService service, IServiceProvider _serviceProvider)
    {
        InitializeComponent();
        _service = service;
        this._serviceProvider = _serviceProvider;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        TopicsList.ItemsSource = await _service.GetAll();
    }

    private async void OnAdd(object sender, EventArgs e)
    {
        var page = _serviceProvider.GetService<AddEditTopicPage>();
        await Navigation.PushAsync(page);
    }

    private async void OnDelete(object sender, EventArgs e)
    {
        var swipeItem = sender as SwipeItem;

        if (swipeItem?.BindingContext is Topic topic)
        {
            await _service.Delete(topic);
            TopicsList.ItemsSource = await _service.GetAll();
        }
    }

}