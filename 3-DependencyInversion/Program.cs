using System.Text;
using Microsoft.Extensions.DependencyInjection;
using DependencyInversion.Abstractions;
using DependencyInversion.Services;

// Cài đặt encoding UTF-8 để hiển thị tiếng Việt trên Console (tránh bị lỗi dấu ?)
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
Console.WriteLine("║     PROJECT 3: DEPENDENCY INVERSION PRINCIPLE (DIP)         ║");
Console.WriteLine("║     Nguyên tắc Đảo ngược Phụ thuộc                         ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
Console.WriteLine();

// ================================================================
// GIẢI THÍCH SỰ KHÁC BIỆT GIỮA DI VÀ DIP
// ================================================================
Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
Console.WriteLine("│  📚 PHÂN BIỆT HAI KHÁI NIỆM:                              │");
Console.WriteLine("│                                                             │");
Console.WriteLine("│  1. Dependency Injection (DI) = KỸ THUẬT/PATTERN           │");
Console.WriteLine("│     → Cách để TRUYỀN dependency vào class từ bên ngoài     │");
Console.WriteLine("│     → Dùng Constructor Injection, Property Injection, v.v. │");
Console.WriteLine("│     → DI Container giúp tự động quản lý việc này          │");
Console.WriteLine("│                                                             │");
Console.WriteLine("│  2. Dependency Inversion (DIP) = NGUYÊN TẮC THIẾT KẾ      │");
Console.WriteLine("│     → Module cấp cao không phụ thuộc module cấp thấp      │");
Console.WriteLine("│     → Cả hai phụ thuộc vào ABSTRACTION (interface)         │");
Console.WriteLine("│     → DI là một CÁCH để THỰC HIỆN DIP                     │");
Console.WriteLine("│                                                             │");
Console.WriteLine("│  ⭐ DIP là NGUYÊN TẮC, DI là CÔNG CỤ để đạt được nó       │");
Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
Console.ResetColor();
Console.WriteLine();

// ================================================================
// DEMO 1: Vi phạm DIP (để so sánh)
// ================================================================
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("══════════════════════════════════════════════════");
Console.WriteLine("❌ DEMO 1: VI PHẠM DIP (code minh họa, không chạy)");
Console.WriteLine("══════════════════════════════════════════════════");
Console.ResetColor();
Console.WriteLine();
Console.WriteLine("  // ❌ OrderService phụ thuộc TRỰC TIẾP vào EmailService");
Console.WriteLine("  // → Module cấp cao phụ thuộc vào module cấp thấp!");
Console.WriteLine("  ");
Console.WriteLine("  class OrderService {");
Console.WriteLine("      private EmailService email = new EmailService(); // ❌ TIGHT COUPLING!");
Console.WriteLine("      private SqlRepository repo = new SqlRepository(); // ❌ TIGHT COUPLING!");
Console.WriteLine("  }");
Console.WriteLine();
Console.WriteLine("  ❌ Sơ đồ phụ thuộc (mũi tên = phụ thuộc vào):");
Console.WriteLine("  ");
Console.WriteLine("     [OrderService] ──────► [EmailService]");
Console.WriteLine("     (High-level)           (Low-level)");
Console.WriteLine("           │");
Console.WriteLine("           └──────────────► [SqlRepository]");
Console.WriteLine("                            (Low-level)");
Console.WriteLine();

// ================================================================
// DEMO 2: Tuân thủ DIP
// ================================================================
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("══════════════════════════════════════════════════");
Console.WriteLine("✅ DEMO 2: TUÂN THỦ DIP");
Console.WriteLine("══════════════════════════════════════════════════");
Console.ResetColor();
Console.WriteLine();
Console.WriteLine("  ✅ Sơ đồ phụ thuộc SAU KHI ÁP DỤNG DIP:");
Console.WriteLine("  ");
Console.WriteLine("     [OrderService]  ───►  [INotificationService]  ◄───  [EmailService]");
Console.WriteLine("     (High-level)          (Abstraction/Interface)       (Low-level)");
Console.WriteLine("           │                                              ");
Console.WriteLine("           └────────────►  [IOrderRepository]     ◄───  [SqlRepository]");
Console.WriteLine("                           (Abstraction/Interface)       (Low-level)");
Console.WriteLine("  ");
Console.WriteLine("  → EmailService giờ PHỤ THUỘC NGƯỢC lên INotificationService");
Console.WriteLine("  → Hướng phụ thuộc đã bị ĐẢO NGƯỢC (Inversion)!");
Console.WriteLine();

// ================================================================
// CHẠY THỬ: 3 cấu hình khác nhau, CÙNG OrderService
// ================================================================
Console.ForegroundColor = ConsoleColor.DarkCyan;
Console.WriteLine("══════════════════════════════════════════════════");
Console.WriteLine("🚀 CHẠY THỬ: 3 cấu hình khác nhau");
Console.WriteLine("══════════════════════════════════════════════════");
Console.ResetColor();
Console.WriteLine();

// --- Cấu hình 1: Email + SQL ---
Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("📦 Cấu hình 1: Email + SQL Server");
Console.ResetColor();
RunWithConfig<EmailNotificationService, SqlOrderRepository>();

// --- Cấu hình 2: SMS + MongoDB ---
Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("📦 Cấu hình 2: SMS + MongoDB");
Console.ResetColor();
RunWithConfig<SmsNotificationService, MongoOrderRepository>();

// --- Cấu hình 3: Push Notification + SQL ---
Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("📦 Cấu hình 3: Push Notification + SQL Server");
Console.ResetColor();
RunWithConfig<PushNotificationService, SqlOrderRepository>();

// ================================================================
// TỔNG KẾT
// ================================================================
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.WriteLine("📝 TỔNG KẾT - SỰ KHÁC BIỆT GIỮA 3 PROJECT:");
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.ResetColor();
Console.WriteLine();

Console.WriteLine("┌──────────────────┬────────────────────────────────────────────┐");
Console.WriteLine("│                  │ Mô tả                                     │");
Console.WriteLine("├──────────────────┼────────────────────────────────────────────┤");
Console.WriteLine("│ 1-NoDI           │ Dùng 'new' trực tiếp → Tight Coupling     │");
Console.WriteLine("│                  │ Không thể thay đổi, không thể test        │");
Console.WriteLine("├──────────────────┼────────────────────────────────────────────┤");
Console.WriteLine("│ 2-WithDI         │ Dùng DI Container + Interface             │");
Console.WriteLine("│                  │ Linh hoạt, dễ thay đổi implementation     │");
Console.WriteLine("├──────────────────┼────────────────────────────────────────────┤");
Console.WriteLine("│ 3-DIP            │ Áp dụng nguyên tắc Dependency Inversion   │");
Console.WriteLine("│                  │ High-level và Low-level đều phụ thuộc     │");
Console.WriteLine("│                  │ vào Abstraction → Dễ mở rộng, test, và   │");
Console.WriteLine("│                  │ bảo trì                                   │");
Console.WriteLine("└──────────────────┴────────────────────────────────────────────┘");
Console.WriteLine();

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("💡 MẸO NHỚ:");
Console.WriteLine("   • DI (Dependency Injection) = KỸ THUẬT truyền dependency từ ngoài vào");
Console.WriteLine("   • DIP (Dependency Inversion) = NGUYÊN TẮC thiết kế: phụ thuộc vào abstraction");
Console.WriteLine("   • DI là CÁCH THỰC HIỆN DIP");
Console.WriteLine("   • Interface/Abstract class là ABSTRACTION kết nối cả hai");
Console.ResetColor();

// ================================================================
// Helper method để tạo DI container và chạy
// ================================================================
void RunWithConfig<TNotification, TRepository>()
    where TNotification : class, INotificationService
    where TRepository : class, IOrderRepository
{
    var services = new ServiceCollection();
    services.AddTransient<INotificationService, TNotification>();
    services.AddTransient<IOrderRepository, TRepository>();
    services.AddTransient<IOrderService, OrderService>();
    
    var provider = services.BuildServiceProvider();
    var orderService = provider.GetRequiredService<IOrderService>();
    
    orderService.PlaceOrder("customer@example.com", "Laptop Dell XPS 15", 32000000);
}
