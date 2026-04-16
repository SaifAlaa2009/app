using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Club.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }
        [Required]

        public string Name { get; set; }
        [Required]
        [StringLength(11)]
        public string Phone { get; set; }
        public List<Registration> Registrations { get; set; } = new List<Registration>();

    }
}
