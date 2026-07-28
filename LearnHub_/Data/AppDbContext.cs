using LearnHub.Models;
using Microsoft.EntityFrameworkCore;

namespace LearnHub.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
    public DbSet<Progress> Progress => Set<Progress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.UserID);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.FirstName).HasColumnType("varchar(50)");
            entity.Property(e => e.LastName).HasColumnType("varchar(50)");
            entity.Property(e => e.Email).HasColumnType("varchar(100)");
            entity.Property(e => e.PasswordHash).HasColumnType("varchar(255)");
            entity.Property(e => e.Role).HasColumnType("varchar(20)");
            entity.Property(e => e.PhoneNumber).HasColumnType("varchar(20)");
            entity.Property(e => e.GradeLevel).HasColumnType("varchar(30)");
            entity.Property(e => e.Bio).HasColumnType("varchar(max)");
            entity.Property(e => e.IsEmailConfirmed).HasDefaultValue(false);
            entity.Property(e => e.EmailVerificationCode).HasColumnType("varchar(10)");
            entity.Property(e => e.EmailVerificationExpiry).HasColumnType("datetime");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.ToTable("Subjects");
            entity.HasKey(e => e.SubjectID);
            entity.Property(e => e.SubjectName).HasColumnType("varchar(100)");
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.ToTable("Lessons");
            entity.HasKey(e => e.LessonID);
            entity.Property(e => e.Title).HasColumnType("varchar(150)");
            entity.Property(e => e.ContentText).HasColumnType("varchar(max)");
            entity.Property(e => e.MediaURL).HasColumnType("varchar(255)");
            entity.HasOne(e => e.Subject).WithMany(e => e.Lessons).HasForeignKey(e => e.SubjectID);
        });

        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.ToTable("Quizzes");
            entity.HasKey(e => e.QuizID);
            entity.Property(e => e.QuizTitle).HasColumnType("varchar(150)");
            entity.HasOne(e => e.Lesson).WithMany(e => e.Quizzes).HasForeignKey(e => e.LessonID);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.ToTable("Questions");
            entity.HasKey(e => e.QuestionID);
            entity.Property(e => e.QuestionText).HasColumnType("varchar(max)");
            entity.Property(e => e.OptionA).HasColumnType("varchar(255)");
            entity.Property(e => e.OptionB).HasColumnType("varchar(255)");
            entity.Property(e => e.OptionC).HasColumnType("varchar(255)");
            entity.Property(e => e.OptionD).HasColumnType("varchar(255)");
            entity.Property(e => e.CorrectAnswer).HasColumnType("varchar(10)");
            entity.HasOne(e => e.Quiz).WithMany(e => e.Questions).HasForeignKey(e => e.QuizID);
        });

        modelBuilder.Entity<QuizAttempt>(entity =>
        {
            entity.ToTable("QuizAttempts");
            entity.HasKey(e => e.AttemptID);
            entity.Property(e => e.DateTaken).HasColumnType("datetime");
            entity.HasOne(e => e.User).WithMany(e => e.QuizAttempts).HasForeignKey(e => e.UserID);
            entity.HasOne(e => e.Quiz).WithMany(e => e.QuizAttempts).HasForeignKey(e => e.QuizID);
        });

        modelBuilder.Entity<Progress>(entity =>
        {
            entity.ToTable("Progress");
            entity.HasKey(e => e.ProgressID);
            entity.Property(e => e.LatestAccessedDate).HasColumnType("datetime");
            entity.HasOne(e => e.User).WithMany(e => e.ProgressRecords).HasForeignKey(e => e.UserID);
            entity.HasOne(e => e.Subject).WithMany(e => e.ProgressRecords).HasForeignKey(e => e.SubjectID);
        });
    }
}
