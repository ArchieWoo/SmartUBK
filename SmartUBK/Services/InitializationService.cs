using SmartUBK.Interfaces;

namespace SmartUBK.Services
{
    public class InitializationService : IInitializationService
    {
        private readonly IGitService _gitService;
        private readonly ICsvService _csvService;
        private readonly IJsonService _jsonService;
        private readonly IConfigService _configService;
        private readonly string _dataFilePath;

        public InitializationService(
            IGitService gitService,
            ICsvService csvService,
            IJsonService jsonService,
            IConfigService configService)
        {
            _gitService = gitService;
            _csvService = csvService;
            _jsonService = jsonService;
            _configService = configService;

            var appDataFolder = FileSystem.AppDataDirectory;
            _dataFilePath = Path.Combine(appDataFolder, "ubkdata.json");
        }

        public bool HasLocalData()
        {
            return File.Exists(_dataFilePath);
        }

        public async Task<(bool success, string message)> InitializeFromGiteeAsync(string? token = null)
        {
            try
            {
                // Use provided token or saved token
                var giteeToken = token ?? _configService.GiteeToken ?? string.Empty;

                // Save token if provided
                if (!string.IsNullOrEmpty(token))
                {
                    _configService.GiteeToken = token;
                }

                // Fetch CSV from Gitee
                var files = await _gitService.FetchFilesFromGiteeAsync(
                    _configService.GiteeOwner,
                    _configService.GiteeRepo,
                    _configService.GiteeBranch,
                    new[] { _configService.CsvFileName },
                    giteeToken);

                if (!files.ContainsKey(_configService.CsvFileName))
                {
                    return (false, "无法从仓库获取数据文件。请检查网络连接或Token权限。");
                }

                var csvContent = files[_configService.CsvFileName];

                // Parse CSV
                var items = _csvService.ParseCsv(csvContent);
                var itemList = items.ToList();

                if (itemList.Count == 0)
                {
                    return (false, "CSV文件解析成功，但没有找到数据记录。");
                }

                // Save to JSON
                _jsonService.SaveToJson(_dataFilePath, itemList);

                return (true, $"数据初始化成功！共加载 {itemList.Count} 条记录。");
            }
            catch (Exception ex)
            {
                return (false, $"初始化失败: {ex.Message}");
            }
        }
    }
}
