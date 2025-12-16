using Microsoft.EntityFrameworkCore;
using PublicSurvey.Domain.Entities;

namespace PublicSurvey.Data;

public class AppDbContext : DbContext
{
    public DbSet<Survey> Surveys => Set<Survey>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Option> Options => Set<Option>();
    public DbSet<Answer> Answers => Set<Answer>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Survey>()
            .HasMany(s => s.Questions)
            .WithOne(q => q.Survey!)
            .HasForeignKey(q => q.SurveyId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Question>()
            .HasMany(q => q.Options)
            .WithOne(o => o.Question!)
            .HasForeignKey(o => o.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Answer>().HasIndex(a => a.SurveyId);
        modelBuilder.Entity<Answer>().HasIndex(a => a.QuestionId);
        modelBuilder.Entity<Answer>().HasIndex(a => a.OptionId);
    }
}
