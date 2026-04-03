using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;
using Tdo.Models;

namespace Tdo.Data
{
    public class AppDbContext:  DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TodoItem> TodoItems { get; set; }



    }
}
