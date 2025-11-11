using Microsoft.EntityFrameworkCore;
using nhom6.Models;
using System.Security.Cryptography;
using System.Text;

namespace nhom6.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets - Đại diện cho các bảng
        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<RoomImage> RoomImages { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<SeasonalPrice> SeasonalPrices { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============= CẤU HÌNH RELATIONSHIPS =============

            // User -> Booking (1-N)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.CreatedByUser)
                .WithMany(u => u.CreatedBookings)
                .HasForeignKey(b => b.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // User -> Payment (1-N)
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.ReceivedByUser)
                .WithMany(u => u.ReceivedPayments)
                .HasForeignKey(p => p.ReceivedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Customer -> User (N-1, optional)
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Customer -> Booking (1-N)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Customer -> Review (1-N)
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Customer)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // RoomType -> Room (1-N)
            modelBuilder.Entity<Room>()
                .HasOne(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // RoomType -> RoomImage (1-N)
            modelBuilder.Entity<RoomImage>()
                .HasOne(ri => ri.RoomType)
                .WithMany(rt => rt.RoomImages)
                .HasForeignKey(ri => ri.RoomTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            // RoomType -> SeasonalPrice (1-N)
            modelBuilder.Entity<SeasonalPrice>()
                .HasOne(sp => sp.RoomType)
                .WithMany(rt => rt.SeasonalPrices)
                .HasForeignKey(sp => sp.RoomTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Room -> Booking (1-N)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking -> Payment (1-N)
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithMany(b => b.Payments)
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // Booking -> Review (1-1)
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Booking)
                .WithOne(b => b.Review)
                .HasForeignKey<Review>(r => r.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // User -> AuditLog (1-N)
            modelBuilder.Entity<AuditLog>()
                .HasOne(al => al.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(al => al.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ============= INDEXES =============

            // Users
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Customers
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email);

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Phone);

            // Rooms
            modelBuilder.Entity<Room>()
                .HasIndex(r => r.RoomNumber)
                .IsUnique();

            modelBuilder.Entity<Room>()
                .HasIndex(r => r.Status);

            // Bookings
            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.CheckInDate, b.CheckOutDate });

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.Status);

            // Payments
            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.CustomerId);

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.BookingId);

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.PaymentDate);

            // SeasonalPrices
            modelBuilder.Entity<SeasonalPrice>()
                .HasIndex(sp => new { sp.StartDate, sp.EndDate });

            // ============= CONSTRAINTS =============

            // Check-out phải sau check-in
            modelBuilder.Entity<Booking>()
                .ToTable(t => t.HasCheckConstraint(
                    "CHK_Booking_Dates",
                    "[CheckOutDate] > [CheckInDate]"
                ));

            // SeasonalPrice: EndDate >= StartDate
            modelBuilder.Entity<SeasonalPrice>()
                .ToTable(t => t.HasCheckConstraint(
                    "CHK_SeasonalPrice_Dates",
                    "[EndDate] >= [StartDate]"
                ));

            

            // ============= SEED DATA =============
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // ========== 1. SEED USERS (Admin, Manager, Receptionist) ==========
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Username = "admin",
                    PasswordHash = HashPassword("Admin@123"),
                    FullName = "Quản Trị Viên",
                    Email = "admin@hotel.com",
                    Phone = "0901234567",
                    Role = UserRole.Admin,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new User
                {
                    UserId = 2,
                    Username = "manager",
                    PasswordHash = HashPassword("Manager@123"),
                    FullName = "Nguyễn Văn Quản Lý",
                    Email = "manager@hotel.com",
                    Phone = "0902345678",
                    Role = UserRole.Manager,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new User
                {
                    UserId = 3,
                    Username = "receptionist",
                    PasswordHash = HashPassword("Receptionist@123"),
                    FullName = "Trần Thị Lễ Tân",
                    Email = "receptionist@hotel.com",
                    Phone = "0903456789",
                    Role = UserRole.Receptionist,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            );

            // ========== 2. SEED ROOM TYPES ==========
            modelBuilder.Entity<RoomType>().HasData(
                new RoomType
                {
                    RoomTypeId = 1,
                    TypeName = "Standard Single",
                    Description = "Phòng đơn tiêu chuẩn, phù hợp cho 1 người. Thiết kế đơn giản, đầy đủ tiện nghi cơ bản.",
                    BasePrice = 500000,
                    Capacity = 1,
                    BedType = "Single Bed",
                    RoomSize = 20,
                    Amenities = "WiFi miễn phí, TV LCD 32 inch, Điều hòa, Tủ lạnh mini, Bàn làm việc, Tủ quần áo",
                    PrimaryImageUrl = "/images/rooms/standard-single.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new RoomType
                {
                    RoomTypeId = 2,
                    TypeName = "Standard Double",
                    Description = "Phòng đôi tiêu chuẩn với giường đôi, phù hợp cho cặp đôi hoặc 2 người.",
                    BasePrice = 700000,
                    Capacity = 2,
                    BedType = "Double Bed",
                    RoomSize = 25,
                    Amenities = "WiFi miễn phí, TV LCD 40 inch, Điều hòa, Tủ lạnh mini, Bàn làm việc, Tủ quần áo, Két sắt",
                    PrimaryImageUrl = "/images/rooms/standard-double.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new RoomType
                {
                    RoomTypeId = 3,
                    TypeName = "Deluxe Double",
                    Description = "Phòng đôi cao cấp với view đẹp, không gian rộng rãi và tiện nghi hiện đại.",
                    BasePrice = 1000000,
                    Capacity = 2,
                    BedType = "King Size Bed",
                    RoomSize = 30,
                    Amenities = "WiFi cao tốc, TV LCD 50 inch, Điều hòa, Tủ lạnh, Ban công, Máy pha cà phê, Két sắt, Bàn làm việc",
                    PrimaryImageUrl = "/images/rooms/deluxe-double.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new RoomType
                {
                    RoomTypeId = 4,
                    TypeName = "Suite",
                    Description = "Phòng Suite sang trọng với phòng khách riêng, phù hợp cho gia đình hoặc nhóm 3 người.",
                    BasePrice = 1500000,
                    Capacity = 3,
                    BedType = "King Size Bed + Sofa Bed",
                    RoomSize = 45,
                    Amenities = "WiFi cao tốc, TV LCD 55 inch, Điều hòa, Tủ lạnh, Phòng khách riêng, Ban công, Máy pha cà phê, Bồn tắm, Két sắt",
                    PrimaryImageUrl = "/images/rooms/suite.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new RoomType
                {
                    RoomTypeId = 5,
                    TypeName = "VIP Suite",
                    Description = "Phòng VIP đẳng cấp nhất với thiết kế xa hoa, view panorama và dịch vụ 5 sao.",
                    BasePrice = 2500000,
                    Capacity = 4,
                    BedType = "King Size Bed + 2 Single Beds",
                    RoomSize = 60,
                    Amenities = "WiFi cao tốc, TV OLED 65 inch, Điều hòa thông minh, Tủ lạnh, Minibar, 2 Ban công, Máy pha cà phê Nespresso, Bồn tắm Jacuzzi, Phòng khách, Két sắt điện tử",
                    PrimaryImageUrl = "/images/rooms/vip-suite.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            );

            // ========== 3. SEED ROOMS (31 phòng) ==========
            var rooms = new List<Room>();
            int roomId = 1;

            // Tầng 1: Standard Single (101-105)
            for (int i = 1; i <= 5; i++)
            {
                rooms.Add(new Room
                {
                    RoomId = roomId++,
                    RoomNumber = $"10{i}",
                    RoomTypeId = 1,
                    FloorNumber = 1,
                    ViewType = "City View",
                    Status = RoomStatus.Available,
                    CreatedAt = DateTime.Now
                });
            }

            // Tầng 2: Standard Double (201-210)
            for (int i = 1; i <= 10; i++)
            {
                rooms.Add(new Room
                {
                    RoomId = roomId++,
                    RoomNumber = $"20{i}",
                    RoomTypeId = 2,
                    FloorNumber = 2,
                    ViewType = i <= 5 ? "City View" : "Garden View",
                    Status = RoomStatus.Available,
                    CreatedAt = DateTime.Now
                });
            }

            // Tầng 3: Deluxe Double (301-308)
            for (int i = 1; i <= 8; i++)
            {
                rooms.Add(new Room
                {
                    RoomId = roomId++,
                    RoomNumber = $"30{i}",
                    RoomTypeId = 3,
                    FloorNumber = 3,
                    ViewType = i <= 4 ? "Sea View" : "Garden View",
                    Status = RoomStatus.Available,
                    CreatedAt = DateTime.Now
                });
            }

            // Tầng 4: Suite (401-405)
            for (int i = 1; i <= 5; i++)
            {
                rooms.Add(new Room
                {
                    RoomId = roomId++,
                    RoomNumber = $"40{i}",
                    RoomTypeId = 4,
                    FloorNumber = 4,
                    ViewType = "Sea View",
                    Status = RoomStatus.Available,
                    CreatedAt = DateTime.Now
                });
            }

            // Tầng 5: VIP Suite (501-503)
            for (int i = 1; i <= 3; i++)
            {
                rooms.Add(new Room
                {
                    RoomId = roomId++,
                    RoomNumber = $"50{i}",
                    RoomTypeId = 5,
                    FloorNumber = 5,
                    ViewType = "Panorama Sea View",
                    Status = RoomStatus.Available,
                    CreatedAt = DateTime.Now
                });
            }

            modelBuilder.Entity<Room>().HasData(rooms);

            // ========== 4. SEED CUSTOMERS (Mẫu) ==========
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    CustomerId = 1,
                    FullName = "Nguyễn Văn An",
                    Email = "nguyenvanan@email.com",
                    Phone = "0912345678",
                    IdentityCard = "001234567890",
                    Address = "123 Đường ABC, Quận 1, TP.HCM",
                    DateOfBirth = new DateTime(1990, 5, 15),
                    Gender = Gender.Male,
                    Nationality = "Việt Nam",
                    CreatedAt = DateTime.Now
                },
                new Customer
                {
                    CustomerId = 2,
                    FullName = "Trần Thị Bình",
                    Email = "tranthibinh@email.com",
                    Phone = "0923456789",
                    IdentityCard = "001234567891",
                    Address = "456 Đường XYZ, Quận 3, TP.HCM",
                    DateOfBirth = new DateTime(1985, 8, 20),
                    Gender = Gender.Female,
                    Nationality = "Việt Nam",
                    CreatedAt = DateTime.Now
                },
                new Customer
                {
                    CustomerId = 3,
                    FullName = "John Smith",
                    Email = "johnsmith@email.com",
                    Phone = "0934567890",
                    IdentityCard = "PASSPORT123456",
                    Address = "New York, USA",
                    DateOfBirth = new DateTime(1988, 3, 10),
                    Gender = Gender.Male,
                    Nationality = "USA",
                    CreatedAt = DateTime.Now
                }
            );

            // ========== 5. SEED SEASONAL PRICES (Giá Tết) ==========
            modelBuilder.Entity<SeasonalPrice>().HasData(
                // Tết Nguyên Đán 2025 (28/1 - 3/2)
                new SeasonalPrice
                {
                    PriceId = 1,
                    RoomTypeId = 1, // Standard Single
                    StartDate = new DateTime(2025, 1, 28),
                    EndDate = new DateTime(2025, 2, 3),
                    AdjustmentType = AdjustmentType.Percentage,
                    AdjustmentValue = 50, // +50%
                    MinNights = 2,
                    Priority = 1,
                    Description = "Giá Tết Nguyên Đán 2025",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new SeasonalPrice
                {
                    PriceId = 2,
                    RoomTypeId = 2, // Standard Double
                    StartDate = new DateTime(2025, 1, 28),
                    EndDate = new DateTime(2025, 2, 3),
                    AdjustmentType = AdjustmentType.Percentage,
                    AdjustmentValue = 50,
                    MinNights = 2,
                    Priority = 1,
                    Description = "Giá Tết Nguyên Đán 2025",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                // Lễ 30/4
                new SeasonalPrice
                {
                    PriceId = 3,
                    RoomTypeId = 3, // Deluxe
                    StartDate = new DateTime(2025, 4, 29),
                    EndDate = new DateTime(2025, 5, 2),
                    AdjustmentType = AdjustmentType.Percentage,
                    AdjustmentValue = 30, // +30%
                    MinNights = 1,
                    Priority = 1,
                    Description = "Giá lễ 30/4 - 1/5",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            );
        }

        // Helper method để hash password (MD5 - chỉ dùng cho demo)
        // Trong production nên dùng BCrypt hoặc ASP.NET Identity
        private string HashPassword(string password)
        {
            using (var md5 = MD5.Create())
            {
                var inputBytes = Encoding.UTF8.GetBytes(password);
                var hashBytes = md5.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes).ToLower();
            }
        }
    }
}
