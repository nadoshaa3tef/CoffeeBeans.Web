using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoffeeBeans.Web.Data;
using CoffeeBeans.Web.Helpers;
using CoffeeBeans.Web.Models.Entities;
using CoffeeBeans.Web.Models.ViewModels;

namespace CoffeeBeans.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new UsersViewModel
            {
                Users = await _context.Users.OrderBy(u => u.UserId).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(string username, string password, string displayName, string role)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(displayName))
                return BadRequest(new { message = "من فضلك أدخل كل البيانات المطلوبة" });

            var exists = await _context.Users.AnyAsync(u => u.Username == username);
            if (exists)
                return BadRequest(new { message = "اسم المستخدم موجود بالفعل" });

            var parsedRole = Enum.TryParse<UserRole>(role, out var r) ? r : UserRole.Cashier;

            var user = new User
            {
                Username = username.Trim(),
                PasswordHash = PasswordHasher.HashPassword(password),
                DisplayName = displayName.Trim(),
                Role = parsedRole,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { userId = user.UserId });
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(int userId, string displayName, string role, bool isActive, string? newPassword)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound(new { message = "المستخدم غير موجود" });

            user.DisplayName = displayName.Trim();
            user.IsActive = isActive;

            if (Enum.TryParse<UserRole>(role, out var parsedRole))
                user.Role = parsedRole;

            if (!string.IsNullOrWhiteSpace(newPassword))
                user.PasswordHash = PasswordHasher.HashPassword(newPassword);

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound(new { message = "المستخدم غير موجود" });

            if (user.Username == "admin")
                return BadRequest(new { message = "لا يمكن حذف حساب الأدمن الرئيسي" });

            var hasOrders = await _context.Orders.AnyAsync(o => o.CashierUserId == userId);
            if (hasOrders)
            {
                user.IsActive = false;
                await _context.SaveChangesAsync();
                return Ok(new { softDeleted = true, message = "تم تعطيل المستخدم بدلاً من حذفه لأنه مرتبط بطلبات سابقة" });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok(new { softDeleted = false });
        }
    }
}