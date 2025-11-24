
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using nhom6.Models;
    using nhom6.Repositories1;
    using nhom6.Services;

    namespace nhom6.Controllers
    {
        public class RoomController : BaseController
        {
            private readonly IRoomService _roomService;
            private readonly IRoomTypeRepository _roomTypeRepository;

            public RoomController(IRoomService roomService, IRoomTypeRepository roomTypeRepository)
            {
                _roomService = roomService;
                _roomTypeRepository = roomTypeRepository;
            }

            // GET: /Room
            public async Task<IActionResult> Index(int? floor, int? roomTypeId, RoomStatus? status)
            {
                var rooms = await _roomService.GetAllRoomsAsync();

                // Lọc theo tầng
                if (floor.HasValue)
                {
                    rooms = rooms.Where(r => r.FloorNumber == floor.Value);
                }

                // Lọc theo loại phòng
                if (roomTypeId.HasValue)
                {
                    rooms = rooms.Where(r => r.RoomTypeId == roomTypeId.Value);
                }

                // Lọc theo trạng thái
                if (status.HasValue)
                {
                    rooms = rooms.Where(r => r.Status == status.Value);
                }

                // Dữ liệu cho filter
                ViewBag.RoomTypes = await _roomTypeRepository.GetAllAsync();
                ViewBag.SelectedFloor = floor;
                ViewBag.SelectedRoomType = roomTypeId;
                ViewBag.SelectedStatus = status;

                return View(rooms);
            }

            // GET: /Room/Details/5
            public async Task<IActionResult> Details(int id)
            {
                var room = await _roomService.GetRoomByIdAsync(id);
                if (room == null)
                {
                    ShowErrorMessage("Không tìm thấy phòng");
                    return RedirectToAction(nameof(Index));
                }

                return View(room);
            }

            // GET: /Room/Create
            public async Task<IActionResult> Create()
            {
                if (!IsAdmin && !IsManager)
                {
                    ShowErrorMessage("Bạn không có quyền thực hiện chức năng này");
                    return RedirectToAction(nameof(Index));
                }

                await LoadRoomTypesSelectList();
                return View();
            }

        // POST: /Room/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Room room)
        {
            if (!IsAdmin && !IsManager)
            {
                ShowErrorMessage("Bạn không có quyền thực hiện chức năng này");
                return RedirectToAction(nameof(Index));
            }

            // Bỏ qua validation cho navigation properties
            ModelState.Remove("RoomType");
            ModelState.Remove("Bookings");

            if (!ModelState.IsValid)
            {
                // Log lỗi để debug
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key]?.Errors;
                    if (errors != null && errors.Count > 0)
                    {
                        foreach (var error in errors)
                        {
                            System.Diagnostics.Debug.WriteLine($"Validation error [{key}]: {error.ErrorMessage}");
                        }
                    }
                }

                await LoadRoomTypesSelectList();
                return View(room);
            }

            try
            {
                await _roomService.CreateRoomAsync(room);
                ShowSuccessMessage($"Đã tạo phòng số {room.RoomNumber} thành công");
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ShowErrorMessage(ex.Message);
                await LoadRoomTypesSelectList();
                return View(room);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi: {ex.Message}");
                await LoadRoomTypesSelectList();
                return View(room);
            }
        }

        // GET: /Room/Edit/5
        public async Task<IActionResult> Edit(int id)
            {
                if (!IsAdmin && !IsManager)
                {
                    ShowErrorMessage("Bạn không có quyền thực hiện chức năng này");
                    return RedirectToAction(nameof(Index));
                }

                var room = await _roomService.GetRoomByIdAsync(id);
                if (room == null)
                {
                    ShowErrorMessage("Không tìm thấy phòng");
                    return RedirectToAction(nameof(Index));
                }

                await LoadRoomTypesSelectList(room.RoomTypeId);
                return View(room);
            }

        // POST: /Room/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Room room)
        {
            if (!IsAdmin && !IsManager)
            {
                ShowErrorMessage("Bạn không có quyền thực hiện chức năng này");
                return RedirectToAction(nameof(Index));
            }

            if (id != room.RoomId)
            {
                ShowErrorMessage("ID không khớp");
                return RedirectToAction(nameof(Index));
            }

            // Bỏ qua validation cho navigation properties
            ModelState.Remove("RoomType");
            ModelState.Remove("Bookings");

            if (!ModelState.IsValid)
            {
                // Log lỗi để debug
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key]?.Errors;
                    if (errors != null && errors.Count > 0)
                    {
                        foreach (var error in errors)
                        {
                            System.Diagnostics.Debug.WriteLine($"Validation error [{key}]: {error.ErrorMessage}");
                        }
                    }
                }

                await LoadRoomTypesSelectList(room.RoomTypeId);
                return View(room);
            }

            try
            {
                var result = await _roomService.UpdateRoomAsync(room);
                if (result)
                {
                    ShowSuccessMessage($"Đã cập nhật phòng số {room.RoomNumber} thành công");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ShowErrorMessage("Không thể cập nhật phòng");
                    await LoadRoomTypesSelectList(room.RoomTypeId);
                    return View(room);
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowErrorMessage(ex.Message);
                await LoadRoomTypesSelectList(room.RoomTypeId);
                return View(room);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi: {ex.Message}");
                await LoadRoomTypesSelectList(room.RoomTypeId);
                return View(room);
            }
        }

        // POST: /Room/UpdateStatus
        [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> UpdateStatus(int roomId, RoomStatus status)
            {
                try
                {
                    var result = await _roomService.UpdateRoomStatusAsync(roomId, status);
                    if (result)
                    {
                        ShowSuccessMessage("Đã cập nhật trạng thái phòng thành công");
                    }
                    else
                    {
                        ShowErrorMessage("Không thể cập nhật trạng thái phòng");
                    }
                }
                catch (Exception ex)
                {
                    ShowErrorMessage($"Lỗi: {ex.Message}");
                }

                return RedirectToAction(nameof(Index));
            }

            // GET: /Room/Delete/5
            public async Task<IActionResult> Delete(int id)
            {
                if (!IsAdmin)
                {
                    ShowErrorMessage("Chỉ Admin mới có quyền xóa phòng");
                    return RedirectToAction(nameof(Index));
                }

                var room = await _roomService.GetRoomByIdAsync(id);
                if (room == null)
                {
                    ShowErrorMessage("Không tìm thấy phòng");
                    return RedirectToAction(nameof(Index));
                }

                return View(room);
            }

            // POST: /Room/Delete/5
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                if (!IsAdmin)
                {
                    ShowErrorMessage("Chỉ Admin mới có quyền xóa phòng");
                    return RedirectToAction(nameof(Index));
                }

                try
                {
                    var result = await _roomService.DeleteRoomAsync(id);
                    if (result)
                    {
                        ShowSuccessMessage("Đã xóa phòng thành công");
                    }
                    else
                    {
                        ShowErrorMessage("Không thể xóa phòng");
                    }
                }
                catch (InvalidOperationException ex)
                {
                    ShowErrorMessage(ex.Message);
                }
                catch (Exception ex)
                {
                    ShowErrorMessage($"Lỗi: {ex.Message}");
                }

                return RedirectToAction(nameof(Index));
            }

            // Helper method
            private async Task LoadRoomTypesSelectList(int? selectedId = null)
            {
                var roomTypes = await _roomTypeRepository.GetActiveRoomTypesAsync();
                ViewBag.RoomTypes = new SelectList(roomTypes, "RoomTypeId", "TypeName", selectedId);
            }
        }
    }

    public class RoomController2
    {
    }

