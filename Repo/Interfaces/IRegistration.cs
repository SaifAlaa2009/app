using Club.Models;
using Club.View_Model;

namespace Club.Repo.Interfaces
{
    public interface IRegistration
    {
        List<Registration> GetAllRegistrations();
        Registration GetById(int id);
        void AddRegistration(Registration registration);
        void UpdateRegistration(RegistrationVM vm);
        void DeleteRegistration(int id);
    }
}
