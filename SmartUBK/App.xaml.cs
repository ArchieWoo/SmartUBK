namespace SmartUBK
{
    public partial class App : Application
    {
        private readonly Services.IInitializationService _initService;

        public App(Services.IInitializationService initService)
        {
            InitializeComponent();
            _initService = initService;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var appShell = new AppShell();
            
            // Check if initialization is needed
            if (!_initService.HasLocalData())
            {
                // Navigate to startup page
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Task.Delay(500); // Wait for shell to load
                    await appShell.GoToAsync("StartupPage"); // Remove "//"
                });
            }
            
            return new Window(appShell);
        }
    }
}