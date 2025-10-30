using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SmartUBK.Models;
using Microsoft.Maui.Controls;
using SmartUBK.Interfaces;

namespace SmartUBK.ViewModels
{
    public class UBKEditViewModel : INotifyPropertyChanged
    {
        private readonly IDataService _dataService;

        public UBKEditViewModel(IDataService dataService)
        {
            _dataService = dataService;
            SaveCommand = new Command(OnSave);
            Item = new UBKItemModel();
        }

        public UBKItemModel Item { get; set; }

        public ICommand SaveCommand { get; }

        private void OnSave()
        {
            _dataService.Add(Item);
            // navigate back
            Shell.Current.GoToAsync("..");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}