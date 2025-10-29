using System.Collections.Generic;
using SmartUBK.Models;

namespace SmartUBK.Services
{
    public interface IJsonService
    {
        void SaveToJson(string filePath, IEnumerable<UBKItemModel> items);
        IEnumerable<UBKItemModel> LoadFromJson(string filePath);
    }
}