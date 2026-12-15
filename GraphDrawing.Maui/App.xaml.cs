namespace GraphDrawing.Maui;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell())
		{
			Title = "GraphDrawing (.NET 11 MAUI)",
			Width = 1280,
			Height = 820,
			MinimumWidth = 960,
			MinimumHeight = 640
		};
	}
}
