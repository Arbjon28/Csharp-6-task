using Microsoft.EntityFrameworkCore;
using SixthTask.Entities;

namespace SixthTask.Data
{
    public class UserDBContext(DbContextOptions<UserDBContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
    }
}

