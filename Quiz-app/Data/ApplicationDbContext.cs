using Microsoft.EntityFrameworkCore;
using Quiz_app.Models.Entities;

namespace Quiz_app.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Question> Questions { get; set; }
        public DbSet<Option> Options { get; set; }
    }
}
