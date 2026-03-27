using BASTApp.Models;

namespace BASTApp.Views;

public partial class GamePage : ContentPage
{
    private List<Topic> _topics;
    private int _index = 0;

    public GamePage(List<Topic> topics)
    {
        InitializeComponent();
        _topics = topics;
        Show();
    }

    

    private void Show()
    {
        if (_index >= _topics.Count)
        {
            TopicLabel.Text = "Fin del juego";
            return;
        }

        TopicLabel.Text = _topics[_index].Name;
        ProgressLabel.Text = $"{_index + 1}/{_topics.Count}";
    }

    private void OnNext(object sender, EventArgs e)
    {
        _index++;
        Show();
    }
}