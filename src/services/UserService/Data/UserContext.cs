using Microsoft.EntityFrameworkCore;
using UserService.Models;

namespace UserService.Data
{
    public class UserContext : DbContext
    {
        public UserContext(DbContextOptions<UserContext> options) : base (options)
        { }

        public DbSet<UserModel> Utenti { get; set; }
        //public DbSet<UserModel> UtentiIndirizzi { get; set; }
        //public DbSet<UserModel> UtentiProfilo { get; set; }

    }
}