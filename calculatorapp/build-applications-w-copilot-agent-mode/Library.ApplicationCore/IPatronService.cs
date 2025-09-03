namespace Library.ApplicationCore
{
    public interface IPatronService
    {
        void AddPatron(Patron patron);
        Patron GetPatronById(int id);
        IEnumerable<Patron> GetAllPatrons();
        void UpdatePatron(Patron patron);
        void DeletePatron(int id);
    }
}