namespace Library.ApplicationCore
{
    public interface ILoanService
    {
        void CreateLoan(Loan loan);
        Loan GetLoanById(int loanId);
        IEnumerable<Loan> GetAllLoans();
        void UpdateLoan(Loan loan);
        void DeleteLoan(int loanId);
        IEnumerable<Loan> GetLoansByPatronId(int patronId);
    }
}