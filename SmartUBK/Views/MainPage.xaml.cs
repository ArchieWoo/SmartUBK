using Microsoft.Maui.Controls;
using SmartUBK.ViewModels;

namespace SmartUBK
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainViewModel vm)
        {
            System.Diagnostics.Debug.WriteLine("[MainPage] Constructor called");
            BindingContext = vm;
            InitializeComponent();

            System.Diagnostics.Debug.WriteLine($"[MainPage] ViewModel type: {vm?.GetType().Name}");
            System.Diagnostics.Debug.WriteLine($"[MainPage] AbbrevTextChangedCommand is null: {vm?.AbbrevTextChangedCommand == null}");


            System.Diagnostics.Debug.WriteLine($"[MainPage] BindingContext set to: {BindingContext?.GetType().Name}");

            // Ensure route for edit page
            Routing.RegisterRoute("UBKEditPage", typeof(Pages.UBKEditPage));

            ResultsView.SelectionChanged += ResultsView_SelectionChanged;
        }

        private async void ResultsView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var item = e.CurrentSelection.FirstOrDefault() as Models.UBKItemModel;
            if (item == null) return;

            // For now just navigate to edit page (ViewModel will create a blank item).
            await Shell.Current.GoToAsync("UBKEditPage");
        }
    }
}
