using Lab2.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace Lab2.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<GameLevel> GameLevels { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<ApplicationUser> User { get; set; }
        public DbSet<LevelResult> LevelResults { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<GameLevel>().HasData(
                new GameLevel { LevelId = 1, title = "Cap do 1" },
                new GameLevel { LevelId = 2, title = "Cap do 2" },
                new GameLevel { LevelId = 3, title = "Cap do 3" }
            );
            modelBuilder.Entity<Region>().HasData(
                new Region { RegionId = 1, Name = "Dong bang song hong" },
                new Region { RegionId = 2, Name = "Dong bang song cuu long" }
            );
            modelBuilder.Entity<Question>().HasData(
                new Question 
                {
                    QuestionId = 1, 
                    ContentQuestion = "Cau hoi 1",
                    Answer = "Dap an 1",
                    Option1 = "Dap an 1",
                    Option2 = "Dap an 2",
                    Option3 = "Dap an 3",
                    Option4 = "Dap an 4",
                    LevelId = 1
                },
                new Question
                {
                    QuestionId = 2,
                    ContentQuestion = "Cau hoi 2",
                    Answer = "Dap an 1",
                    Option1 = "Dap an 1",
                    Option2 = "Dap an 2",
                    Option3 = "Dap an 3",
                    Option4 = "Dap an 4",
                    LevelId = 1
                }
            );
        }
    }
}
