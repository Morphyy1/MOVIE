using MOVIE.Services;

namespace MOVIE;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell())
        {
            Width = 368,
            Height = 758
        };

        return window;
    }
}
