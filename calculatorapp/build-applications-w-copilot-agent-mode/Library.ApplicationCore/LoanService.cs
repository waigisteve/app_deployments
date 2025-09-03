using Library.Infrastructure.Data;

namespace Library.ApplicationCore
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;

        public LoanService(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public void CreateLoan(Loan loan)
        {
            _loanRepository.Add(loan);
        }

        public Loan GetLoan(int loanId)
        {
            return _loanRepository.GetById(loanId);
        }

        public IEnumerable<Loan> GetAllLoans()
        {
            return _loanRepository.GetAll();
        }

        public void UpdateLoan(Loan loan)
        {
            _loanRepository.Update(loan);
        }

        public void DeleteLoan(int loanId)
        {
            _loanRepository.Delete(loanId);
        }
    }
}