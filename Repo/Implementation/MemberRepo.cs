using Club.Models;
using Club.Repo.Interfaces;

namespace Club.Repo.Implementation
{
    public class MemberRepo : IMember
    {
        private readonly My_AppContext _c;
        public MemberRepo(My_AppContext c)
        {
            _c = c;
        }
        public List<Member> GetAllMembers()
        {
            return _c.Members.ToList();
        }
        
        public Member GetById(int id)
        {
            return _c.Members.Find(id);
        }
        public void AddMember(Member member)
        {
            _c.Members.Add(member);
            _c.SaveChanges();
        }
        public void UpdateMember(Member member)
        {
            _c.Members.Update(member);
            _c.SaveChanges();
        }
        public void DeleteMember(int id)
        {
            var member = _c.Members.Find(id);
            if (member != null)
            {
                _c.Members.Remove(member);
                _c.SaveChanges();
            }
        }
    }
}
