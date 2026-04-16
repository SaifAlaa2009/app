using Club.Models;

namespace Club.View_Model
{
    public class RegistrationVM
    {
        public int Id { get; set; }
        public DateTime RegistrationDate { get; set; }
        public int MemberId { get; set; }
        public int ActivityId { get; set; }
        public List<Member> Members { get; set; } = new List<Member>();
        public List<Activityy> Activities { get; set; } = new List<Activityy>();
    }
}
