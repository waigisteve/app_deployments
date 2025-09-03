using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace Library.Infrastructure.Data
{
    public class JsonLoanRepository : ILoanRepository
    {
        private readonly string _filePath;

        public JsonLoanRepository(string filePath)
        {
            _filePath = filePath;
        }

        public IEnumerable<Loan> GetAllLoans()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Loan>();
            }

            var jsonData = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<Loan>>(jsonData) ?? new List<Loan>();
        }

        public Loan GetLoanById(int id)
        {
            var loans = GetAllLoans();
            return loans.FirstOrDefault(loan => loan.Id == id);
        }

        public void AddLoan(Loan loan)
        {
            var loans = GetAllLoans().ToList();
            loans.Add(loan);
            SaveLoans(loans);
        }

        public void UpdateLoan(Loan loan)
        {
            var loans = GetAllLoans().ToList();
            var existingLoan = loans.FirstOrDefault(l => l.Id == loan.Id);
            if (existingLoan != null)
            {
                loans.Remove(existingLoan);
                loans.Add(loan);
                SaveLoans(loans);
            }
        }

        public void DeleteLoan(int id)
        {
            var loans = GetAllLoans().ToList();
            var loanToRemove = loans.FirstOrDefault(l => l.Id == id);
            if (loanToRemove != null)
            {
                loans.Remove(loanToRemove);
                SaveLoans(loans);
            }
        }

        private void SaveLoans(IEnumerable<Loan> loans)
        {
            var jsonData = JsonConvert.SerializeObject(loans, Formatting.Indented);
            File.WriteAllText(_filePath, jsonData);
        }
    }
}