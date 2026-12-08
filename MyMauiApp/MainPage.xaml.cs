using System.Collections.ObjectModel;

namespace MyMauiApp;

public partial class MainPage : ContentPage
{
	public ObservableCollection<InputManager> Inputs { get; } = new();
	public MainPage()
	{
		InitializeComponent();
		BindingContext = this;
	}

	// private void OnCounterClicked(object? sender, EventArgs e)
	// {
	// 	count++;
//https://msdn.microsoft.com/query/roslyn.query?appId%3Droslyn%26k%3Dk%28CS0103%29
	// 	if (count == 1)
	// 		CounterBtn.Text = $"Clicked {count} time";
	// 	else
	// 		CounterBtn.Text = $"Clicked {count} times";

	// 	SemanticScreenReader.Announce(CounterBtn.Text);
	// }
}
