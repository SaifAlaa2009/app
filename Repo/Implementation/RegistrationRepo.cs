using Club.Models;
using Club.Repo.Interfaces;
using Club.View_Model;
using Microsoft.EntityFrameworkCore;

namespace Club.Repo.Implementation
{
    public class RegistrationRepo : IRegistration
    {
        private readonly My_AppContext _c;
        public RegistrationRepo(My_AppContext c)
        {
            _c = c;
        }
        public List<Registration> GetAllRegistrations()
        {
            return _c.Registrations
                .Include(x => x.Member)
                .Include(x => x.Activity)
                .ToList();
        }
        public Registration GetById(int id)
        {
            return _c.Registrations
                .Include(x => x.Member)
                .Include(x => x.Activity)
                .FirstOrDefault(r => r.RegistrationId == id);
        }
        public void AddRegistration(Registration registration)
        {
            _c.Registrations.Add(registration);
            _c.SaveChanges();
        }
        public void UpdateRegistration(RegistrationVM vm)
        {
            var res = _c.Registrations.Find(vm.Id);
            if (res != null)
            {
                res.RegistrationDate = vm.RegistrationDate;
                res.MemberId = vm.MemberId;
                res.ActivityId = vm.ActivityId;
                res.RegistrationId = vm.Id;
                _c.SaveChanges();
            }
        }
        public void DeleteRegistration(int id)
        {
            var registration = _c.Registrations.Find(id);
            if (registration != null)
            {
                _c.Registrations.Remove(registration);
                _c.SaveChanges();
            }
        }
    }
}
