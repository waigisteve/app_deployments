namespace Library.ApplicationCore
{
    public interface ILoanRepository
    {
        Loan GetLoanById(int id);
        IEnumerable<Loan> GetAllLoans();
        void AddLoan(Loan loan);
        void UpdateLoan(Loan loan);
        void DeleteLoan(int id);
    }
}