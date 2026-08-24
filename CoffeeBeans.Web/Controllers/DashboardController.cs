using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoffeeBeans.Web.Data;
using CoffeeBeans.Web.Models.Entities;
using CoffeeBeans.Web.Models.ViewModels;

namespace CoffeeBeans.Web.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var yesterday = today.AddDays(-1);
            var last7Start = today.AddDays(-6);
            var last30Start = today.AddDays(-29);

            // بداية ونهاية الشهر الحالي (تاريخ فقط بدون وقت)
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var monthEnd = monthStart.AddMonths(1);

            // ==== جلب تاريخ بداية العمل الفعلي (لو الأدمن حدده) ====
            // أي طلب قبل التاريخ ده هيتم استبعاده من كل الإحصائيات تلقائياً
            var appSetting = await _context.AppSettings.FirstOrDefaultAsync();
            var businessStartDate = appSetting?.BusinessStartDate;

            var allOrders = _context.Orders.AsQueryable();
            var allOrderItems = _context.OrderItems.AsQueryable();

            if (businessStartDate.HasValue)
            {
                allOrders = allOrders.Where(o => o.OrderDate >= businessStartDate.Value);
                allOrderItems = allOrderItems.Where(oi => oi.Order.OrderDate >= businessStartDate.Value);
            }

            // ==== إحصائيات اليوم ====
            var todayOrders = await allOrders
                .Where(o => o.OrderDate.Date == today)
                .ToListAsync();

            var todayOrdersCount = todayOrders.Count;
            var todayNetIncome = todayOrders.Sum(o => o.PaidAmount);

            // ==== مبيعات الأمس (للمقارنة) ====
            var yesterdayNetIncome = await allOrders
                .Where(o => o.OrderDate.Date == yesterday)
                .SumAsync(o => (decimal?)o.PaidAmount) ?? 0;

            decimal changePercentage = 0;
            if (yesterdayNetIncome > 0)
            {
                changePercentage = Math.Round(((todayNetIncome - yesterdayNetIncome) / yesterdayNetIncome) * 100, 1);
            }
            else if (todayNetIncome > 0)
            {
                changePercentage = 100;
            }

            // ==== آخر 7 أيام ====
            var last7DaysRaw = await allOrders
                .Where(o => o.OrderDate.Date >= last7Start)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new DailySalesPoint
                {
                    Date = g.Key,
                    Total = g.Sum(o => o.PaidAmount),
                    OrdersCount = g.Count()
                })
                .ToListAsync();

            var last7Days = FillMissingDays(last7DaysRaw, last7Start, today);

            // ==== آخر 30 يوم ====
            var last30DaysRaw = await allOrders
                .Where(o => o.OrderDate.Date >= last30Start)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new DailySalesPoint
                {
                    Date = g.Key,
                    Total = g.Sum(o => o.PaidAmount),
                    OrdersCount = g.Count()
                })
                .ToListAsync();

            var last30Days = FillMissingDays(last30DaysRaw, last30Start, today);

            // ==== الأصناف الأكثر مبيعاً (كل الفترة، بعد استبعاد ما قبل تاريخ بداية العمل) ====
            var bestSellers = await allOrderItems
                .GroupBy(oi => oi.Item.Name)
                .Select(g => new BestSellerItem
                {
                    ItemName = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.LineTotal)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(5)
                .ToListAsync();

            // ==== إحصائيات الشهر الحالي ====
            // مقارنة OrderDate الكامل مباشرة مع monthStart/monthEnd (بدون .Date) لتفادي مشكلة
            // ترجمة دالة .Date في SQLite اللي كانت بترجع نتيجة فاضية غلط مع المقارنات >= و
            var monthlyOrders = await allOrders
                .Where(o => o.OrderDate >= monthStart && o.OrderDate < monthEnd)
                .ToListAsync();

            var monthlyNetIncome = monthlyOrders.Sum(o => o.PaidAmount);
            var monthlyOrdersCount = monthlyOrders.Count;

            var monthlyBestSellers = await allOrderItems
                .Where(oi => oi.Order.OrderDate >= monthStart && oi.Order.OrderDate < monthEnd)
                .GroupBy(oi => oi.Item.Name)
                .Select(g => new BestSellerItem
                {
                    ItemName = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.LineTotal)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(5)
                .ToListAsync();

            var vm = new DashboardViewModel
            {
                TodayOrdersCount = todayOrdersCount,
                TodayNetIncome = todayNetIncome,
                YesterdayNetIncome = yesterdayNetIncome,
                ChangePercentage = changePercentage,
                Last7DaysSales = last7Days,
                Last30DaysSales = last30Days,
                BestSellers = bestSellers,
                MonthlyNetIncome = monthlyNetIncome,
                MonthlyOrdersCount = monthlyOrdersCount,
                MonthlyBestSellers = monthlyBestSellers
            };

            return View(vm);
        }

        // GET: /Dashboard/DayClosing?id=5
        public async Task<IActionResult> DayClosing(int? id)
        {
            DailySequence? sequence;

            if (id.HasValue)
            {
                sequence = await _context.DailySequences.FindAsync(id.Value);
                if (sequence == null)
                    return NotFound();
            }
            else
            {
                sequence = await _context.DailySequences
                    .OrderByDescending(d => d.DailySequenceId)
                    .FirstOrDefaultAsync();

                if (sequence == null)
                    return NotFound();
            }

            var orders = await _context.Orders
                .Where(o => o.DailySequenceId == sequence.DailySequenceId)
                .Include(o => o.Table)
                .OrderBy(o => o.DailyOrderNumber)
                .ToListAsync();

            var prevSequenceId = await _context.DailySequences
                .Where(d => d.DailySequenceId < sequence.DailySequenceId)
                .OrderByDescending(d => d.DailySequenceId)
                .Select(d => (int?)d.DailySequenceId)
                .FirstOrDefaultAsync();

            var nextSequenceId = await _context.DailySequences
                .Where(d => d.DailySequenceId > sequence.DailySequenceId)
                .OrderBy(d => d.DailySequenceId)
                .Select(d => (int?)d.DailySequenceId)
                .FirstOrDefaultAsync();

            var vm = new DayClosingViewModel
            {
                DailySequenceId = sequence.DailySequenceId,
                BusinessDate = sequence.BusinessDate,
                IsClosed = sequence.IsClosed,
                ClosedAt = sequence.ClosedAt,
                TotalOrdersCount = orders.Count,
                TotalPaidAmount = orders.Sum(o => o.PaidAmount),
                TotalGrandAmount = orders.Sum(o => o.GrandTotal),
                TotalRemainingAmount = orders.Sum(o => o.RemainingAmount),
                PrevSequenceId = prevSequenceId,
                NextSequenceId = nextSequenceId,
                Orders = orders.Select(o => new DayClosingOrderRow
                {
                    OrderId = o.OrderId,
                    DailyOrderNumber = o.DailyOrderNumber,
                    TableNumber = o.Table != null ? o.Table.TableNumber.ToString() : "تيك أواي",
                    GrandTotal = o.GrandTotal,
                    PaidAmount = o.PaidAmount,
                    RemainingAmount = o.RemainingAmount,
                    PaymentStatus = o.PaymentStatus.ToString(),
                    OrderDate = o.OrderDate
                }).ToList()
            };

            return View(vm);
        }

        // GET: /Dashboard/OrderDetailsJson?id=123
        [HttpGet]
        public async Task<IActionResult> OrderDetailsJson(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Item)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound(new { message = "الطلب غير موجود" });

            return Json(new
            {
                orderId = order.OrderId,
                dailyOrderNumber = order.DailyOrderNumber,
                tableNumber = order.Table != null ? order.Table.TableNumber.ToString() : "تيك أواي",
                orderDate = order.OrderDate,
                subTotal = order.SubTotal,
                serviceAmount = order.ServiceAmount,
                grandTotal = order.GrandTotal,
                paidAmount = order.PaidAmount,
                remainingAmount = order.RemainingAmount,
                paymentStatus = order.PaymentStatus.ToString(),
                items = order.OrderItems.Select(oi => new
                {
                    name = oi.Item.Name,
                    quantity = oi.Quantity,
                    unitPrice = oi.UnitPrice,
                    lineTotal = oi.LineTotal
                })
            });
        }

        private List<DailySalesPoint> FillMissingDays(List<DailySalesPoint> rawData, DateTime start, DateTime end)
        {
            var result = new List<DailySalesPoint>();
            for (var date = start; date <= end; date = date.AddDays(1))
            {
                var existing = rawData.FirstOrDefault(x => x.Date == date);
                result.Add(existing ?? new DailySalesPoint { Date = date, Total = 0, OrdersCount = 0 });
            }
            return result;
        }
    }
}