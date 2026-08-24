using Microsoft.EntityFrameworkCore;
using CoffeeBeans.Web.Models.Entities;

namespace CoffeeBeans.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<DailySequence> DailySequences { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<AppSetting> AppSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==================== ضبط نوع الـ decimal ليناسب SQLite ====================
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var properties = entityType.ClrType.GetProperties()
                    .Where(p => p.PropertyType == typeof(decimal) || p.PropertyType == typeof(decimal?));

                foreach (var property in properties)
                {
                    modelBuilder.Entity(entityType.Name)
                        .Property(property.Name)
                        .HasConversion<double>();
                }
            }

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Table)
                .WithMany(t => t.Orders)
                .HasForeignKey(o => o.TableId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.DailySequence)
                .WithMany(d => d.Orders)
                .HasForeignKey(o => o.DailySequenceId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // ربط الطلب بالكاشير اللي فتحه - اختياري ومن غير Cascade Delete
            modelBuilder.Entity<Order>()
                .HasOne(o => o.CashierUser)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.CashierUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Item)
                .WithMany(i => i.OrderItems)
                .HasForeignKey(oi => oi.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.InvoiceNumber)
                .IsUnique();

            // اسم المستخدم لازم يكون فريد
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // ==================== Seed: الطاولات ====================
            modelBuilder.Entity<Table>().HasData(
                Enumerable.Range(1, 10).Select(i => new Table
                {
                    TableId = i,
                    TableNumber = i,
                    Status = TableStatus.Empty
                })
            );

            // ==================== Seed: المنيو الحقيقي ====================
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "مشروبات ساخنة", DisplayOrder = 1, IsActive = true },
                new Category { CategoryId = 2, Name = "قهوة باردة", DisplayOrder = 2, IsActive = true },
                new Category { CategoryId = 3, Name = "ميلك شيك", DisplayOrder = 3, IsActive = true },
                new Category { CategoryId = 4, Name = "مشروبات باردة", DisplayOrder = 4, IsActive = true },
                new Category { CategoryId = 5, Name = "سموذي", DisplayOrder = 5, IsActive = true },
                new Category { CategoryId = 6, Name = "حلويات", DisplayOrder = 6, IsActive = true },
                new Category { CategoryId = 7, Name = "وافل", DisplayOrder = 7, IsActive = true },
                new Category { CategoryId = 8, Name = "بان كيك", DisplayOrder = 8, IsActive = true },
                new Category { CategoryId = 9, Name = "عصائر طازة", DisplayOrder = 9, IsActive = true }
            );

            modelBuilder.Entity<Item>().HasData(
                new Item { ItemId = 1, Name = "اسبريسو دبل", Price = 50m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 2, Name = "اسبريسو سنجل", Price = 40m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 3, Name = "لونجو", Price = 45m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 4, Name = "ميكاتو", Price = 45m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 5, Name = "افوجاتو", Price = 50m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 6, Name = "كابتشينو", Price = 60m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 7, Name = "لاتيه", Price = 60m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 8, Name = "فلات وايت", Price = 50m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 9, Name = "كورتادو", Price = 50m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 10, Name = "هوت موكا", Price = 60m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 11, Name = "ماتشا لاتيه", Price = 70m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 12, Name = "قهوة تركي", Price = 30m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 13, Name = "قهوة بندق", Price = 40m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 14, Name = "قهوة فرنساوي", Price = 50m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 15, Name = "قهوة نوتيلا", Price = 40m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 16, Name = "هوت شوكلت", Price = 15m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 17, Name = "سحلب", Price = 20m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 18, Name = "شاي", Price = 40m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },
                new Item { ItemId = 19, Name = "اعشاب", Price = 45m, CategoryId = 1, ColorCode = "#6b4a2f", IsAvailable = true },

                new Item { ItemId = 20, Name = "ايس لاتيه", Price = 70m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 21, Name = "ايس كراميل ميكاتو", Price = 75m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 22, Name = "ايس سبانيش لاتيه", Price = 85m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 23, Name = "ايس وايت موكا", Price = 80m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 24, Name = "ايس موكا", Price = 80m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 25, Name = "فراتشينو كراميل", Price = 90m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 26, Name = "فراتشينو فانيليا", Price = 90m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 27, Name = "فراتشينو بندق", Price = 90m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 28, Name = "فرابيه كراميل", Price = 70m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 29, Name = "فرابيه فانيليا", Price = 70m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 30, Name = "فرابيه بندق", Price = 70m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 31, Name = "موكا فرابيه", Price = 70m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 32, Name = "ايس دبل شيكن وايت موكا", Price = 90m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 33, Name = "ايس ماتشا فانيليا", Price = 90m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },
                new Item { ItemId = 34, Name = "ايس ماتشا بينك", Price = 90m, CategoryId = 2, ColorCode = "#4a7c8c", IsAvailable = true },

                new Item { ItemId = 35, Name = "ميلك شيك اوريو", Price = 80m, CategoryId = 3, ColorCode = "#a9713f", IsAvailable = true },
                new Item { ItemId = 36, Name = "ميلك شيك لوتس", Price = 80m, CategoryId = 3, ColorCode = "#a9713f", IsAvailable = true },
                new Item { ItemId = 37, Name = "ميلك شيك بستاشيو", Price = 90m, CategoryId = 3, ColorCode = "#a9713f", IsAvailable = true },
                new Item { ItemId = 38, Name = "ميلك شيك شوكلت", Price = 70m, CategoryId = 3, ColorCode = "#a9713f", IsAvailable = true },
                new Item { ItemId = 39, Name = "ميلك شيك كاجو", Price = 80m, CategoryId = 3, ColorCode = "#a9713f", IsAvailable = true },
                new Item { ItemId = 40, Name = "ميلك شيك فراولة", Price = 70m, CategoryId = 3, ColorCode = "#a9713f", IsAvailable = true },
                new Item { ItemId = 41, Name = "ميلك شيك بلوبيري", Price = 70m, CategoryId = 3, ColorCode = "#a9713f", IsAvailable = true },
                new Item { ItemId = 42, Name = "ميلك شيك خوخ", Price = 70m, CategoryId = 3, ColorCode = "#a9713f", IsAvailable = true },
                new Item { ItemId = 43, Name = "ميلك شيك كيوي", Price = 70m, CategoryId = 3, ColorCode = "#a9713f", IsAvailable = true },
                new Item { ItemId = 44, Name = "ميلك شيك اناناس", Price = 70m, CategoryId = 3, ColorCode = "#a9713f", IsAvailable = true },
                new Item { ItemId = 45, Name = "ميلك شيك باشون", Price = 70m, CategoryId = 3, ColorCode = "#a9713f", IsAvailable = true },

                new Item { ItemId = 46, Name = "موخيتو فراولة", Price = 60m, CategoryId = 4, ColorCode = "#4f9b6a", IsAvailable = true },
                new Item { ItemId = 47, Name = "موخيتو بلوبيري", Price = 60m, CategoryId = 4, ColorCode = "#4f9b6a", IsAvailable = true },
                new Item { ItemId = 48, Name = "موخيتو اناناس", Price = 60m, CategoryId = 4, ColorCode = "#4f9b6a", IsAvailable = true },
                new Item { ItemId = 49, Name = "موخيتو خوخ", Price = 60m, CategoryId = 4, ColorCode = "#4f9b6a", IsAvailable = true },
                new Item { ItemId = 50, Name = "موخيتو كيوي", Price = 60m, CategoryId = 4, ColorCode = "#4f9b6a", IsAvailable = true },
                new Item { ItemId = 51, Name = "موخيتو تفاح", Price = 60m, CategoryId = 4, ColorCode = "#4f9b6a", IsAvailable = true },
                new Item { ItemId = 52, Name = "بلو باشون", Price = 60m, CategoryId = 4, ColorCode = "#4f9b6a", IsAvailable = true },
                new Item { ItemId = 53, Name = "ميكس تويست", Price = 65m, CategoryId = 4, ColorCode = "#4f9b6a", IsAvailable = true },
                new Item { ItemId = 54, Name = "ميكس فيوري", Price = 100m, CategoryId = 4, ColorCode = "#4f9b6a", IsAvailable = true },
                new Item { ItemId = 55, Name = "ميكس ريدبول", Price = 65m, CategoryId = 4, ColorCode = "#4f9b6a", IsAvailable = true },
                new Item { ItemId = 56, Name = "صن شاين", Price = 60m, CategoryId = 4, ColorCode = "#4f9b6a", IsAvailable = true },

                new Item { ItemId = 57, Name = "سموزي بلوبيري", Price = 60m, CategoryId = 5, ColorCode = "#d17a9e", IsAvailable = true },
                new Item { ItemId = 58, Name = "سموزي فراولة", Price = 60m, CategoryId = 5, ColorCode = "#d17a9e", IsAvailable = true },
                new Item { ItemId = 59, Name = "سموزي مانجا", Price = 60m, CategoryId = 5, ColorCode = "#d17a9e", IsAvailable = true },
                new Item { ItemId = 60, Name = "سموزي بطيخ", Price = 60m, CategoryId = 5, ColorCode = "#d17a9e", IsAvailable = true },
                new Item { ItemId = 61, Name = "سموزي مانجا كيوي", Price = 60m, CategoryId = 5, ColorCode = "#d17a9e", IsAvailable = true },
                new Item { ItemId = 62, Name = "سموزي اناناس", Price = 60m, CategoryId = 5, ColorCode = "#d17a9e", IsAvailable = true },
                new Item { ItemId = 63, Name = "سموزي خوخ", Price = 60m, CategoryId = 5, ColorCode = "#d17a9e", IsAvailable = true },
                new Item { ItemId = 64, Name = "سموزي تفاح", Price = 60m, CategoryId = 5, ColorCode = "#d17a9e", IsAvailable = true },
                new Item { ItemId = 65, Name = "سموزي لمون نعناع", Price = 60m, CategoryId = 5, ColorCode = "#d17a9e", IsAvailable = true },
                new Item { ItemId = 66, Name = "سموزي بينا كولادا", Price = 60m, CategoryId = 5, ColorCode = "#d17a9e", IsAvailable = true },

                new Item { ItemId = 67, Name = "مولتن كيك", Price = 75m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 68, Name = "مولتن كيك اوريو", Price = 85m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 69, Name = "مادنسا (اوريو-فواكه)", Price = 60m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 70, Name = "تشيز كيك نوتيلا", Price = 70m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 71, Name = "تشيز كيك لوتس", Price = 75m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 72, Name = "تشيز كيك بستاشيو", Price = 80m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 73, Name = "كرواسو رول", Price = 65m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 74, Name = "دانيش", Price = 50m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 75, Name = "كريم برولي", Price = 65m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 76, Name = "دونتس", Price = 50m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 77, Name = "سيناموون نوتيلا", Price = 70m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 78, Name = "سيناموون لوتس", Price = 80m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 79, Name = "تراميسيو", Price = 65m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 80, Name = "شوكلت كيك", Price = 70m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 81, Name = "نوتيلا كيك", Price = 70m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 82, Name = "كوكيز كيك", Price = 80m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 83, Name = "كوكيز ميني", Price = 30m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 84, Name = "كيندر كيك", Price = 70m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 85, Name = "الهبة كيك", Price = 90m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 86, Name = "ديسباسيتو نوتيلا", Price = 80m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 87, Name = "ديسباسيتو لوتس", Price = 85m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 88, Name = "قشطوطة نوتيلا", Price = 80m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 89, Name = "سان سباستيان نوتيلا", Price = 90m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 90, Name = "سان سباستيان لوتس", Price = 90m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },
                new Item { ItemId = 91, Name = "بستاشيو سان سباستيان", Price = 90m, CategoryId = 6, ColorCode = "#8a6a4f", IsAvailable = true },

                new Item { ItemId = 92, Name = "وافل نوتيلا كبير", Price = 75m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 93, Name = "وافل نوتيلا صغير", Price = 40m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 94, Name = "وافل لوتس كبير", Price = 80m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 95, Name = "وافل لوتس صغير", Price = 45m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 96, Name = "وافل بستاشيو كبير", Price = 100m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 97, Name = "وافل بستاشيو صغير", Price = 55m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 98, Name = "وافل فواكه كبير", Price = 90m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 99, Name = "وافل فواكه صغير", Price = 50m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 100, Name = "وافل اوريو كبير", Price = 100m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 101, Name = "وافل اوريو صغير", Price = 55m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 102, Name = "وافل كيت كات", Price = 85m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 103, Name = "وافل سنيكرز", Price = 95m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 104, Name = "وافل ايس كريم كبير", Price = 95m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 105, Name = "وافل ايس كريم صغير", Price = 55m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 106, Name = "وافل نوتيلا-لوتس كبير", Price = 90m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 107, Name = "وافل نوتيلا-لوتس صغير", Price = 50m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 108, Name = "وافل نوتيلا-بستاشيو كبير", Price = 90m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 109, Name = "وافل نوتيلا-بستاشيو صغير", Price = 50m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 110, Name = "فتة وافل اوريو كبير", Price = 90m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 111, Name = "فتة وافل اوريو صغير", Price = 50m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 112, Name = "فتة وافل لوتس كبير", Price = 90m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },
                new Item { ItemId = 113, Name = "فتة وافل لوتس صغير", Price = 50m, CategoryId = 7, ColorCode = "#c98a5e", IsAvailable = true },

                new Item { ItemId = 114, Name = "بان كيك 10 قطع", Price = 50m, CategoryId = 8, ColorCode = "#b08050", IsAvailable = true },
                new Item { ItemId = 115, Name = "بان كيك 20 قطعة", Price = 90m, CategoryId = 8, ColorCode = "#b08050", IsAvailable = true },
                new Item { ItemId = 116, Name = "بان كيك 30 قطعة", Price = 130m, CategoryId = 8, ColorCode = "#b08050", IsAvailable = true },

                new Item { ItemId = 117, Name = "مانجا", Price = 60m, CategoryId = 9, ColorCode = "#e0a72e", IsAvailable = true },
                new Item { ItemId = 118, Name = "فراولة", Price = 60m, CategoryId = 9, ColorCode = "#e0a72e", IsAvailable = true },
                new Item { ItemId = 119, Name = "جوافة", Price = 60m, CategoryId = 9, ColorCode = "#e0a72e", IsAvailable = true },
                new Item { ItemId = 120, Name = "بلح", Price = 60m, CategoryId = 9, ColorCode = "#e0a72e", IsAvailable = true },
                new Item { ItemId = 121, Name = "كيوي", Price = 70m, CategoryId = 9, ColorCode = "#e0a72e", IsAvailable = true },
                new Item { ItemId = 122, Name = "ليمون", Price = 35m, CategoryId = 9, ColorCode = "#e0a72e", IsAvailable = true },
                new Item { ItemId = 123, Name = "ليمون نعناع", Price = 40m, CategoryId = 9, ColorCode = "#e0a72e", IsAvailable = true }
            );
        }
    }
}