namespace SmartUBK
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            // Register routes
            Routing.RegisterRoute("UBKEditPage", typeof(Pages.UBKEditPage));
            Routing.RegisterRoute("StartupPage", typeof(Pages.StartupPage));
        }
    }
}
