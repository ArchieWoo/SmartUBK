using SmartUBK.Interfaces;

namespace SmartUBK
{
    public partial class App : Application
    {
        private readonly IInitializationService _initService;
        private readonly IWindowConfigService _windowConfig;

        public App(IInitializationService initService, IWindowConfigService windowConfig)
        {
            InitializeComponent();
            _initService = initService;
            _windowConfig = windowConfig;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var appShell = new AppShell();
            var window = new Window(appShell);

#if WINDOWS
            // 使用窗口配置服务设置 Windows 平台的窗口大小
            window.Width = _windowConfig.DefaultWidth;
            window.Height = _windowConfig.DefaultHeight;
            window.MinimumWidth = _windowConfig.MinimumWidth;
            window.MinimumHeight = _windowConfig.MinimumHeight;
            
            // 设置最大尺寸（如果配置了）
            if (_windowConfig.MaximumWidth.HasValue)
            {
                window.MaximumWidth = _windowConfig.MaximumWidth.Value;
            }
 
            if (_windowConfig.MaximumHeight.HasValue)
            {
                window.MaximumHeight = _windowConfig.MaximumHeight.Value;
            }
#endif

            // Check if initialization is needed
            if (!_initService.HasLocalData())
            {
                // Navigate to startup page
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Task.Delay(500); // Wait for shell to load
                    await appShell.GoToAsync("StartupPage");
                });
            }
            
            return window;
        }
    }
}