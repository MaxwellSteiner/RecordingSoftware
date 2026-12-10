using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
namespace MyMauiApp;

public partial class MainPage : ContentPage
{

	public MainPage()
	{
		InitializeComponent();
	}

    private void OnFileTapped(object? sender, EventArgs e)
    {
        FileMenu.IsVisible = !FileMenu.IsVisible;
    }

    private void OnEditTapped(object? sender, EventArgs e)
    {
        EditMenu.IsVisible = !EditMenu.IsVisible;
    }

    private void OnModeTapped(object? sender, EventArgs e)
    {
        ModeMenu.IsVisible = !ModeMenu.IsVisible;
    }

    private void OnEffectsTapped(object? sender, EventArgs e)
    {
        EffectsMenu.IsVisible = !EffectsMenu.IsVisible;
    }

	private void OnAddInputClicked(object? sender, EventArgs e)
	{
		var card = CreateTrackCard($"Input {TracksLayout.Children.Count}");

		TracksLayout.Children.Insert(TracksLayout.Children.Count - 1, card);
	}

	private Border CreateTrackCard(string name)
	{
		var label = new Label
        {
          Text = name,
          TextColor = Colors.White,
          HorizontalOptions = LayoutOptions.Center,  
        };
        
        var settingsButton = new Button
        {
            Text = "Settings",
            BackgroundColor = Color.FromArgb("#497c80"),
        };

        var slider = new Slider
        {
            Minimum = 0,
            Maximum = 100,
            Value = 50,
        };

        var layout = new VerticalStackLayout
        {
            Children =
            {
                label,
                settingsButton,
                slider
            }
        };

        var border = new Border
        {
            WidthRequest = 150,
            HeightRequest = 220,
            BackgroundColor = Color.FromArgb("#294345"),
            Stroke = Color.FromArgb("#444444"),
            StrokeThickness = 1,
            Padding = 10,
            Margin = 5,
            Content = layout
        };
        return border;
	}
}
