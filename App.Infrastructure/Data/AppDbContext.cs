using App.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<ExamSession> ExamSessions => Set<ExamSession>();
    public DbSet<QuestionAttempt> QuestionAttempts => Set<QuestionAttempt>();
    public DbSet<AppSettings> AppSettings => Set<AppSettings>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Question>()
            .HasIndex(q => q.Topic);

        modelBuilder.Entity<Question>()
            .HasIndex(q => q.Difficulty);

        modelBuilder.Entity<Question>()
            .HasIndex(q => q.QuestionText);

        modelBuilder.Entity<QuestionAttempt>()
            .HasIndex(q => new { q.UserId, q.QuestionId });

        base.OnModelCreating(modelBuilder);
    }
}
