using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SmartUBK.Interfaces;
using SmartUBK.Models;

namespace SmartUBK.Services
{
    public class JsonService : IJsonService
    {
        public IEnumerable<UBKItemModel> LoadFromJson(string filePath)
        {
            if (!File.Exists(filePath))
                return new List<UBKItemModel>();

            var json = File.ReadAllText(filePath);
            var items = JsonSerializer.Deserialize<List<UBKItemModel>>(json);
            return items ?? new List<UBKItemModel>();
        }

        public void SaveToJson(string filePath, IEnumerable<UBKItemModel> items)
        {
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
    }
}