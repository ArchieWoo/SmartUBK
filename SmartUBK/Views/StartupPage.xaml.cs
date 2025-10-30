namespace SmartUBK.Pages
{
    public partial class StartupPage : ContentPage
    {
        public StartupPage(ViewModels.StartupViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
