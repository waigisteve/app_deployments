using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace Library.Infrastructure.Data
{
    public class JsonPatronRepository : IPatronRepository
    {
        private readonly string _filePath;

        public JsonPatronRepository(string filePath)
        {
            _filePath = filePath;
        }

        public IEnumerable<Patron> GetAllPatrons()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Patron>();
            }

            var jsonData = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<Patron>>(jsonData) ?? new List<Patron>();
        }

        public Patron GetPatronById(int id)
        {
            var patrons = GetAllPatrons();
            return patrons.FirstOrDefault(p => p.Id == id);
        }

        public void AddPatron(Patron patron)
        {
            var patrons = GetAllPatrons().ToList();
            patrons.Add(patron);
            SavePatrons(patrons);
        }

        public void UpdatePatron(Patron patron)
        {
            var patrons = GetAllPatrons().ToList();
            var existingPatron = patrons.FirstOrDefault(p => p.Id == patron.Id);
            if (existingPatron != null)
            {
                existingPatron.Name = patron.Name;
                SavePatrons(patrons);
            }
        }

        public void DeletePatron(int id)
        {
            var patrons = GetAllPatrons().ToList();
            var patronToRemove = patrons.FirstOrDefault(p => p.Id == id);
            if (patronToRemove != null)
            {
                patrons.Remove(patronToRemove);
                SavePatrons(patrons);
            }
        }

        private void SavePatrons(IEnumerable<Patron> patrons)
        {
            var jsonData = JsonConvert.SerializeObject(patrons, Formatting.Indented);
            File.WriteAllText(_filePath, jsonData);
        }
    }
}