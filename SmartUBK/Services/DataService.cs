using SmartUBK.Models;
using System.Text.Json;
using System.Text;
using System.Text.RegularExpressions;
using SmartUBK.Interfaces;

namespace SmartUBK.Services
{
    public class DataService : IDataService
    {
        private readonly string _dataFilePath;
        private readonly List<UBKItemModel> _items = new();
        private readonly IJsonService _jsonService;

        public bool HasData { get; private set; }
        public string StatusMessage { get; private set; } = string.Empty;

        public DataService(IJsonService jsonService)
        {
            _jsonService = jsonService;

            var appDataFolder = FileSystem.AppDataDirectory;
            _dataFilePath = Path.Combine(appDataFolder, "ubkdata.json");

            LoadData();
        }

        private void LoadData()
        {
            if (File.Exists(_dataFilePath))
            {
                LoadFromJsonFile(_dataFilePath);
                HasData = _items.Count > 0;
                StatusMessage = HasData ? $"已加载 {_items.Count} 条记录。" : "数据文件为空。";
            }
            else
            {
                HasData = false;
                StatusMessage = "未找到本地数据，需要进行初始化。";
            }
        }

        public void ReloadData()
        {
            LoadData();
        }

        private void LoadFromJsonFile(string path)
        {
            try
            {
                var list = _jsonService.LoadFromJson(path);
                _items.Clear();
                _items.AddRange(list);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load JSON: {ex.Message}");
            }
        }

        private void SaveToAppData()
        {
            try
            {
                _jsonService.SaveToJson(_dataFilePath, _items);
                HasData = _items.Count > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save JSON to app data: {ex.Message}");
            }
        }

        public IEnumerable<UBKItemModel> GetAll() => _items;

        public void SaveAll(IEnumerable<UBKItemModel> items)
        {
            _items.Clear();
            _items.AddRange(items);
            SaveToAppData();
        }

        public void Add(UBKItemModel item)
        {
            _items.Add(item);
            SaveToAppData();
        }

        public void Remove(UBKItemModel item)
        {
            _items.Remove(item);
            SaveToAppData();
        }
    }
}
