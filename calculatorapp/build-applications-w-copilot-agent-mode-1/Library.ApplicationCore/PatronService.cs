using System.Collections.Generic;

namespace Library.ApplicationCore
{
    public class PatronService : IPatronService
    {
        private readonly IPatronRepository _patronRepository;

        public PatronService(IPatronRepository patronRepository)
        {
            _patronRepository = patronRepository;
        }

        public void AddPatron(Patron patron)
        {
            _patronRepository.Add(patron);
        }

        public void RemovePatron(int patronId)
        {
            _patronRepository.Remove(patronId);
        }

        public Patron GetPatron(int patronId)
        {
            return _patronRepository.GetById(patronId);
        }

        public IEnumerable<Patron> GetAllPatrons()
        {
            return _patronRepository.GetAll();
        }
    }
}