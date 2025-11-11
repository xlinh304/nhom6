using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace nhom6.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RoomTypes",
                columns: table => new
                {
                    RoomTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    BedType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RoomSize = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Amenities = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes", x => x.RoomTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Role = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastLoginDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailedLoginAttempts = table.Column<int>(type: "int", nullable: false),
                    LockedUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "RoomImages",
                columns: table => new
                {
                    ImageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomTypeId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomImages", x => x.ImageId);
                    table.ForeignKey(
                        name: "FK_RoomImages_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "RoomTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    RoomId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RoomTypeId = table.Column<int>(type: "int", nullable: false),
                    FloorNumber = table.Column<int>(type: "int", nullable: false),
                    ViewType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.RoomId);
                    table.ForeignKey(
                        name: "FK_Rooms_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "RoomTypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SeasonalPrices",
                columns: table => new
                {
                    PriceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomTypeId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdjustmentType = table.Column<int>(type: "int", nullable: false),
                    AdjustmentValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MinNights = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeasonalPrices", x => x.PriceId);
                    table.CheckConstraint("CHK_SeasonalPrice_Dates", "[EndDate] >= [StartDate]");
                    table.ForeignKey(
                        name: "FK_SeasonalPrices_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "RoomTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    LogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RecordId = table.Column<int>(type: "int", nullable: true),
                    OldValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.LogId);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdentityCard = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: true),
                    Nationality = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                    table.ForeignKey(
                        name: "FK_Customers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "int", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DepositAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SpecialRequests = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CheckedInAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckedOutAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancellationReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.BookingId);
                    table.CheckConstraint("CHK_Booking_Dates", "[CheckOutDate] > [CheckInDate]");
                    table.ForeignKey(
                        name: "FK_Bookings_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "RoomId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    PaymentType = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PaidBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReceivedByUserId = table.Column<int>(type: "int", nullable: true),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.PaymentId);
                    table.ForeignKey(
                        name: "FK_Payments_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Payments_Users_ReceivedByUserId",
                        column: x => x.ReceivedByUserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    ReviewId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    OverallRating = table.Column<int>(type: "int", nullable: false),
                    Cleanliness = table.Column<int>(type: "int", nullable: true),
                    Service = table.Column<int>(type: "int", nullable: true),
                    Location = table.Column<int>(type: "int", nullable: true),
                    Value = table.Column<int>(type: "int", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false),
                    AdminReply = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReplyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.ReviewId);
                    table.ForeignKey(
                        name: "FK_Reviews_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CreatedAt", "DateOfBirth", "Email", "FullName", "Gender", "IdentityCard", "Nationality", "Notes", "Phone", "UserId" },
                values: new object[,]
                {
                    { 1, "123 Đường ABC, Quận 1, TP.HCM", new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8155), new DateTime(1990, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "nguyenvanan@email.com", "Nguyễn Văn An", 0, "001234567890", "Việt Nam", null, "0912345678", null },
                    { 2, "456 Đường XYZ, Quận 3, TP.HCM", new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8159), new DateTime(1985, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "tranthibinh@email.com", "Trần Thị Bình", 1, "001234567891", "Việt Nam", null, "0923456789", null },
                    { 3, "New York, USA", new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8163), new DateTime(1988, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "johnsmith@email.com", "John Smith", 0, "PASSPORT123456", "USA", null, "0934567890", null }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "RoomTypeId", "Amenities", "BasePrice", "BedType", "Capacity", "CreatedAt", "Description", "IsActive", "PrimaryImageUrl", "RoomSize", "TypeName" },
                values: new object[,]
                {
                    { 1, "WiFi miễn phí, TV LCD 32 inch, Điều hòa, Tủ lạnh mini, Bàn làm việc, Tủ quần áo", 500000m, "Single Bed", 1, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7888), "Phòng đơn tiêu chuẩn, phù hợp cho 1 người. Thiết kế đơn giản, đầy đủ tiện nghi cơ bản.", true, "/images/rooms/standard-single.jpg", 20m, "Standard Single" },
                    { 2, "WiFi miễn phí, TV LCD 40 inch, Điều hòa, Tủ lạnh mini, Bàn làm việc, Tủ quần áo, Két sắt", 700000m, "Double Bed", 2, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7893), "Phòng đôi tiêu chuẩn với giường đôi, phù hợp cho cặp đôi hoặc 2 người.", true, "/images/rooms/standard-double.jpg", 25m, "Standard Double" },
                    { 3, "WiFi cao tốc, TV LCD 50 inch, Điều hòa, Tủ lạnh, Ban công, Máy pha cà phê, Két sắt, Bàn làm việc", 1000000m, "King Size Bed", 2, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7896), "Phòng đôi cao cấp với view đẹp, không gian rộng rãi và tiện nghi hiện đại.", true, "/images/rooms/deluxe-double.jpg", 30m, "Deluxe Double" },
                    { 4, "WiFi cao tốc, TV LCD 55 inch, Điều hòa, Tủ lạnh, Phòng khách riêng, Ban công, Máy pha cà phê, Bồn tắm, Két sắt", 1500000m, "King Size Bed + Sofa Bed", 3, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7900), "Phòng Suite sang trọng với phòng khách riêng, phù hợp cho gia đình hoặc nhóm 3 người.", true, "/images/rooms/suite.jpg", 45m, "Suite" },
                    { 5, "WiFi cao tốc, TV OLED 65 inch, Điều hòa thông minh, Tủ lạnh, Minibar, 2 Ban công, Máy pha cà phê Nespresso, Bồn tắm Jacuzzi, Phòng khách, Két sắt điện tử", 2500000m, "King Size Bed + 2 Single Beds", 4, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7904), "Phòng VIP đẳng cấp nhất với thiết kế xa hoa, view panorama và dịch vụ 5 sao.", true, "/images/rooms/vip-suite.jpg", 60m, "VIP Suite" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "Email", "FailedLoginAttempts", "FullName", "IsActive", "LastLoginDate", "LockedUntil", "PasswordHash", "Phone", "Role", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7693), "admin@hotel.com", 0, "Quản Trị Viên", true, null, null, "0e7517141fb53f21ee439b355b5a1d0a", "0901234567", 0, null, "admin" },
                    { 2, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7718), "manager@hotel.com", 0, "Nguyễn Văn Quản Lý", true, null, null, "1cec1eaf31a5c7d518b21634670f3054", "0902345678", 1, null, "manager" },
                    { 3, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7736), "receptionist@hotel.com", 0, "Trần Thị Lễ Tân", true, null, null, "c1ac1e05cd936097f688fe685bd9cb73", "0903456789", 2, null, "receptionist" }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "RoomId", "CreatedAt", "FloorNumber", "Notes", "RoomNumber", "RoomTypeId", "Status", "ViewType" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7953), 1, null, "101", 1, 0, "City View" },
                    { 2, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7959), 1, null, "102", 1, 0, "City View" },
                    { 3, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7962), 1, null, "103", 1, 0, "City View" },
                    { 4, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7964), 1, null, "104", 1, 0, "City View" },
                    { 5, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(7966), 1, null, "105", 1, 0, "City View" },
                    { 6, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8022), 2, null, "201", 2, 0, "City View" },
                    { 7, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8025), 2, null, "202", 2, 0, "City View" },
                    { 8, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8027), 2, null, "203", 2, 0, "City View" },
                    { 9, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8029), 2, null, "204", 2, 0, "City View" },
                    { 10, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8032), 2, null, "205", 2, 0, "City View" },
                    { 11, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8034), 2, null, "206", 2, 0, "Garden View" },
                    { 12, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8036), 2, null, "207", 2, 0, "Garden View" },
                    { 13, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8037), 2, null, "208", 2, 0, "Garden View" },
                    { 14, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8039), 2, null, "209", 2, 0, "Garden View" },
                    { 15, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8043), 2, null, "2010", 2, 0, "Garden View" },
                    { 16, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8047), 3, null, "301", 3, 0, "Sea View" },
                    { 17, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8050), 3, null, "302", 3, 0, "Sea View" },
                    { 18, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8053), 3, null, "303", 3, 0, "Sea View" },
                    { 19, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8055), 3, null, "304", 3, 0, "Sea View" },
                    { 20, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8057), 3, null, "305", 3, 0, "Garden View" },
                    { 21, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8058), 3, null, "306", 3, 0, "Garden View" },
                    { 22, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8060), 3, null, "307", 3, 0, "Garden View" },
                    { 23, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8061), 3, null, "308", 3, 0, "Garden View" },
                    { 24, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8064), 4, null, "401", 4, 0, "Sea View" },
                    { 25, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8067), 4, null, "402", 4, 0, "Sea View" },
                    { 26, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8068), 4, null, "403", 4, 0, "Sea View" },
                    { 27, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8070), 4, null, "404", 4, 0, "Sea View" },
                    { 28, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8071), 4, null, "405", 4, 0, "Sea View" },
                    { 29, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8074), 5, null, "501", 5, 0, "Panorama Sea View" },
                    { 30, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8076), 5, null, "502", 5, 0, "Panorama Sea View" },
                    { 31, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8078), 5, null, "503", 5, 0, "Panorama Sea View" }
                });

            migrationBuilder.InsertData(
                table: "SeasonalPrices",
                columns: new[] { "PriceId", "AdjustmentType", "AdjustmentValue", "CreatedAt", "Description", "EndDate", "IsActive", "MinNights", "Priority", "RoomTypeId", "StartDate" },
                values: new object[,]
                {
                    { 1, 0, 50m, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8188), "Giá Tết Nguyên Đán 2025", new DateTime(2025, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 1, 1, new DateTime(2025, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 0, 50m, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8193), "Giá Tết Nguyên Đán 2025", new DateTime(2025, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 1, 2, new DateTime(2025, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 0, 30m, new DateTime(2025, 11, 5, 9, 30, 46, 449, DateTimeKind.Local).AddTicks(8196), "Giá lễ 30/4 - 1/5", new DateTime(2025, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 1, 3, new DateTime(2025, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CheckInDate_CheckOutDate",
                table: "Bookings",
                columns: new[] { "CheckInDate", "CheckOutDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CreatedByUserId",
                table: "Bookings",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CustomerId",
                table: "Bookings",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId",
                table: "Bookings",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Status",
                table: "Bookings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Phone",
                table: "Customers",
                column: "Phone");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_UserId",
                table: "Customers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_BookingId",
                table: "Payments",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_PaymentDate",
                table: "Payments",
                column: "PaymentDate");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ReceivedByUserId",
                table: "Payments",
                column: "ReceivedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_BookingId",
                table: "Reviews",
                column: "BookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_CustomerId",
                table: "Reviews",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomImages_RoomTypeId",
                table: "RoomImages",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomNumber",
                table: "Rooms",
                column: "RoomNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomTypeId",
                table: "Rooms",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_Status",
                table: "Rooms",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SeasonalPrices_RoomTypeId",
                table: "SeasonalPrices",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SeasonalPrices_StartDate_EndDate",
                table: "SeasonalPrices",
                columns: new[] { "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "RoomImages");

            migrationBuilder.DropTable(
                name: "SeasonalPrices");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "RoomTypes");
        }
    }
}
