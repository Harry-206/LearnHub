LearnHub ASP.NET Core MVC

How to run:
1. Create the SQL Server database by running C:\Users\Dell\Downloads\LearnHub_Database_Setup.sql, or let the app create the schema with EF Core on first startup.
2. Open appsettings.json and update ConnectionStrings:DefaultConnection if your SQL Server instance is not .\SQLEXPRESS.
3. Run dotnet restore.
4. Run dotnet build.
5. Run dotnet run, then open the localhost URL shown in the terminal.

Default connection string:
Server=.\SQLEXPRESS;Database=LearnHub;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;MultipleActiveResultSets=true

Seeded test accounts:
Admin: admin@learnhub.test / Admin@123
Learner: learner@learnhub.test / Learner@123

Main URLs:
- /Account/Register
- /Account/Login
- /Learner/Dashboard
- /Learner/Lessons
- /Learner/Quiz
- /Learner/Progress
- /Admin/Dashboard
- /Admin/ManageUsers
- /Admin/ManageLessons
- /Admin/ManageQuizzes
- /Admin/ManageQuestions

Backend notes:
- Entity Framework Core SQL Server is configured through AppDbContext.
- Cookie authentication stores user ID, email, full name, and role as claims.
- Learner and Admin pages are protected with role-based authorization.
- Quiz scoring is calculated server-side and saved to QuizAttempts.
- Progress is updated after quiz completion.
- New learner registrations require email verification before login. Configure EmailSettings in appsettings.json for real SMTP email; if SMTP is blank, the verification code is shown on the verification page for demo testing.
