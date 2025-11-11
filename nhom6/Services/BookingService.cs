using nhom6.Models;
using nhom6.Repositories1;

namespace nhom6.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IRoomTypeRepository _roomTypeRepository;
        private readonly ICustomerRepository _customerRepository;

        public BookingService(
            IBookingRepository bookingRepository,
            IRoomRepository roomRepository,
            IRoomTypeRepository roomTypeRepository,
            ICustomerRepository customerRepository)
        {
            _bookingRepository = bookingRepository;
            _roomRepository = roomRepository;
            _roomTypeRepository = roomTypeRepository;
            _customerRepository = customerRepository;
        }

        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            // Validate
            if (booking.CheckOutDate <= booking.CheckInDate)
                throw new InvalidOperationException("Ngày check-out phải sau ngày check-in");

            // Kiểm tra phòng có available không
            var isAvailable = await IsRoomAvailableAsync(booking.RoomId, booking.CheckInDate, booking.CheckOutDate);
            if (!isAvailable)
                throw new InvalidOperationException("Phòng không còn trống trong khoảng thời gian này");

            // Tính tổng tiền
            var room = await _roomRepository.GetByIdWithDetailsAsync(booking.RoomId);
            if (room == null)
                throw new InvalidOperationException("Không tìm thấy phòng");

            booking.TotalPrice = await CalculateTotalPriceAsync(room.RoomTypeId, booking.CheckInDate, booking.CheckOutDate);
            booking.BookingDate = DateTime.Now;
            booking.CreatedAt = DateTime.Now;
            booking.Status = BookingStatus.Pending;

            // Lưu booking
            await _bookingRepository.AddAsync(booking);
            await _bookingRepository.SaveChangesAsync();

            return booking;
        }

        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            return await _bookingRepository.GetByIdWithDetailsAsync(id);
        }

        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            return await _bookingRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsByCustomerAsync(int customerId)
        {
            return await _bookingRepository.GetByCustomerIdAsync(customerId);
        }

        public async Task<bool> UpdateBookingAsync(Booking booking)
        {
            // Validate
            if (booking.CheckOutDate <= booking.CheckInDate)
                throw new InvalidOperationException("Ngày check-out phải sau ngày check-in");

            // Nếu thay đổi phòng hoặc ngày, kiểm tra lại availability
            var existingBooking = await _bookingRepository.GetByIdAsync(booking.BookingId);
            if (existingBooking == null)
                return false;

            bool roomOrDateChanged =
                existingBooking.RoomId != booking.RoomId ||
                existingBooking.CheckInDate != booking.CheckInDate ||
                existingBooking.CheckOutDate != booking.CheckOutDate;

            if (roomOrDateChanged)
            {
                var isAvailable = await IsRoomAvailableAsync(
                    booking.RoomId,
                    booking.CheckInDate,
                    booking.CheckOutDate,
                    booking.BookingId);

                if (!isAvailable)
                    throw new InvalidOperationException("Phòng không còn trống trong khoảng thời gian này");

                // Tính lại tổng tiền
                var room = await _roomRepository.GetByIdWithDetailsAsync(booking.RoomId);
                if (room != null)
                {
                    booking.TotalPrice = await CalculateTotalPriceAsync(
                        room.RoomTypeId,
                        booking.CheckInDate,
                        booking.CheckOutDate);
                }
            }

            booking.UpdatedAt = DateTime.Now;
            _bookingRepository.Update(booking);
            await _bookingRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CancelBookingAsync(int bookingId, string reason)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                return false;

            // Chỉ có thể hủy booking chưa check-in
            if (booking.Status == BookingStatus.CheckedIn || booking.Status == BookingStatus.CheckedOut)
                throw new InvalidOperationException("Không thể hủy booking đã check-in hoặc check-out");

            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAt = DateTime.Now;
            booking.CancellationReason = reason;
            booking.UpdatedAt = DateTime.Now;

            _bookingRepository.Update(booking);
            await _bookingRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CheckInAsync(int bookingId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                return false;

            if (booking.Status != BookingStatus.Confirmed && booking.Status != BookingStatus.Deposited)
                throw new InvalidOperationException("Booking chưa được xác nhận");

            booking.Status = BookingStatus.CheckedIn;
            booking.CheckedInAt = DateTime.Now;
            booking.UpdatedAt = DateTime.Now;

            _bookingRepository.Update(booking);

            // Cập nhật trạng thái phòng
            var room = await _roomRepository.GetByIdAsync(booking.RoomId);
            if (room != null)
            {
                room.Status = RoomStatus.Occupied;
                _roomRepository.Update(room);
            }

            await _bookingRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CheckOutAsync(int bookingId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                return false;

            if (booking.Status != BookingStatus.CheckedIn)
                throw new InvalidOperationException("Booking chưa check-in");

            booking.Status = BookingStatus.CheckedOut;
            booking.CheckedOutAt = DateTime.Now;
            booking.UpdatedAt = DateTime.Now;

            _bookingRepository.Update(booking);

            // Cập nhật trạng thái phòng
            var room = await _roomRepository.GetByIdAsync(booking.RoomId);
            if (room != null)
            {
                room.Status = RoomStatus.Cleaning;
                _roomRepository.Update(room);
            }

            await _bookingRepository.SaveChangesAsync();

            return true;
        }

        public async Task<decimal> CalculateTotalPriceAsync(int roomTypeId, DateTime checkIn, DateTime checkOut)
        {
            var roomType = await _roomTypeRepository.GetByIdWithDetailsAsync(roomTypeId);
            if (roomType == null)
                throw new InvalidOperationException("Không tìm thấy loại phòng");

            int numberOfNights = (checkOut - checkIn).Days;
            if (numberOfNights <= 0)
                throw new InvalidOperationException("Số đêm phải lớn hơn 0");

            decimal totalPrice = 0;

            // Tính giá cho từng đêm
            for (int i = 0; i < numberOfNights; i++)
            {
                var currentDate = checkIn.AddDays(i);
                decimal priceForDay = roomType.BasePrice;

                // Kiểm tra có seasonal price không
                var seasonalPrice = roomType.SeasonalPrices
                    .Where(sp => sp.IsActive)
                    .Where(sp => currentDate >= sp.StartDate && currentDate <= sp.EndDate)
                    .OrderByDescending(sp => sp.Priority)
                    .FirstOrDefault();

                if (seasonalPrice != null)
                {
                    // Áp dụng điều chỉnh giá
                    switch (seasonalPrice.AdjustmentType)
                    {
                        case AdjustmentType.Percentage:
                            priceForDay += priceForDay * (seasonalPrice.AdjustmentValue / 100);
                            break;
                        case AdjustmentType.Fixed:
                            priceForDay += seasonalPrice.AdjustmentValue;
                            break;
                        case AdjustmentType.SpecialPrice:
                            priceForDay = seasonalPrice.AdjustmentValue;
                            break;
                    }
                }

                totalPrice += priceForDay;
            }

            return totalPrice;
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
        {
            return await _roomRepository.IsRoomAvailableAsync(roomId, checkIn, checkOut, excludeBookingId);
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(int roomTypeId, DateTime checkIn, DateTime checkOut)
        {
            return await _roomRepository.GetAvailableRoomsByTypeAsync(roomTypeId, checkIn, checkOut);
        }
    }
}
