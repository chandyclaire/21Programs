
namespace PROJECT_PROEL2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Window window = new Window(new AppShell());

            window.Width = 550;
            window.Height = 800;
            window.TitleBar = new TitleBar
            {
                BackgroundColor = Colors.DarkGray,
                ForegroundColor = Colors.White,
                Title = "21 Programs",
                Icon = "app_icon.png"
            };

            return window;
        }
    }
}