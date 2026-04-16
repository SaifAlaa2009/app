using Microsoft.EntityFrameworkCore;

namespace Club.Models
{
    public class My_AppContext : DbContext
    {
        public My_AppContext(DbContextOptions<My_AppContext> options) : base(options)
        {
        }
        public DbSet<Member> Members { get; set; }
        public DbSet<Activityy> Activities { get; set; }
        public DbSet<Registration> Registrations { get; set; }

    }
}
