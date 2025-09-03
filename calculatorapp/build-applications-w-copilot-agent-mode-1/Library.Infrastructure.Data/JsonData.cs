using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Library.Infrastructure.Data
{
    public class JsonData
    {
        private readonly string _patronFilePath;
        private readonly string _loanFilePath;

        public JsonData(string patronFilePath, string loanFilePath)
        {
            _patronFilePath = patronFilePath;
            _loanFilePath = loanFilePath;
        }

        public List<Patron> LoadPatrons()
        {
            if (!File.Exists(_patronFilePath))
            {
                return new List<Patron>();
            }

            var json = File.ReadAllText(_patronFilePath);
            return JsonConvert.DeserializeObject<List<Patron>>(json) ?? new List<Patron>();
        }

        public void SavePatrons(List<Patron> patrons)
        {
            var json = JsonConvert.SerializeObject(patrons, Formatting.Indented);
            File.WriteAllText(_patronFilePath, json);
        }

        public List<Loan> LoadLoans()
        {
            if (!File.Exists(_loanFilePath))
            {
                return new List<Loan>();
            }

            var json = File.ReadAllText(_loanFilePath);
            return JsonConvert.DeserializeObject<List<Loan>>(json) ?? new List<Loan>();
        }

        public void SaveLoans(List<Loan> loans)
        {
            var json = JsonConvert.SerializeObject(loans, Formatting.Indented);
            File.WriteAllText(_loanFilePath, json);
        }
    }
}