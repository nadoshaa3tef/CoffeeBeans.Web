using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoffeeBeans.Web.Data;
using CoffeeBeans.Web.Models.Entities;
using System.Globalization;

namespace CoffeeBeans.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SettingsController : Controller
    {
        private readonly AppDbContext _context;

        public SettingsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var setting = await GetOrCreateSettingAsync();
            return View(setting);
        }

        [HttpPost]
        public async Task<IActionResult> SetBusinessStartDate(string? businessStartDate)
        {
            var setting = await GetOrCreateSettingAsync();

            if (string.IsNullOrWhiteSpace(businessStartDate))
            {
                setting.BusinessStartDate = null;
            }
            else
            {
                // بنحول الـ string اليدوي بصيغة datetime-local (yyyy-MM-ddTHH:mm) بدقة
                // عشان نتفادى أي مشكلة في تفسير الـ Model Binding التلقائي حسب لغة السيرفر
                if (DateTime.TryParseExact(
                        businessStartDate,
                        "yyyy-MM-ddTHH:mm",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out var parsedDate))
                {
                    setting.BusinessStartDate = parsedDate;
                }
                else
                {
                    return BadRequest(new { message = "صيغة التاريخ غير صحيحة" });
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new { businessStartDate = setting.BusinessStartDate });
        }

        private async Task<AppSetting> GetOrCreateSettingAsync()
        {
            var setting = await _context.AppSettings.FirstOrDefaultAsync();
            if (setting != null) return setting;

            var newSetting = new AppSetting { BusinessStartDate = null };
            _context.AppSettings.Add(newSetting);
            await _context.SaveChangesAsync();
            return newSetting;
        }
    }
}