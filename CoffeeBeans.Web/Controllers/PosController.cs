using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoffeeBeans.Web.Data;
using CoffeeBeans.Web.Models.Entities;
using CoffeeBeans.Web.Models.ViewModels;

namespace CoffeeBeans.Web.Controllers
{
    [Authorize]
    public class PosController : Controller
    {
        private readonly AppDbContext _context;

        public PosController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new PosViewModel
            {
                Categories = await _context.Categories
                    .Where(c => c.IsActive)
                    .Include(c => c.Items.Where(i => i.IsAvailable))
                    .OrderBy(c => c.DisplayOrder)
                    .ToListAsync(),

                Tables = await _context.Tables
                    .OrderBy(t => t.TableNumber)
                    .ToListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> SaveOrder([FromBody] SaveOrderRequest request)
        {
            if (request == null || request.Items == null || !request.Items.Any())
                return BadRequest(new { message = "لا يوجد أصناف في الطلب" });

            int? tableNumber = null;
            Table? table = null;

            if (request.TableId.HasValue && request.TableId.Value > 0)
            {
                table = await _context.Tables.FindAsync(request.TableId.Value);
                if (table == null)
                    return BadRequest(new { message = "الطاولة المحددة غير موجودة" });

                tableNumber = table.TableNumber;
                table.Status = TableStatus.Empty;
            }

            var itemIds = request.Items.Select(i => i.ItemId).ToList();
            var dbItems = await _context.Items
                .Where(i => itemIds.Contains(i.ItemId))
                .ToListAsync();

            decimal subTotal = 0;
            var orderItems = new List<OrderItem>();

            foreach (var reqItem in request.Items)
            {
                var dbItem = dbItems.FirstOrDefault(i => i.ItemId == reqItem.ItemId);
                if (dbItem == null || reqItem.Quantity <= 0) continue;

                var lineTotal = dbItem.Price * reqItem.Quantity;
                subTotal += lineTotal;

                orderItems.Add(new OrderItem
                {
                    ItemId = dbItem.ItemId,
                    Quantity = reqItem.Quantity,
                    UnitPrice = dbItem.Price,
                    LineTotal = lineTotal
                });
            }

            if (!orderItems.Any())
                return BadRequest(new { message = "جميع الأصناف المطلوبة غير متاحة" });

            var serviceAmount = Math.Max(0, request.ServiceAmount);
            var grandTotal = subTotal + serviceAmount;

            var paidAmount = Math.Clamp(request.PaidAmount, 0, grandTotal);
            var remainingAmount = Math.Max(0, grandTotal - paidAmount);

            var paymentStatus = remainingAmount == 0
                ? PaymentStatus.Paid
                : (paidAmount > 0 ? PaymentStatus.PartiallyPaid : PaymentStatus.Unpaid);

            var currentSequence = await GetNextSequenceInfoAsync();
            var dailyOrderNumber = currentSequence.LastOrderNumber;

            var cashierUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var cashierName = User.FindFirst("DisplayName")?.Value ?? User.Identity?.Name ?? "غير معروف";
            int? cashierUserId = int.TryParse(cashierUserIdClaim, out var cid) ? cid : null;

            var order = new Order
            {
                InvoiceNumber = GenerateInvoiceNumber(),
                DailyOrderNumber = dailyOrderNumber,
                DailySequenceId = currentSequence.DailySequenceId,
                TableId = table?.TableId,
                CashierUserId = cashierUserId,
                CashierName = cashierName,
                SubTotal = subTotal,
                ServiceAmount = serviceAmount,
                GrandTotal = grandTotal,
                PaidAmount = paidAmount,
                RemainingAmount = remainingAmount,
                PaymentStatus = paymentStatus,
                OrderDate = DateTime.Now,
                OrderItems = orderItems
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                orderId = order.OrderId,
                invoiceNumber = order.InvoiceNumber,
                dailyOrderNumber = order.DailyOrderNumber,
                subTotal = order.SubTotal,
                serviceAmount = order.ServiceAmount,
                grandTotal = order.GrandTotal,
                paidAmount = order.PaidAmount,
                remainingAmount = order.RemainingAmount,
                paymentStatus = order.PaymentStatus.ToString(),
                orderDate = order.OrderDate,
                tableNumber = tableNumber.HasValue ? tableNumber.Value.ToString() : "تيك أواي",
                cashierName = order.CashierName
            });
        }

