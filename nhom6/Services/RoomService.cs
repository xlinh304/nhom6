using nhom6.Models;
using nhom6.Repositories1;

namespace nhom6.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomTypeRepository _roomTypeRepository;
        private readonly IRoomRepository _roomRepository;

        public RoomService(IRoomTypeRepository roomTypeRepository, IRoomRepository roomRepository)
        {
            _roomTypeRepository = roomTypeRepository;
            _roomRepository = roomRepository;
        }

        // ========== ROOM TYPES ==========

        public async Task<IEnumerable<RoomType>> GetAllRoomTypesAsync()
        {
            return await _roomTypeRepository.GetAllAsync();
        }

        public async Task<IEnumerable<RoomType>> GetActiveRoomTypesAsync()
        {
            return await _roomTypeRepository.GetActiveRoomTypesAsync();
        }

        public async Task<RoomType?> GetRoomTypeByIdAsync(int id)
        {
            return await _roomTypeRepository.GetByIdWithDetailsAsync(id);
        }

        public async Task<RoomType> CreateRoomTypeAsync(RoomType roomType)
        {
            roomType.CreatedAt = DateTime.Now;
            await _roomTypeRepository.AddAsync(roomType);
            await _roomTypeRepository.SaveChangesAsync();
            return roomType;
        }

        // ✅ FIX: Update RoomType - Copy values to tracked entity
        public async Task<bool> UpdateRoomTypeAsync(RoomType roomType)
        {
            // Load entity đang được track từ DB
            var existing = await _roomTypeRepository.GetByIdAsync(roomType.RoomTypeId);
            if (existing == null)
                return false;

            // Cập nhật từng thuộc tính vào entity đã được track
            existing.TypeName = roomType.TypeName;
            existing.Description = roomType.Description;
            existing.BasePrice = roomType.BasePrice;
            existing.Capacity = roomType.Capacity;
            existing.BedType = roomType.BedType;
            existing.RoomSize = roomType.RoomSize;
            existing.Amenities = roomType.Amenities;
            existing.PrimaryImageUrl = roomType.PrimaryImageUrl;
            existing.IsActive = roomType.IsActive;
            // Giữ nguyên CreatedAt

            // EF tự động detect changes trên entity đã track
            await _roomTypeRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteRoomTypeAsync(int id)
        {
            var roomType = await _roomTypeRepository.GetByIdAsync(id);
            if (roomType == null)
                return false;

            // Soft delete - chỉ set IsActive = false
            roomType.IsActive = false;
            _roomTypeRepository.Update(roomType);
            await _roomTypeRepository.SaveChangesAsync();
            return true;
        }

        // ========== ROOMS ==========

        public async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            return await _roomRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync()
        {
            return await _roomRepository.GetAvailableRoomsAsync();
        }

        public async Task<IEnumerable<Room>> GetRoomsByTypeAsync(int roomTypeId)
        {
            return await _roomRepository.GetRoomsByTypeAsync(roomTypeId);
        }

        public async Task<IEnumerable<Room>> GetRoomsByFloorAsync(int floor)
        {
            return await _roomRepository.GetRoomsByFloorAsync(floor);
        }

        public async Task<Room?> GetRoomByIdAsync(int id)
        {
            return await _roomRepository.GetByIdWithDetailsAsync(id);
        }

        public async Task<Room?> GetRoomByNumberAsync(string roomNumber)
        {
            return await _roomRepository.GetByRoomNumberAsync(roomNumber);
        }

        public async Task<Room> CreateRoomAsync(Room room)
        {
            // Kiểm tra số phòng đã tồn tại
            var existing = await _roomRepository.GetByRoomNumberAsync(room.RoomNumber);
            if (existing != null)
                throw new InvalidOperationException($"Số phòng {room.RoomNumber} đã tồn tại");

            room.CreatedAt = DateTime.Now;
            room.Status = RoomStatus.Available;

            await _roomRepository.AddAsync(room);
            await _roomRepository.SaveChangesAsync();
            return room;
        }

        // ✅ ĐÚNG: Update Room - Bạn đã làm đúng rồi!
        public async Task<bool> UpdateRoomAsync(Room room)
        {
            var existing = await _roomRepository.GetByIdAsync(room.RoomId);
            if (existing == null)
                return false;

            // Kiểm tra số phòng có bị trùng không (trừ chính nó)
            if (existing.RoomNumber != room.RoomNumber)
            {
                var duplicate = await _roomRepository.GetByRoomNumberAsync(room.RoomNumber);
                if (duplicate != null && duplicate.RoomId != room.RoomId)
                    throw new InvalidOperationException($"Số phòng {room.RoomNumber} đã tồn tại");
            }

            // Cập nhật trực tiếp trên entity đã được track
            existing.RoomNumber = room.RoomNumber;
            existing.FloorNumber = room.FloorNumber;
            existing.RoomTypeId = room.RoomTypeId;
            existing.ViewType = room.ViewType;
            existing.Status = room.Status;
            existing.Notes = room.Notes;
            // Giữ nguyên CreatedAt

            // EF tự động detect changes, không cần gọi Update()
            await _roomRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null)
                return false;

            // Không xóa nếu phòng đang được sử dụng
            if (room.Status == RoomStatus.Occupied)
                throw new InvalidOperationException("Không thể xóa phòng đang có khách");

            _roomRepository.Delete(room);
            await _roomRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateRoomStatusAsync(int roomId, RoomStatus status)
        {
            var room = await _roomRepository.GetByIdAsync(roomId);
            if (room == null)
                return false;

            room.Status = status;
            // Không cần gọi Update() vì entity đã được track
            await _roomRepository.SaveChangesAsync();
            return true;
        }

        // ========== SEARCH & FILTER ==========

        public async Task<IEnumerable<RoomType>> SearchAvailableRoomTypesAsync(DateTime checkIn, DateTime checkOut, int? capacity = null)
        {
            var availableRoomTypes = await _roomTypeRepository.GetAvailableRoomTypesAsync(checkIn, checkOut);

            if (capacity.HasValue)
            {
                availableRoomTypes = availableRoomTypes.Where(rt => rt.Capacity >= capacity.Value);
            }

            return availableRoomTypes;
        }
    }
}