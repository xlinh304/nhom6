using nhom6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
namespace nhom6.Controllers
{
    public class BaseController : Controller
    {
        protected User? CurrentUser
        {
            get
            {
                var userJson = HttpContext.Session.GetString("User");
                if (string.IsNullOrEmpty(userJson))
                    return null;

                return JsonConvert.DeserializeObject<User>(userJson);
            }
        }

        // Current user ID
        protected int? CurrentUserId
        {
            get
            {
                var userIdStr = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userIdStr))
                    return null;

                return int.Parse(userIdStr);
            }
        }

        // Current username
        protected string? CurrentUsername => HttpContext.Session.GetString("Username");

        // Current user full name
        protected string? CurrentUserFullName => HttpContext.Session.GetString("FullName");

        // Current user role
        protected UserRole? CurrentUserRole
        {
            get
            {
                var roleStr = HttpContext.Session.GetString("Role");
                if (string.IsNullOrEmpty(roleStr))
                    return null;

                return Enum.Parse<UserRole>(roleStr);
            }
        }

        // Check if user is logged in
        protected bool IsAuthenticated => CurrentUserId.HasValue;

        // Check if user is Admin
        protected bool IsAdmin => CurrentUserRole == UserRole.Admin;

        // Check if user is Manager
        protected bool IsManager => CurrentUserRole == UserRole.Manager;

        // Check if user is Receptionist
        protected bool IsReceptionist => CurrentUserRole == UserRole.Receptionist;

        /// <summary>
        /// Gọi trước mỗi action - Kiểm tra đăng nhập
        /// </summary>
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Kiểm tra đã đăng nhập chưa
            if (!IsAuthenticated)
            {
                // Lưu URL đang cố truy cập
                var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;

                // Redirect về trang login
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
                return;
            }

            // Truyền thông tin user sang View
            ViewBag.CurrentUser = CurrentUser;
            ViewBag.CurrentUserFullName = CurrentUserFullName;
            ViewBag.CurrentUserRole = CurrentUserRole;
            ViewBag.IsAdmin = IsAdmin;
            ViewBag.IsManager = IsManager;

            base.OnActionExecuting(context);
        }

        /// <summary>
        /// Hiển thị thông báo thành công
        /// </summary>
        protected void ShowSuccessMessage(string message)
        {
            TempData["SuccessMessage"] = message;
        }

        /// <summary>
        /// Hiển thị thông báo lỗi
        /// </summary>
        protected void ShowErrorMessage(string message)
        {
            TempData["ErrorMessage"] = message;
        }

        /// <summary>
        /// Hiển thị thông báo cảnh báo
        /// </summary>
        protected void ShowWarningMessage(string message)
        {
            TempData["WarningMessage"] = message;
        }

        /// <summary>
        /// Hiển thị thông báo thông tin
        /// </summary>
        protected void ShowInfoMessage(string message)
        {
            TempData["InfoMessage"] = message;
        }
    }
}

