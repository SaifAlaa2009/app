using System.ComponentModel.DataAnnotations.Schema;

namespace Club.Models
{
    public class Registration
    {
        public int RegistrationId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public Member Member { get; set; }
        [ForeignKey("MemberId")]
        public int MemberId { get; set; }

        public Activityy Activity { get; set; }
        [ForeignKey("ActivityId")]
        public int ActivityId { get; set; }

    }
}
