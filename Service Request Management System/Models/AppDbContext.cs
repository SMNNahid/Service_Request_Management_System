using System.Collections.Generic;
using System.Data.Entity;

namespace ComplaintMVC.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("ComplaintDb") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
    }
}
