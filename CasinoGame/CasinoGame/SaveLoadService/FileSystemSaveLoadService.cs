
namespace CasinoGame.SaveLoadService
{
    public class FileSystemSaveLoadService : ISaveLoadService<string>
    {
        private readonly string _path;

        public FileSystemSaveLoadService(string path)
        {
            _path = path;

            if (!Directory.Exists(_path))
            {
                Directory.CreateDirectory(_path);
            }
        }

        public void SaveData(string data, string identifier)
        {
            if (!Directory.Exists(_path))
            {
                Directory.CreateDirectory(_path);
            }

            string filePath = Path.Combine(_path, $"{identifier}.txt");

            File.WriteAllText(filePath, data);
        }

        public string LoadData(string identifier)
        {
            if (!Directory.Exists(_path))
            {
                Directory.CreateDirectory(_path);
            }

            string filePath = Path.Combine(_path, $"{identifier}.txt");

            if (!File.Exists(filePath))
            {
                return string.Empty;
            }

            return File.ReadAllText(filePath);
        }
    }
}
