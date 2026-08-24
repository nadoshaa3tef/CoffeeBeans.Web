using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoffeeBeans.Web.Data;
using CoffeeBeans.Web.Models.Entities;
using CoffeeBeans.Web.Models.ViewModels;

namespace CoffeeBeans.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MenuController : Controller
    {
        private readonly AppDbContext _context;

        public MenuController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Menu
        public async Task<IActionResult> Index()
        {
            var vm = new MenuViewModel
            {
                Categories = await _context.Categories
                    .OrderBy(c => c.DisplayOrder)
                    .ToListAsync(),

                Items = await _context.Items
                    .Include(i => i.Category)
                    .OrderBy(i => i.CategoryId)
                    .ThenBy(i => i.Name)
                    .ToListAsync()
            };

            return View(vm);
        }

        // ================= التصنيفات =================

        [HttpPost]
        public async Task<IActionResult> AddCategory(string name, int displayOrder)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { message = "اسم التصنيف مطلوب" });

            var category = new Category
            {
                Name = name.Trim(),
                DisplayOrder = displayOrder,
                IsActive = true
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return Ok(new { categoryId = category.CategoryId, name = category.Name });
        }

        [HttpPost]
        public async Task<IActionResult> EditCategory(int categoryId, string name, int displayOrder, bool isActive)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null)
                return NotFound(new { message = "التصنيف غير موجود" });

            category.Name = name.Trim();
            category.DisplayOrder = displayOrder;
            category.IsActive = isActive;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int categoryId)
        {
            var hasItems = await _context.Items.AnyAsync(i => i.CategoryId == categoryId);
            if (hasItems)
                return BadRequest(new { message = "لا يمكن حذف التصنيف لأنه يحتوي على أصناف. احذف الأصناف أولاً." });

            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null)
                return NotFound(new { message = "التصنيف غير موجود" });

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // ================= الأصناف =================

        [HttpPost]
        public async Task<IActionResult> AddItem(string name, decimal price, int categoryId, string? colorCode)
        {
            if (string.IsNullOrWhiteSpace(name) || price <= 0)
                return BadRequest(new { message = "بيانات الصنف غير صحيحة" });

            var item = new Item
            {
                Name = name.Trim(),
                Price = price,
                CategoryId = categoryId,
                ColorCode = string.IsNullOrWhiteSpace(colorCode) ? "#8b5e3c" : colorCode,
                IsAvailable = true
            };

            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            var category = await _context.Categories.FindAsync(categoryId);

            return Ok(new
            {
                itemId = item.ItemId,
                name = item.Name,
                price = item.Price,
                categoryId = item.CategoryId,
                categoryName = category?.Name,
                colorCode = item.ColorCode,
                isAvailable = item.IsAvailable
            });
        }

        [HttpPost]
        public async Task<IActionResult> EditItem(int itemId, string name, decimal price, int categoryId, string? colorCode, bool isAvailable)
        {
            var item = await _context.Items.FindAsync(itemId);
            if (item == null)
                return NotFound(new { message = "الصنف غير موجود" });

            item.Name = name.Trim();
            item.Price = price;
            item.CategoryId = categoryId;
            item.ColorCode = string.IsNullOrWhiteSpace(colorCode) ? item.ColorCode : colorCode;
            item.IsAvailable = isAvailable;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteItem(int itemId)
        {
            var hasOrders = await _context.OrderItems.AnyAsync(oi => oi.ItemId == itemId);
            if (hasOrders)
            {
                // لو الصنف اتباع قبل كده، متسيبوش يتمسح نهائي عشان متبوظش تاريخ الطلبات القديمة
                // خليه بس "غير متاح" بدل ما نحذفه فعلياً
                var itemToDisable = await _context.Items.FindAsync(itemId);
                if (itemToDisable != null)
                {
                    itemToDisable.IsAvailable = false;
                    await _context.SaveChangesAsync();
                }
                return Ok(new { softDeleted = true, message = "تم إخفاء الصنف بدلاً من حذفه لأنه مرتبط بطلبات سابقة" });
            }

            var item = await _context.Items.FindAsync(itemId);
            if (item == null)
                return NotFound(new { message = "الصنف غير موجود" });

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { softDeleted = false });
        }
    }
}