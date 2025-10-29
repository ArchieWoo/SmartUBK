using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SmartUBK.Services;

namespace SmartUBK.ViewModels
{
    public class StartupViewModel : INotifyPropertyChanged
    {
        private readonly IInitializationService _initService;
        private readonly IDataService _dataService;

        public StartupViewModel(
            IInitializationService initService,
            IDataService dataService)
        {
            _initService = initService;
            _dataService = dataService;

            InitializeCommand = new Command(async () => await OnInitializeAsync());
            SkipCommand = new Command(OnSkip);

            CheckInitialStatus();
        }

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        private bool _isInitializing = false;
        public bool IsInitializing
        {
            get => _isInitializing;
            set { _isInitializing = value; OnPropertyChanged(); }
        }

        private bool _needsInitialization = false;
        public bool NeedsInitialization
        {
            get => _needsInitialization;
            set { _needsInitialization = value; OnPropertyChanged(); }
        }

        public ICommand InitializeCommand { get; }
        public ICommand SkipCommand { get; }

        private void CheckInitialStatus()
        {
            if (!_initService.HasLocalData())
            {
                NeedsInitialization = true;
                StatusMessage = "欢迎使用 SmartUBK！\n需要从仓库下载数据进行初始化。";
            }
            else
            {
                NeedsInitialization = false;
                StatusMessage = "数据已准备就绪！";
                NavigateToMainPage();
            }
        }

        private async Task OnInitializeAsync()
        {
            if (IsInitializing)
                return;

            IsInitializing = true;
            StatusMessage = "正在从仓库获取数据...";

            // Token is hardcoded in ConfigService, just pass null
            var (success, message) = await _initService.InitializeFromGiteeAsync(null);

            StatusMessage = message;
            IsInitializing = false;

            if (success)
            {
                // Reload data service
                _dataService.ReloadData();

                // Wait a moment to show success message
                await Task.Delay(1500);

                NavigateToMainPage();
            }
        }

        private void OnSkip()
        {
            NavigateToMainPage();
        }

        private async void NavigateToMainPage()
        {
            await Shell.Current.GoToAsync("//MainPage");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
