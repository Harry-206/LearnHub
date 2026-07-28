using System.Security.Claims;
using LearnHub.Data;
using LearnHub.Services;
using LearnHub.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LearnHub.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IEmailService _emailService;
        private readonly PasswordHasher<Models.User> _passwordHasher = new();

        public AccountController(AppDbContext db, IEmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var email = model.Email.Trim().ToLowerInvariant();
            if (await _db.Users.AnyAsync(u => u.Email == email))
            {
                ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
                return View(model);
            }

            var nameParts = model.FullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            var user = new Models.User
            {
                FirstName = nameParts.ElementAtOrDefault(0) ?? model.FullName.Trim(),
                LastName = nameParts.ElementAtOrDefault(1) ?? "",
                Email = email,
                Role = "Learner",
                IsEmailConfirmed = false,
                EmailVerificationCode = GenerateVerificationCode(),
                EmailVerificationExpiry = DateTime.Now.AddMinutes(15)
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            await SendVerificationCode(user);

            TempData["SuccessMessage"] = "Registration successful. Please verify your email before logging in.";
            return RedirectToAction(nameof(VerifyEmail), new { email = user.Email });
        }

        [HttpGet]
        public IActionResult Login() => View(new LoginViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var email = model.Email.Trim().ToLowerInvariant();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            if (!user.IsEmailConfirmed)
            {
                await SendVerificationCode(user);
                ModelState.AddModelError(string.Empty, "Please verify your email before logging in. A new verification code has been sent.");
                ViewData["UnverifiedEmail"] = user.Email;
                return View(model);
            }

            await SignInUser(user);

            return user.Role == "Admin"
                ? RedirectToAction("Dashboard", "Admin")
                : RedirectToAction("Dashboard", "Learner");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();

        [HttpGet]
        public IActionResult VerifyEmail(string? email)
        {
            return View(new VerifyEmailViewModel { Email = email ?? string.Empty });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var email = model.Email.Trim().ToLowerInvariant();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "No account was found for this email address.");
                return View(model);
            }

            if (user.IsEmailConfirmed)
            {
                TempData["SuccessMessage"] = "Your email is already verified. Please log in.";
                return RedirectToAction(nameof(Login));
            }

            if (user.EmailVerificationExpiry == null || user.EmailVerificationExpiry < DateTime.Now)
            {
                ModelState.AddModelError(string.Empty, "This verification code has expired. Please request a new code.");
                return View(model);
            }

            if (!string.Equals(user.EmailVerificationCode, model.Code.Trim(), StringComparison.Ordinal))
            {
                ModelState.AddModelError(nameof(model.Code), "Invalid verification code.");
                return View(model);
            }

            user.IsEmailConfirmed = true;
            user.EmailVerificationCode = null;
            user.EmailVerificationExpiry = null;
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Email verified successfully. You can now log in.";
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendVerificationCode(string email)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
            if (user == null)
            {
                TempData["VerifyMessage"] = "No account was found for this email address.";
                return RedirectToAction(nameof(VerifyEmail), new { email = normalizedEmail });
            }

            if (user.IsEmailConfirmed)
            {
                TempData["SuccessMessage"] = "Your email is already verified. Please log in.";
                return RedirectToAction(nameof(Login));
            }

            user.EmailVerificationCode = GenerateVerificationCode();
            user.EmailVerificationExpiry = DateTime.Now.AddMinutes(15);
            await _db.SaveChangesAsync();
            await SendVerificationCode(user);

            TempData["VerifyMessage"] = "A new verification code has been sent.";
            return RedirectToAction(nameof(VerifyEmail), new { email = user.Email });
        }

        private async Task SignInUser(Models.User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
                new(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = true });
        }

        private static string GenerateVerificationCode() =>
            Random.Shared.Next(100000, 999999).ToString();

        private async Task SendVerificationCode(Models.User user)
        {
            if (string.IsNullOrWhiteSpace(user.EmailVerificationCode))
            {
                return;
            }

            var sent = await _emailService.SendVerificationCodeAsync(
                user.Email,
                $"{user.FirstName} {user.LastName}".Trim(),
                user.EmailVerificationCode);

            if (!sent)
            {
                TempData["DemoVerificationCode"] = user.EmailVerificationCode;
            }
        }
    }
}
