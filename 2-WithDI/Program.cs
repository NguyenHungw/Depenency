using System.Text;
using Microsoft.Extensions.DependencyInjection;
using WithDI.Interfaces;
using WithDI.Services;

// Cài đặt encoding UTF-8 để hiển thị tiếng Việt trên Console (tránh bị lỗi dấu ?)
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
Console.WriteLine("║     PROJECT 2: CÓ DEPENDENCY INJECTION                      ║");
Console.WriteLine("║     (Loose Coupling - Liên kết lỏng)                        ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
Console.WriteLine();

// ================================================================
// PHẦN 1: Dùng DI Container - Gửi Email + Lưu SQL Server
// ================================================================
Console.ForegroundColor = ConsoleColor.DarkCyan;
Console.WriteLine("══════════════════════════════════════════════════");
Console.WriteLine("📦 PHẦN 1: Đăng ký dùng Email + SQL Server");
Console.WriteLine("══════════════════════════════════════════════════");
Console.ResetColor();
Console.WriteLine();

// Tạo DI Container và đăng ký services
var services1 = new ServiceCollection();

// ✅ Đăng ký: "Khi ai đó cần INotificationService, hãy cho họ EmailNotificationService"
services1.AddTransient<INotificationService, EmailNotificationService>();

// ✅ Đăng ký: "Khi ai đó cần IOrderRepository, hãy cho họ SqlOrderRepository"
services1.AddTransient<IOrderRepository, SqlOrderRepository>();

// ✅ Đăng ký OrderService
services1.AddTransient<OrderService>();

// Build container
var provider1 = services1.BuildServiceProvider();

// ✅ Lấy OrderService từ container - Container tự động inject dependencies!
var orderService1 = provider1.GetRequiredService<OrderService>();

orderService1.PlaceOrder("hung@gmail.com", "Áo thun Uniqlo", 399000);

// ================================================================
// PHẦN 2: CHỈ CẦN THAY ĐỔI ĐĂNG KÝ → Đổi sang SMS + MongoDB
// KHÔNG CẦN SỬA BẤT KỲ DÒNG CODE NÀO TRONG OrderService!
// ================================================================
Console.ForegroundColor = ConsoleColor.DarkCyan;
Console.WriteLine("══════════════════════════════════════════════════");
Console.WriteLine("📦 PHẦN 2: Đổi sang SMS + MongoDB (KHÔNG sửa OrderService!)");
Console.WriteLine("══════════════════════════════════════════════════");
Console.ResetColor();
Console.WriteLine();

var services2 = new ServiceCollection();

// ✅ Chỉ thay đổi ở ĐÂY - đăng ký class khác cho cùng interface!
services2.AddTransient<INotificationService, SmsNotificationService>();  // ← Đổi Email → SMS
services2.AddTransient<IOrderRepository, MongoOrderRepository>();         // ← Đổi SQL → MongoDB
services2.AddTransient<OrderService>();

var provider2 = services2.BuildServiceProvider();
var orderService2 = provider2.GetRequiredService<OrderService>();

// ✅ CÙNG OrderService.PlaceOrder() - nhưng giờ dùng SMS và MongoDB!
orderService2.PlaceOrder("0901234567", "Giày Nike Air Max", 2500000);

// ================================================================
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.WriteLine("✅ ƯU ĐIỂM CỦA DEPENDENCY INJECTION:");
Console.WriteLine();
Console.WriteLine("   1. OrderService KHÔNG THAY ĐỔI gì cả!");
Console.WriteLine("      → Chỉ thay đổi cách đăng ký trong DI Container");
Console.WriteLine();
Console.WriteLine("   2. Dễ dàng hoán đổi: Email ↔ SMS, SQL ↔ MongoDB");
Console.WriteLine("      → Chỉ cần tạo class mới implement interface");
Console.WriteLine();
Console.WriteLine("   3. Dễ test: Có thể tạo MockNotificationService để test");
Console.WriteLine("      → Không cần gửi email/SMS thật khi test");
Console.ResetColor();
Console.WriteLine();
Console.WriteLine("👉 Hãy chạy Project 3 (3-DependencyInversion) để hiểu DIP!");
