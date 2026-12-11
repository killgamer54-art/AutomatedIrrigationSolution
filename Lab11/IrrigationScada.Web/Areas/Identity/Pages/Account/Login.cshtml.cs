using System.ComponentModel.DataAnnotations;
using IrrigationScada.Web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IrrigationScada.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly ApplicationDbContext _db;   // ЛР №10: журнал входів

        public LoginModel(SignInManager<IdentityUser> signInManager,
                          ILogger<LoginModel> logger,
                          ApplicationDbContext db)
        {
            _signInManager = signInManager;
            _logger = logger;
            _db = db;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? ReturnUrl { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string? returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }
            returnUrl ??= Url.Content("~/");
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // ЛР №10: lockoutOnFailure: true — кожна невдала спроба збільшує
            // AccessFailedCount, після 3-ї встановлюється LockoutEnd (+5 хв)
            var result = await _signInManager.PasswordSignInAsync(
                Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: true);

            // ЛР №10: записуємо спробу входу до журналу
            _db.LoginEvents.Add(new LoginEvent
            {
                UserName = Input.Email,
                Succeeded = result.Succeeded,
                Result = GetResultText(result),
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "",
                TimeUtc = DateTimeOffset.UtcNow
            });
            await _db.SaveChangesAsync();

            if (result.Succeeded)
            {
                _logger.LogInformation("Оператор {User} увійшов до системи.", Input.Email);
                return LocalRedirect(returnUrl);
            }
            if (result.IsLockedOut)
            {
                _logger.LogWarning("Обліковий запис {User} заблоковано.", Input.Email);
                return RedirectToPage("./Lockout");
            }

            ModelState.AddModelError(string.Empty, "Невірний email або пароль.");
            return Page();
        }

        private static string GetResultText(Microsoft.AspNetCore.Identity.SignInResult result)
        {
            if (result.Succeeded) return "Success";
            if (result.IsLockedOut) return "LockedOut";
            if (result.IsNotAllowed) return "NotAllowed";
            if (result.RequiresTwoFactor) return "RequiresTwoFactor";
            return "WrongPassword";
        }
    }
}
