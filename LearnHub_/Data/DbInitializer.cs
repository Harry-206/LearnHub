using LearnHub.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LearnHub.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        db.Database.EnsureCreated();
        EnsureEmailVerificationColumns(db);

        var hasher = new PasswordHasher<User>();

        if (!db.Users.Any())
        {
            var admin = new User
            {
                FirstName = "LearnHub",
                LastName = "Admin",
                Email = "admin@learnhub.test",
                Role = "Admin",
                IsEmailConfirmed = true
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");

            var learner = new User
            {
                FirstName = "Demo",
                LastName = "Learner",
                Email = "learner@learnhub.test",
                Role = "Learner",
                GradeLevel = "High School",
                IsEmailConfirmed = true
            };
            learner.PasswordHash = hasher.HashPassword(learner, "Learner@123");

            db.Users.AddRange(admin, learner);
            db.SaveChanges();
        }

        ConfirmSeedTestAccounts(db);

        if (db.Subjects.Any())
        {
            return;
        }

        var english = new Subject { SubjectName = "English" };
        var mathematics = new Subject { SubjectName = "Mathematics" };
        db.Subjects.AddRange(english, mathematics);
        db.SaveChanges();

        var lessons = new[]
        {
            new Lesson { SubjectID = english.SubjectID, ChapterNumber = 1, Title = "Advanced Grammar and Sentence Functions", ContentText = "Learn how words, phrases, and clauses function in sentences, including conjunctions, adverbial phrases, relative clauses, and gerunds." },
            new Lesson { SubjectID = english.SubjectID, ChapterNumber = 2, Title = "Academic Vocabulary and Context Clues", ContentText = "Build academic vocabulary by learning word meanings, synonyms, antonyms, context clues, and accurate word usage." },
            new Lesson { SubjectID = english.SubjectID, ChapterNumber = 3, Title = "Reading Comprehension and Main Ideas", ContentText = "Practise identifying main ideas, supporting details, author's purpose, summaries, and reading strategies." },
            new Lesson { SubjectID = mathematics.SubjectID, ChapterNumber = 1, Title = "Algebraic Expressions and Equations", ContentText = "Study variables, expressions, simplifying like terms, expanding brackets, factorising, and solving linear equations." },
            new Lesson { SubjectID = mathematics.SubjectID, ChapterNumber = 2, Title = "Geometry and Angle Relationships", ContentText = "Learn about angle rules, triangles, parallel lines, perimeter, area, and relationships between geometric figures." },
            new Lesson { SubjectID = mathematics.SubjectID, ChapterNumber = 3, Title = "Number Systems and Operations", ContentText = "Practise prime numbers, composite numbers, integers, factors, multiples, HCF, LCM, powers, and operations." }
        };
        db.Lessons.AddRange(lessons);
        db.SaveChanges();

        foreach (var lesson in lessons)
        {
            db.Quizzes.Add(new Quiz { LessonID = lesson.LessonID, QuizTitle = $"{lesson.Title} Quiz" });
        }
        db.SaveChanges();

        foreach (var quiz in db.Quizzes.Include(q => q.Lesson).ToList())
        {
            db.Questions.AddRange(
                new Question { QuizID = quiz.QuizID, QuestionText = $"Which topic is this quiz about?", OptionA = quiz.Lesson!.Title, OptionB = "Unrelated science topic", OptionC = "School timetable", OptionD = "Website design", CorrectAnswer = "A" },
                new Question { QuizID = quiz.QuizID, QuestionText = "What should you do before submitting a quiz?", OptionA = "Answer every question", OptionB = "Leave all answers blank", OptionC = "Close the browser", OptionD = "Ignore the lesson", CorrectAnswer = "A" },
                new Question { QuizID = quiz.QuizID, QuestionText = "What does LearnHub use quiz results for?", OptionA = "Tracking learning progress", OptionB = "Changing your email", OptionC = "Deleting subjects", OptionD = "Skipping login", CorrectAnswer = "A" }
            );
        }
        db.SaveChanges();
    }

    private static void ConfirmSeedTestAccounts(AppDbContext db)
    {
        var testEmails = new[] { "admin@learnhub.test", "learner@learnhub.test" };
        var testUsers = db.Users.Where(user => testEmails.Contains(user.Email)).ToList();

        foreach (var user in testUsers)
        {
            user.IsEmailConfirmed = true;
            user.EmailVerificationCode = null;
            user.EmailVerificationExpiry = null;
        }

        if (testUsers.Count > 0)
        {
            db.SaveChanges();
        }
    }

    private static void EnsureEmailVerificationColumns(AppDbContext db)
    {
        db.Database.ExecuteSqlRaw("""
IF COL_LENGTH('Users', 'IsEmailConfirmed') IS NULL
BEGIN
    ALTER TABLE Users ADD IsEmailConfirmed bit NOT NULL CONSTRAINT DF_Users_IsEmailConfirmed DEFAULT 0
END
""");

        db.Database.ExecuteSqlRaw("""
IF COL_LENGTH('Users', 'EmailVerificationCode') IS NULL
BEGIN
    ALTER TABLE Users ADD EmailVerificationCode varchar(10) NULL
END
""");

        db.Database.ExecuteSqlRaw("""
IF COL_LENGTH('Users', 'EmailVerificationExpiry') IS NULL
BEGIN
    ALTER TABLE Users ADD EmailVerificationExpiry datetime NULL
END
""");
    }
}
