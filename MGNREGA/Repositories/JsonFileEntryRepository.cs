using System.Text.Json;
using MGNREGA.Models.ViewModel;

namespace MGNREGA.Repositories
{

    
    /// <summary>
    /// Dummy database implementation that persists entries to a static JSON
    /// file (App_Data/entries.json) instead of a real database. Good enough
    /// for prototyping the multi-step form save behaviour.
    /// </summary>
    public class JsonFileEntryRepository : IEntryRepository
    {
        private readonly string _filePath;
        private static readonly object _fileLock = new();
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        public JsonFileEntryRepository(IWebHostEnvironment env)
        {
            var dataDir = Path.Combine(env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(dataDir);
            _filePath = Path.Combine(dataDir, "entries.json");

            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

        public IReadOnlyList<MGNAREGA_Stat> GetAll()
        {
            lock (_fileLock)
            {
                var json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json)) return new List<MGNAREGA_Stat>();
                return JsonSerializer.Deserialize<IReadOnlyList<MGNAREGA_Stat>>(json, _jsonOptions) ?? new List<MGNAREGA_Stat>();
            }
        }

        /*
        public List<ApplicationViewModel> GetByStatus(string status)
        {
            var all = GetAll();
            if (string.IsNullOrWhiteSpace(status) || status.Equals("All", StringComparison.OrdinalIgnoreCase))
                return all;

            return all.Where(e => string.Equals(e.Status, status, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public ApplicationViewModel GetById(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            return GetAll().FirstOrDefault(e => e.Id == id);
        }

        public ApplicationViewModel Save(ApplicationViewModel  entry)
        {
            lock (_fileLock)
            {
                var all = GetAll();

                if (string.IsNullOrWhiteSpace(entry.Id))
                {
                    // CREATE - first step of the wizard
                    entry.Id = Guid.NewGuid().ToString("N");
                    entry.CreatedAt = DateTime.Now;
                    entry.UpdatedAt = DateTime.Now;
                    all.Add(entry);
                }
                else
                {
                    // UPDATE - subsequent steps, merged progressively
                    var index = all.FindIndex(e => e.Id == entry.Id);
                    if (index >= 0)
                    {
                        entry.CreatedAt = all[index].CreatedAt;
                        entry.UpdatedAt = DateTime.Now;
                        all[index] = entry;
                    }
                    else
                    {
                        // Id supplied but not found (e.g. seed data edited) - insert it
                        entry.CreatedAt = DateTime.Now;
                        entry.UpdatedAt = DateTime.Now;
                        all.Add(entry);
                    }
                }

                File.WriteAllText(_filePath, JsonSerializer.Serialize(all, _jsonOptions));
                return entry;
            }
        }

        public bool Delete(string id)
        {
            lock (_fileLock)
            {
                var all = GetAll();
                var removed = all.RemoveAll(e => e.Id == id);
                File.WriteAllText(_filePath, JsonSerializer.Serialize(all, _jsonOptions));
                return removed > 0;
            }
        }
        */
    }

    
}
