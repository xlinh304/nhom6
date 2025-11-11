using nhom6.Models;

namespace nhom6.Services
{
    public interface IBookingService
    {
        Task<Booking> CreateBookingAsync(Booking booking);
        Task<Booking?> GetBookingByIdAsync(int id);
        Task<IEnumerable<Booking>> GetAllBookingsAsync();
        Task<IEnumerable<Booking>> GetBookingsByCustomerAsync(int customerId);
        Task<bool> UpdateBookingAsync(Booking booking);
        Task<bool> CancelBookingAsync(int bookingId, string reason);
        Task<bool> CheckInAsync(int bookingId);
        Task<bool> CheckOutAsync(int bookingId);
        Task<decimal> CalculateTotalPriceAsync(int roomTypeId, DateTime checkIn, DateTime checkOut);
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null);
        Task<IEnumerable<Room>> GetAvailableRoomsAsync(int roomTypeId, DateTime checkIn, DateTime checkOut);
    }
}
