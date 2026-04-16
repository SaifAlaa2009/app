using Club.Models;

namespace Club.Repo.Interfaces
{
    public interface IMember
    {
        List<Member> GetAllMembers();
        Member GetById(int id);
        void AddMember(Member member);
        void UpdateMember(Member member);
        void DeleteMember(int id);
    }
}
