using nhom6.Models;
using nhom6.Services;
using Microsoft.AspNetCore.Mvc;
namespace nhom6.Controllers
{
    public class RoomTypeController : BaseController
    {
        private readonly IRoomService _roomService;

        public RoomTypeController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        // GET: /RoomType
        public async Task<IActionResult> Index()
        {
            var roomTypes = await _roomService.GetAllRoomTypesAsync();
            return View(roomTypes);
        }

        // GET: /RoomType/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var roomType = await _roomService.GetRoomTypeByIdAsync(id);
            if (roomType == null)
            {
                ShowErrorMessage("Không tìm thấy loại phòng");
                return RedirectToAction(nameof(Index));
            }

            return View(roomType);
        }

        // GET: /RoomType/Create
        public IActionResult Create()
        {
            // Chỉ Admin và Manager mới được tạo mới
            if (!IsAdmin && !IsManager)
            {
                ShowErrorMessage("Bạn không có quyền thực hiện chức năng này");
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        // POST: /RoomType/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoomType roomType)
        {
            if (!IsAdmin && !IsManager)
            {
                ShowErrorMessage("Bạn không có quyền thực hiện chức năng này");
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(roomType);
            }

            try
            {
                await _roomService.CreateRoomTypeAsync(roomType);
                ShowSuccessMessage($"Đã tạo loại phòng '{roomType.TypeName}' thành công");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi: {ex.Message}");
                return View(roomType);
            }
        }

        // GET: /RoomType/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin && !IsManager)
            {
                ShowErrorMessage("Bạn không có quyền thực hiện chức năng này");
                return RedirectToAction(nameof(Index));
            }

            var roomType = await _roomService.GetRoomTypeByIdAsync(id);
            if (roomType == null)
            {
                ShowErrorMessage("Không tìm thấy loại phòng");
                return RedirectToAction(nameof(Index));
            }

            return View(roomType);
        }

        // POST: /RoomType/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RoomType roomType)
        {
            if (!IsAdmin && !IsManager)
            {
                ShowErrorMessage("Bạn không có quyền thực hiện chức năng này");
                return RedirectToAction(nameof(Index));
            }

            if (id != roomType.RoomTypeId)
            {
                ShowErrorMessage("ID không khớp");
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(roomType);
            }

            try
            {
                var result = await _roomService.UpdateRoomTypeAsync(roomType);
                if (result)
                {
                    ShowSuccessMessage($"Đã cập nhật loại phòng '{roomType.TypeName}' thành công");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ShowErrorMessage("Không thể cập nhật loại phòng");
                    return View(roomType);
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi: {ex.Message}");
                return View(roomType);
            }
        }

        // GET: /RoomType/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin)
            {
                ShowErrorMessage("Chỉ Admin mới có quyền xóa loại phòng");
                return RedirectToAction(nameof(Index));
            }

            var roomType = await _roomService.GetRoomTypeByIdAsync(id);
            if (roomType == null)
            {
                ShowErrorMessage("Không tìm thấy loại phòng");
                return RedirectToAction(nameof(Index));
            }

            return View(roomType);
        }

        // POST: /RoomType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin)
            {
                ShowErrorMessage("Chỉ Admin mới có quyền xóa loại phòng");
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var result = await _roomService.DeleteRoomTypeAsync(id);
                if (result)
                {
                    ShowSuccessMessage("Đã xóa loại phòng thành công");
                }
                else
                {
                    ShowErrorMessage("Không thể xóa loại phòng");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi: {ex.Message}");
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
