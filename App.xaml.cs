namespace FrameLab;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new MainPage()) { Title = "Запись на занятие по фотографии" };
#if WINDOWS
        window.Width = 680;
        window.Height = 800;
        window.MinimumWidth = 390;
        window.MinimumHeight = 440;
#endif
        return window;
    }
}
