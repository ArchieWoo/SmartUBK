using FuzzySharp;
using SmartUBK.Models;
using SmartUBK.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace SmartUBK.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IDataService _dataService;
        private readonly ICsvService _csvService;

        public MainViewModel(IDataService dataService, ICsvService csvService)
        {
            _dataService = dataService;
            _csvService = csvService;

            Items = new ObservableCollection<UBKItemModel>(_dataService.GetAll());
            SearchResults = new ObservableCollection<UBKItemModel>(Items);

            SearchAbbreviationCommand = new Command<object>(p => _ = Task.Run(() => OnSearchAbbreviationAsync(p?.ToString())));
            SearchEnglishCommand = new Command<object>(p => _ = Task.Run(() => OnSearchEnglishAsync(p?.ToString())));
            SearchGermanCommand = new Command<object>(p => _ = Task.Run(() => OnSearchGermanAsync(p?.ToString())));

            BrowseAllCommand = new Command(OnBrowseAll);
            AddCommand = new Command(OnAdd);
        }

        public ObservableCollection<UBKItemModel> Items { get; }
        public ObservableCollection<UBKItemModel> SearchResults { get; }

        private string _abbrevQuery = string.Empty;
        public string AbbrevQuery
        {
            get => _abbrevQuery;
            set { _abbrevQuery = value; OnPropertyChanged(); }
        }

        private string _englishQuery = string.Empty;
        public string EnglishQuery
        {
            get => _englishQuery;
            set { _englishQuery = value; OnPropertyChanged(); }
        }

        private string _germanQuery = string.Empty;
        public string GermanQuery
        {
            get => _germanQuery;
            set { _germanQuery = value; OnPropertyChanged(); }
        }

        public ICommand SearchAbbreviationCommand { get; }
        public ICommand SearchEnglishCommand { get; }
        public ICommand SearchGermanCommand { get; }

        public ICommand BrowseAllCommand { get; }
        public ICommand AddCommand { get; }

        private void OnSearchAbbreviation(string? q)
        {
            AbbrevQuery = q ?? string.Empty;
            ApplyFilter();
        }

        private void OnSearchEnglish(string? q)
        {
            EnglishQuery = q ?? string.Empty;
            ApplyFilter();
        }

        private void OnSearchGerman(string? q)
        {
            GermanQuery = q ?? string.Empty;
            ApplyFilter();
        }

        private void OnBrowseAll()
        {
            AbbrevQuery = string.Empty;
            EnglishQuery = string.Empty;
            GermanQuery = string.Empty;
            RefreshAll();
        }

        private async void OnAdd()
        {
            await Shell.Current.GoToAsync("UBKEditPage");
        }

        private async Task OnSearchAbbreviationAsync(string? q)
        {
            AbbrevQuery = q ?? string.Empty;
            await ApplyFuzzyFilterAsync(Field.Abbreviation);
        }

        private async Task OnSearchEnglishAsync(string? q)
        {
            EnglishQuery = q ?? string.Empty;
            await ApplyFuzzyFilterAsync(Field.English);
        }

        private async Task OnSearchGermanAsync(string? q)
        {
            GermanQuery = q ?? string.Empty;
            await ApplyFuzzyFilterAsync(Field.German);
        }

        private enum Field { Abbreviation, English, German }

        private async Task ApplyFuzzyFilterAsync(Field field)
        {
            var query = field == Field.Abbreviation ? AbbrevQuery : field == Field.English ? EnglishQuery : GermanQuery;
            if (string.IsNullOrWhiteSpace(query))
            {
                RefreshAll();
                return;
            }

            var list = new List<UBKItemModel>();

            foreach (var item in Items)
            {
                string target = field == Field.Abbreviation ? item.AbbreviationName ?? string.Empty :
                                field == Field.English ? item.LongNameEnglish ?? string.Empty : item.LongNameGerman ?? string.Empty;

                item.Score = Fuzz.Ratio(query.ToLowerInvariant(), target.ToLowerInvariant());
                list.Add(item);
            }

            var top = list.OrderByDescending(x => x.Score).Take(50).Where(x => x.Score > 40).ToList();

            // marshal back to UI
            MainThread.BeginInvokeOnMainThread(() =>
            {
                SearchResults.Clear();
                foreach (var it in top)
                    SearchResults.Add(it);
            });
        }

        private void ApplyFilter()
        {
            _ = Task.Run(async () => await ApplyFuzzyFilterAsync(Field.Abbreviation));
        }

        private void RefreshAll()
        {
            SearchResults.Clear();
            foreach (var i in Items)
                SearchResults.Add(i);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
