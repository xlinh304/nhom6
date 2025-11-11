namespace nhom6.Models
{
    public enum RoomStatus
    {
        Available,      // Phòng trống, sẵn sàng
        Occupied,       // Đang có khách ở
        Maintenance,    // Đang bảo trì
        Cleaning,       // Đang dọn dẹp
        OutOfService    // Tạm ngừng hoạt động
    }

    public enum BookingStatus
    {
        Pending,        // Chờ xác nhận
        Confirmed,      // Đã xác nhận
        Deposited,      // Đã đặt cọc
        CheckedIn,      // Đã nhận phòng
        CheckedOut,     // Đã trả phòng
        Cancelled,      // Đã hủy
        NoShow          // Không đến
    }

    public enum PaymentStatus
    {
        Pending,        // Chờ thanh toán
        Completed,      // Đã thanh toán
        Failed,         // Thất bại
        Refunded,       // Đã hoàn tiền
        PartialRefund   // Hoàn một phần
    }

    public enum PaymentMethod
    {
        Cash,
        CreditCard,
        BankTransfer,
        Momo,
        VNPay,
        Other
    }

    public enum PaymentType
    {
        Deposit,        // Đặt cọc
        FullPayment,    // Thanh toán đầy đủ
        PartialPayment, // Thanh toán một phần
        Refund,         // Hoàn tiền
        Penalty         // Phạt
    }

    public enum UserRole
    {
        Admin,
        Manager,
        Receptionist
    }

    public enum Gender
    {
        Male,
        Female,
        Other
    }

    public enum AdjustmentType
    {
        Percentage,     // Điều chỉnh theo %
        Fixed,          // Điều chỉnh cố định
        SpecialPrice    // Giá đặc biệt
    }

    public enum LogAction
    {
        Login,
        Logout,
        Create,
        Update,
        Delete,
        View,
        Export
    }
}
