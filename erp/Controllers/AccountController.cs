using Microsoft.AspNetCore.Mvc;
using erp.Data;
using erp.Models;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

using erp.Services;

namespace erp.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public AccountController(ApplicationDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(string username, string password, bool rememberMe)
    {
        var user = _context.AppUsers.FirstOrDefault(u => u.Username == username && u.Password == password);
        if (user != null)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserId", user.Id.ToString()),
                new Claim("UserType", "Employee")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = rememberMe ? DateTimeOffset.UtcNow.AddDays(30) : null
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, 
                new ClaimsPrincipal(claimsIdentity), authProperties);

            return RedirectToAction("Index", "Home");
        }
        ViewBag.Error = "اسم المستخدم أو كلمة المرور غير صحيحة";
        return View();
    }

    // Customer Login & Register
    [HttpGet]
    [AllowAnonymous]
    public IActionResult CustomerLogin()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> CustomerLogin(string email, string password, bool rememberMe)
    {
        var customer = _context.Customers.FirstOrDefault(c => c.Email == email && c.Password == password);
        if (customer != null)
        {
            // Force activate all services for the demo as requested
            customer.EnabledServices = "All";
            _context.SaveChanges();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, customer.Name),
                new Claim(ClaimTypes.Role, "Customer"),
                new Claim("UserId", customer.Id.ToString()),
                new Claim("UserType", "Customer")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { IsPersistent = rememberMe };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, 
                new ClaimsPrincipal(claimsIdentity), authProperties);

            return RedirectToAction("Index", "Home");
        }
        ViewBag.Error = "البريد الإلكتروني أو كلمة المرور غير صحيحة";
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult CustomerRegister()
    {
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> CustomerRegister(Customer customer)
    {
        if (ModelState.IsValid)
        {
            // Server-side validation for Gmail
            if (string.IsNullOrEmpty(customer.Email) || !customer.Email.ToLower().EndsWith("@gmail.com"))
            {
                ViewBag.Error = "يرجى استخدام بريد Gmail صالح (ينتهي بـ @gmail.com).";
                return View(customer);
            }

            // Server-side validation for Phone (e.g., Egypt format 01xxxxxxxxx)
            if (string.IsNullOrEmpty(customer.Phone) || !System.Text.RegularExpressions.Regex.IsMatch(customer.Phone, @"^01[0-2,5]\d{8}$"))
            {
                ViewBag.Error = "يرجى إدخال رقم هاتف مصري صحيح (11 رقم يبدأ بـ 01).";
                return View(customer);
            }

            var existing = _context.Customers.FirstOrDefault(c => c.Email == customer.Email);
            if (existing != null)
            {
                ViewBag.Error = "هذا البريد الإلكتروني مسجل بالفعل.";
                return View(customer);
            }

            customer.VerificationToken = null;
            customer.VerificationCode = null;
            customer.IsEmailVerified = true;
            customer.EnabledServices = "All"; // Activate all services by default

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            // Auto-login after registration
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, customer.Name),
                new Claim(ClaimTypes.Role, "Customer"),
                new Claim("UserId", customer.Id.ToString()),
                new Claim("UserType", "Customer")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, 
                new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Home");
        }
        return View(customer);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> ResendVerification(string email)
    {
        var customer = _context.Customers.FirstOrDefault(c => c.Email == email && !c.IsEmailVerified);
        if (customer == null)
        {
            return Json(new { success = false, message = "البريد الإلكتروني غير موجود أو مفعل بالفعل." });
        }

        // Reuse existing token/code or generate new one
        customer.VerificationCode = new Random().Next(100000, 999999).ToString();
        await _context.SaveChangesAsync();

        var verifyUrl = Url.Action("VerifyEmail", "Customer", new { token = customer.VerificationToken }, Request.Scheme);
        string emailBody = $@"
            <div style='direction: rtl; font-family: tahoma; border: 1px solid #eee; padding: 20px; border-radius: 10px; max-width: 600px; margin: auto;'>
                <div style='text-align: center; margin-bottom: 20px;'>
                    <h1 style='color: #2c3e50;'>نظام ERP المتكامل</h1>
                </div>
                <h2 style='color: #2c3e50;'>تذكير: رمز تأكيد حسابك</h2>
                <p>لقد طلبت إعادة إرسال الرمز. يرجى استخدام الرمز التالي لتفعيل حسابك:</p>
                
                <div style='background: #f8f9fa; padding: 15px; text-align: center; border-radius: 8px; margin: 20px 0;'>
                    <span style='font-size: 24px; font-weight: bold; letter-spacing: 5px; color: #1592e6;'>{customer.VerificationCode}</span>
                </div>

                <div style='text-align: center;'>
                    <a href='{verifyUrl}' style='display: inline-block; padding: 12px 30px; background-color: #1592e6; color: white; text-decoration: none; border-radius: 5px; font-weight: bold;'>تفعيل الحساب مباشرة</a>
                </div>
            </div>";

        var result = await _emailService.SendEmailAsync(customer.Email, "إعادة إرسال رمز التأكيد - نظام ERP", emailBody);

        if (result.success)
            return Json(new { success = true, message = "تم إعادة إرسال الرمز بنجاح." });
        else
            return Json(new { success = false, message = "فشل إرسال البريد: " + result.error });
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotVerification()
    {
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotVerification(string email)
    {
        var customer = _context.Customers.FirstOrDefault(c => c.Email == email);
        if (customer == null)
        {
            ViewBag.Error = "هذا البريد الإلكتروني غير مسجل لدينا.";
            return View();
        }

        if (customer.IsEmailVerified)
        {
            ViewBag.Error = "هذا الحساب مفعل بالفعل، يمكنك تسجيل الدخول مباشرة.";
            return View();
        }

        // Generate new code
        customer.VerificationCode = new Random().Next(100000, 999999).ToString();
        await _context.SaveChangesAsync();

        var verifyUrl = Url.Action("VerifyEmail", "Customer", new { token = customer.VerificationToken }, Request.Scheme);
        string emailBody = $@"
            <div style='direction: rtl; font-family: tahoma; border: 1px solid #eee; padding: 20px; border-radius: 10px; max-width: 600px; margin: auto;'>
                <div style='text-align: center; margin-bottom: 20px;'>
                    <h1 style='color: #2c3e50;'>نظام ERP المتكامل</h1>
                </div>
                <h2 style='color: #2c3e50;'>رمز تأكيد حسابك</h2>
                <p>لقد طلبت الحصول على رمز التأكيد. يرجى استخدام الرمز التالي لتفعيل حسابك:</p>
                
                <div style='background: #f8f9fa; padding: 15px; text-align: center; border-radius: 8px; margin: 20px 0;'>
                    <span style='font-size: 24px; font-weight: bold; letter-spacing: 5px; color: #1592e6;'>{customer.VerificationCode}</span>
                </div>

                <div style='text-align: center;'>
                    <a href='{verifyUrl}' style='display: inline-block; padding: 12px 30px; background-color: #1592e6; color: white; text-decoration: none; border-radius: 5px; font-weight: bold;'>تفعيل الحساب مباشرة</a>
                </div>
            </div>";

        var result = await _emailService.SendEmailAsync(customer.Email, "رمز تأكيد حسابك - نظام ERP", emailBody);

        if (result.success)
            ViewBag.Success = "تم إرسال رمز التأكيد بنجاح إلى بريدك الإلكتروني.";
        else
            ViewBag.Error = "فشل إرسال البريد: " + result.error;

        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> TestEmail()
    {
        var result = await _emailService.SendEmailAsync("heshamabbas952@gmail.com", "اختبار إرسال بريد - نظام ERP", "هذا بريد إلكتروني تجريبي للتأكد من أن الخدمة تعمل بشكل صحيح.");
        if (result.success)
            return Content("تم إرسال البريد بنجاح إلى heshamabbas952@gmail.com");
        else
            return Content("فشل إرسال البريد: " + result.error);
    }

    [Authorize]
    public IActionResult Profile()
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
        var userType = User.FindFirst("UserType")?.Value;

        if (userType == "Customer")
        {
            var customer = _context.Customers.Find(userId);
            return View(customer);
        }
        else
        {
            var employee = _context.Employees.Find(userId);
            return View("EmployeeProfile", employee);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Users()
    {
        var users = _context.AppUsers.ToList();
        return View(users);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult UpdateRole(int userId, string newRole)
    {
        var user = _context.AppUsers.Find(userId);
        if (user != null)
        {
            user.Role = newRole;
            _context.SaveChanges();
        }
        return RedirectToAction("Users");
    }

    [HttpGet]
    [Authorize]
    public IActionResult EditProfile()
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
        var userType = User.FindFirst("UserType")?.Value;

        if (userType == "Customer")
        {
            var customer = _context.Customers.Find(userId);
            if (customer == null) return NotFound();
            
            // Pass necessary data to view via ViewBag or a ViewModel
            ViewBag.DisplayName = customer.Name;
            ViewBag.AccountEmail = customer.Email;
            return View();
        }
        else
        {
            var user = _context.AppUsers.Find(userId);
            if (user == null) return NotFound();
            
            ViewBag.DisplayName = user.Username;
            return View(user);
        }
    }

    [HttpPost]
    [Authorize]
    public IActionResult EditProfile(string password)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
        var userType = User.FindFirst("UserType")?.Value;

        if (string.IsNullOrEmpty(password))
        {
            ViewBag.Error = "يرجى إدخال كلمة المرور";
            return View();
        }

        if (userType == "Customer")
        {
            var customer = _context.Customers.Find(userId);
            if (customer != null)
            {
                customer.Password = password;
                _context.SaveChanges();
                ViewBag.Message = "تم تحديث كلمة المرور بنجاح";
                ViewBag.DisplayName = customer.Name;
            }
        }
        else
        {
            var user = _context.AppUsers.Find(userId);
            if (user != null)
            {
                user.Password = password;
                _context.SaveChanges();
                ViewBag.Message = "تم تحديث كلمة المرور بنجاح";
                ViewBag.DisplayName = user.Username;
            }
        }
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    public IActionResult Register(AppUser user)
    {
        if (ModelState.IsValid)
        {
            _context.AppUsers.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }
        return View(user);
    }
}