        [HttpPost]
        public async Task<IActionResult> CompletePayment(int orderId, decimal amount)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
                return NotFound(new { message = "الطلب غير موجود" });

            if (order.IsCancelled)
                return BadRequest(new { message = "هذا الطلب ملغي بالفعل" });

            if (order.PaymentStatus == PaymentStatus.Paid)
                return BadRequest(new { message = "هذا الطلب مدفوع بالفعل بالكامل" });

            var actualAmount = Math.Min(amount, order.RemainingAmount);
            order.PaidAmount += actualAmount;
            order.RemainingAmount = Math.Max(0, order.RemainingAmount - actualAmount);

            order.PaymentStatus = order.RemainingAmount == 0
                ? PaymentStatus.Paid
                : PaymentStatus.PartiallyPaid;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                orderId = order.OrderId,
                paidAmount = order.PaidAmount,
                remainingAmount = order.RemainingAmount,
                paymentStatus = order.PaymentStatus.ToString()
            });
        }

        // GET: /Pos/OpenOrders - عرض الطلبات غير المدفوعة بالكامل وغير الملغية فقط
        [HttpGet]
        public async Task<IActionResult> OpenOrders()
        {
            var currentSequence = await GetOrCreateTodaySequenceAsync();

            var shiftOrders = await _context.Orders
                .Where(o => o.DailySequenceId == currentSequence.DailySequenceId
                         && !o.IsCancelled
                         && o.PaymentStatus != PaymentStatus.Paid)
                .Include(o => o.Table)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    orderId = o.OrderId,
                    dailyOrderNumber = o.DailyOrderNumber,
                    tableNumber = o.Table != null ? o.Table.TableNumber.ToString() : "تيك أواي",
                    grandTotal = o.GrandTotal,
                    paidAmount = o.PaidAmount,
                    remainingAmount = o.RemainingAmount,
                    paymentStatus = o.PaymentStatus.ToString()
                })
                .ToListAsync();

            return Ok(shiftOrders);
        }

        // POST: /Pos/CancelOrder - إلغاء طلب طول ما الشيفت بتاعه لسه مفتوح
        [HttpPost]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.DailySequence)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
                return NotFound(new { message = "الطلب غير موجود" });

            if (order.IsCancelled)
                return BadRequest(new { message = "هذا الطلب ملغي بالفعل" });

            if (order.DailySequence == null || order.DailySequence.IsClosed)
                return BadRequest(new { message = "لا يمكن إلغاء طلب من شيفت تم إغلاقه بالفعل" });

            var cashierName = User.FindFirst("DisplayName")?.Value ?? User.Identity?.Name ?? "غير معروف";

            order.IsCancelled = true;
            order.CancelledAt = DateTime.Now;
            order.CancelledByName = cashierName;

            await _context.SaveChangesAsync();

            return Ok(new { message = "تم إلغاء الطلب بنجاح" });
        }

        [HttpPost]
        public async Task<IActionResult> CloseDay()
        {
            var currentSequence = await GetOrCreateTodaySequenceAsync();

            currentSequence.IsClosed = true;
            currentSequence.ClosedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { message = "تم إغلاق اليومية بنجاح", closedAt = currentSequence.ClosedAt });
        }

        private async Task<DailySequence> GetNextSequenceInfoAsync()
        {
            var sequence = await GetOrCreateTodaySequenceAsync();
            sequence.LastOrderNumber += 1;
            await _context.SaveChangesAsync();
            return sequence;
        }

        private async Task<DailySequence> GetOrCreateTodaySequenceAsync()
        {
            var openSequence = await _context.DailySequences
                .Where(d => !d.IsClosed)
                .OrderByDescending(d => d.BusinessDate)
                .FirstOrDefaultAsync();

            if (openSequence != null)
                return openSequence;

            var newSequence = new DailySequence
            {
                BusinessDate = DateTime.Today,
                LastOrderNumber = 0,
                IsClosed = false
            };

            _context.DailySequences.Add(newSequence);
            await _context.SaveChangesAsync();

            return newSequence;
        }

        private string GenerateInvoiceNumber()
        {
            return $"INV-{DateTime.Now:yyyyMMdd-HHmmss}";
        }
    }
}