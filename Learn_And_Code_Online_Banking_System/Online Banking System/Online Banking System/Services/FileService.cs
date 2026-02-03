using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Online_Banking_System.Services
{
    public class FileService<T>
    {
        private readonly string _filePath;

        public FileService(string fileName)
        {
            _filePath = fileName;
        }

        public void SaveData(List<T> data)
        {
            string cleanPath = _filePath.Replace("Data/", ""); 
            string projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Data"));
            string fullPath = Path.Combine(projectRoot, cleanPath);

            try 
            {
                if (!Directory.Exists(projectRoot))
                {
                    Directory.CreateDirectory(projectRoot);
                }
            }
            catch { }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(fullPath, json);
        }

        public List<T> LoadData()
        {
            string cleanPath = _filePath.Replace("Data/", "");
            string projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Data"));
            string fullPath = Path.Combine(projectRoot, cleanPath);

            if (!File.Exists(fullPath)) return new List<T>();
            string json = File.ReadAllText(fullPath);
            return Deserialize(json);
        }

        private List<T> Deserialize(string json)
        {
             return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
    }
}
