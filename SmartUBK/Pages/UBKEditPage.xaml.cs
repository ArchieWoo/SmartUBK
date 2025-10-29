using SmartUBK.Models;

namespace SmartUBK.Pages
{
    public partial class UBKEditPage : ContentPage
    {
        public UBKEditPage(ViewModels.UBKEditViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}