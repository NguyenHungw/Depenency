using System.Text;
using NoDI.Services;

// Cài đặt encoding UTF-8 để hiển thị tiếng Việt trên Console (tránh bị lỗi dấu ?)
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
Console.WriteLine("║     PROJECT 1: KHÔNG CÓ DEPENDENCY INJECTION                ║");
Console.WriteLine("║     (Tight Coupling - Liên kết chặt)                        ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
Console.WriteLine();

Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("⚠️  VẤN ĐỀ: OrderService TỰ TẠO EmailService và SqlOrderRepository");
Console.WriteLine("   bên trong nó bằng từ khóa 'new'. Điều này gây ra:");
Console.WriteLine("   1. Không thể thay thế Email bằng SMS");
Console.WriteLine("   2. Không thể thay SQL Server bằng MongoDB");
Console.WriteLine("   3. Không thể viết Unit Test");
Console.ResetColor();
Console.WriteLine();

// ================================================================
// Sử dụng OrderService - rất đơn giản nhưng KHÔNG LINH HOẠT
// ================================================================

var orderService = new OrderService(); // ← Cũng dùng "new" ở đây

// Đặt hàng 1
orderService.PlaceOrder(
    "hung@gmail.com",
    "Áo thun Uniqlo",
    399000
);

// Đặt hàng 2
orderService.PlaceOrder(
    "minh@gmail.com",
    "Giày Nike Air Max",
    2500000
);

// ================================================================
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.WriteLine("❌ GIỚI HẠN CỦA CÁCH NÀY:");
Console.WriteLine();
Console.WriteLine("   Giả sử bạn muốn gửi SMS thay vì Email?");
Console.WriteLine("   → Phải VÀO TRONG OrderService.cs và SỬA code!");
Console.WriteLine("   → Vi phạm nguyên tắc Open/Closed Principle");
Console.WriteLine();
Console.WriteLine("   Giả sử bạn muốn dùng MongoDB thay SQL Server?");
Console.WriteLine("   → Lại phải SỬA code OrderService.cs!");
Console.WriteLine();
Console.WriteLine("   Muốn test OrderService mà không gửi email thật?");
Console.WriteLine("   → KHÔNG THỂ! Vì EmailService được tạo cứng bên trong.");
Console.ResetColor();
Console.WriteLine();
Console.WriteLine("👉 Hãy chạy Project 2 (2-WithDI) để xem cách giải quyết!");
