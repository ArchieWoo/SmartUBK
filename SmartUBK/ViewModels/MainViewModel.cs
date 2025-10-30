using FuzzySharp;
using SmartUBK.Interfaces;
using SmartUBK.Models;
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
        private bool _isUpdatingQuery = false;

        public MainViewModel(IDataService dataService, ICsvService csvService)
        {
            _dataService = dataService;
            _csvService = csvService;

            Items = new ObservableCollection<UBKItemModel>();
            SearchResults = new ObservableCollection<UBKItemModel>();

            // Initialize with all items and set row colors
            LoadDataFromService();

            // Text changed commands for real-time search
            AbbrevTextChangedCommand = new Command<string>(OnAbbrevTextChanged);
            EnglishTextChangedCommand = new Command<string>(OnEnglishTextChanged);
            GermanTextChangedCommand = new Command<string>(OnGermanTextChanged);

            // Focus commands are no longer needed since we clear in TextChanged
            AbbrevFocusedCommand = new Command(() => { });
            EnglishFocusedCommand = new Command(() => { });
            GermanFocusedCommand = new Command(() => { });

            BrowseAllCommand = new Command(OnBrowseAll);
            AddCommand = new Command(OnAdd);
        }

        /// <summary>
        /// Load or reload data from DataService
        /// </summary>
        public void LoadDataFromService()
        {
            System.Diagnostics.Debug.WriteLine("[MainViewModel] Loading data from DataService...");

            Items.Clear();
            var allItems = _dataService.GetAll();
            foreach (var item in allItems)
            {
                Items.Add(item);
            }

            System.Diagnostics.Debug.WriteLine($"[MainViewModel] Loaded {Items.Count} items");

            // Refresh display
            RefreshAll();
        }

        public ObservableCollection<UBKItemModel> Items { get; }
        public ObservableCollection<UBKItemModel> SearchResults { get; }

        private string _abbrevQuery = string.Empty;
        public string AbbrevQuery
        {
            get => _abbrevQuery;
            set
            {
                if (_abbrevQuery != value)
                {
                    _abbrevQuery = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _englishQuery = string.Empty;
        public string EnglishQuery
        {
            get => _englishQuery;
            set
            {
                if (_englishQuery != value)
                {
                    _englishQuery = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _germanQuery = string.Empty;
        public string GermanQuery
        {
            get => _germanQuery;
            set
            {
                if (_germanQuery != value)
                {
                    _germanQuery = value;
                    OnPropertyChanged();
                }
            }
        }

        // Commands for text changed events
        public ICommand AbbrevTextChangedCommand { get; }
        public ICommand EnglishTextChangedCommand { get; }
        public ICommand GermanTextChangedCommand { get; }

        // Commands for focus events (kept for compatibility but not used)
        public ICommand AbbrevFocusedCommand { get; }
        public ICommand EnglishFocusedCommand { get; }
        public ICommand GermanFocusedCommand { get; }

        public ICommand BrowseAllCommand { get; }
        public ICommand AddCommand { get; }

        // Text changed handlers - real-time search with auto-clear other boxes
        private void OnAbbrevTextChanged(string? text)
        {
            if (_isUpdatingQuery) return;

            System.Diagnostics.Debug.WriteLine($"[Abbrev Search] Text: '{text}'");

            // Clear other search boxes
            _isUpdatingQuery = true;
            EnglishQuery = string.Empty;
            GermanQuery = string.Empty;
            _isUpdatingQuery = false;

            // Perform search
            _ = Task.Run(() => OnSearchAbbreviationAsync(text));
        }

        private void OnEnglishTextChanged(string? text)
        {
            if (_isUpdatingQuery) return;

            System.Diagnostics.Debug.WriteLine($"[English Search] Text: '{text}'");

            // Clear other search boxes
            _isUpdatingQuery = true;
            AbbrevQuery = string.Empty;
            GermanQuery = string.Empty;
            _isUpdatingQuery = false;

            // Perform search
            _ = Task.Run(() => OnSearchEnglishAsync(text));
        }

        private void OnGermanTextChanged(string? text)
        {
            if (_isUpdatingQuery) return;

            System.Diagnostics.Debug.WriteLine($"[German Search] Text: '{text}'");

            // Clear other search boxes
            _isUpdatingQuery = true;
            AbbrevQuery = string.Empty;
            EnglishQuery = string.Empty;
            _isUpdatingQuery = false;

            // Perform search
            _ = Task.Run(() => OnSearchGermanAsync(text));
        }

        private void OnBrowseAll()
        {
            _isUpdatingQuery = true;
            AbbrevQuery = string.Empty;
            EnglishQuery = string.Empty;
            GermanQuery = string.Empty;
            _isUpdatingQuery = false;
            RefreshAll();
        }

        private async void OnAdd()
        {
            await Shell.Current.GoToAsync("UBKEditPage");
        }

        private async Task OnSearchAbbreviationAsync(string? q)
        {
            System.Diagnostics.Debug.WriteLine($"[Abbrev Search Async] Query: '{q}'");
            await ApplyFuzzyFilterAsync(Field.Abbreviation, q ?? string.Empty);
        }

        private async Task OnSearchEnglishAsync(string? q)
        {
            System.Diagnostics.Debug.WriteLine($"[English Search Async] Query: '{q}'");
            await ApplyFuzzyFilterAsync(Field.English, q ?? string.Empty);
        }

        private async Task OnSearchGermanAsync(string? q)
        {
            System.Diagnostics.Debug.WriteLine($"[German Search Async] Query: '{q}'");
            await ApplyFuzzyFilterAsync(Field.German, q ?? string.Empty);
        }

        private enum Field { Abbreviation, English, German }

        private async Task ApplyFuzzyFilterAsync(Field field, string query)
        {
            System.Diagnostics.Debug.WriteLine($"[Fuzzy Filter] Field: {field}, Query: '{query}', Items count: {Items.Count}");

            if (string.IsNullOrWhiteSpace(query))
            {
                System.Diagnostics.Debug.WriteLine("[Fuzzy Filter] Empty query, showing all results");
                await MainThread.InvokeOnMainThreadAsync(() => RefreshAll());
                return;
            }

            var list = new List<UBKItemModel>();

            foreach (var item in Items)
            {
                string target = field == Field.Abbreviation ? item.AbbreviationName ?? string.Empty :
             field == Field.English ? item.LongNameEnglish ?? string.Empty :
            item.LongNameGerman ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(target))
                {
                    item.Score = Fuzz.Ratio(query.ToLowerInvariant(), target.ToLowerInvariant());
                    list.Add(item);
                }
            }

            var top = list.OrderByDescending(x => x.Score).Take(50).Where(x => x.Score > 40).ToList();

            System.Diagnostics.Debug.WriteLine($"[Fuzzy Filter] Found {top.Count} results with score > 40");

            // Update UI on main thread
            await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        SearchResults.Clear();
                        int index = 0;
                        foreach (var it in top)
                        {
                            it.IsEvenRow = (index % 2 == 0);
                            SearchResults.Add(it);
                            index++;
                        }
                        System.Diagnostics.Debug.WriteLine($"[Fuzzy Filter] Updated UI with {SearchResults.Count} results");
                    });
        }

        private void RefreshAll()
        {
            System.Diagnostics.Debug.WriteLine($"[Refresh All] Showing all {Items.Count} items");
            SearchResults.Clear();
            int index = 0;
            foreach (var i in Items)
            {
                i.IsEvenRow = (index % 2 == 0);
                SearchResults.Add(i);
                index++;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
                    => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
