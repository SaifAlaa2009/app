using Club.Models;
using Club.Repo.Interfaces;

namespace Club.Repo.Implementation
{
    public class ActivityRepo : IActivity
    {
        private readonly My_AppContext _c;
        public ActivityRepo(My_AppContext c)
        {
            _c = c;
        }
        public List<Activityy> GetAllActivities()
        {
            return _c.Activities.ToList();
        }

        public Activityy GetById(int id)
        {
            return _c.Activities.Find(id);
        }
        public List<Activityy> GetByName(string name)
        {
            return _c.Activities
                .Where(a => a.Name.Contains(name))
                .ToList();
        }
        public void AddActivity(Activityy activity)
        {
            _c.Activities.Add(activity);
            _c.SaveChanges();
        }
        public void UpdateActivity(Activityy activity)
        {
            _c.Activities.Update(activity);
            _c.SaveChanges();
        }
        public void DeleteActivity(int id)
        {
            var activity = _c.Activities.Find(id);
            if (activity != null)
            {
                _c.Activities.Remove(activity);
                _c.SaveChanges();
            }
        }
    }
}
