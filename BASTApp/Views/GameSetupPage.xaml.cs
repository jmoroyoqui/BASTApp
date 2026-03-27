using BASTApp.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BASTApp.Views;

public partial class GameSetupPage : ContentPage
{
    private readonly TopicService _service;
    private List<Models.Topic> _topics;

    public GameSetupPage(TopicService service)
    {
        InitializeComponent();
        _service = service;
        // Fix CS0029: Await the async method and assign the result
        InitializeTopics();
    }

    // Use async void for initialization in constructor context
    private async void InitializeTopics()
    {
        _topics = await GetTopicsCount();
        TopicsCount.Text = $"Temas disponibles: {_topics.Count}";
    }

    private async Task<List<Models.Topic>> GetTopicsCount()
    {
        return await _service.GetAll();
    }

    private async void OnStart(object sender, EventArgs e)
    {
        var all = await _service.GetAll();
        if (string.IsNullOrEmpty(CountEntry.Text) || !int.TryParse(CountEntry.Text, out var _))
        {
            CountEntry.Text = all.Count.ToString();
        }
        var count = int.Parse(CountEntry.Text);

        var random = all
            .OrderBy(x => Guid.NewGuid())
            .Take(count)
            .ToList();

        await Navigation.PushAsync(new GamePage(random));
    }
}