using Club.Models;
using System.Diagnostics;

namespace Club.Repo.Interfaces
{
    public interface IActivity
    {
        List<Activityy> GetAllActivities();
        Activityy GetById(int id);
        List<Activityy> GetByName(string name);
        void AddActivity(Activityy activity);
        void UpdateActivity(Activityy activity);
        void DeleteActivity(int id);
    }
}
