using ContactsApi.Model;
using Microsoft.EntityFrameworkCore;

namespace ContactsApi.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) 
        {
            
        }

        public DbSet<Contact> Contacts { get; set; }    
    }
}
