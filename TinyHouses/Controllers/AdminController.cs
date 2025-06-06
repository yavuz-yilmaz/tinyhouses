using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TinyHouses.Models;
using TinyHouses.Services;
using System.Security.Claims;
using TinyHouses.ViewModels;

namespace TinyHouses.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserService _userService;
        private readonly TinyHouseService _tinyHouseService;
        private readonly ReservationService _reservationService;
        private readonly PaymentService _paymentService;
        private readonly CommentService _commentService;

        public AdminController(
            UserService userService, 
            TinyHouseService tinyHouseService,
            ReservationService reservationService,
            PaymentService paymentService,
            CommentService commentService)
        {
            _userService = userService;
            _tinyHouseService = tinyHouseService;
            _reservationService = reservationService;
            _paymentService = paymentService;
            _commentService = commentService;
        }

        private async Task<User> GetCurrentUser()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(userEmail))
                return null;
            return await _userService.GetUserByEmailAsync(userEmail);
        }

        public async Task<IActionResult> Dashboard()
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            ViewBag.TotalUsers = await _userService.GetTotalUsersCountAsync();
            ViewBag.TotalReservations = await _reservationService.GetTotalReservationsCountAsync();
            ViewBag.TotalHouses = await _tinyHouseService.GetTotalHousesCountAsync();
            ViewBag.TotalPayments = (await _paymentService.GetAllPaymentsWithUserNameAsync()).Count();

            return View();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UserList()
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var users = await _userService.GetAllUsersAsync();
            return View(users);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SearchUsers(string searchTerm)
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var users = await _userService.SearchUsersAsync(searchTerm);
            return View("UserList", users);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ReservationList()
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var reservations = await _reservationService.GetAllReservationsWithDetailsAsync();
            return View(reservations);
        }
        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> HouseList()
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var tinyHouses = await _tinyHouseService.GetAllHousesAsync();
            return View(tinyHouses);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var userToEdit = await _userService.GetUserByIdAsync(id);
            if (userToEdit == null)
                return NotFound();

            return View(userToEdit);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(User user)
        {
            var currentUser = await GetCurrentUser();
            if (currentUser == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(user);

            // Get the original user to check if IsActive status changed
            var originalUser = await _userService.GetUserByIdAsync(user.UserID);
            if (originalUser == null)
                return NotFound();

            // If user is being deactivated and is a tenant
            if (originalUser.IsActive && !user.IsActive && user.Role == "Tenant")
            {
                // Get all user's reservations
                var userReservations = await _reservationService.GetUserReservationsAsync(user.UserID);
                
                // Update pending reservations to rejected
                foreach (var reservation in userReservations)
                {
                    if (reservation.Status == "Pending" || reservation.Status == "PaidAwaitingApproval")
                    {
                        reservation.Status = "Rejected";
                        await _reservationService.UpdateReservationAsync(reservation);
                    }
                }
            }

            var success = await _userService.UpdateUserAsync(user);
            if (success)
            {
                TempData["SuccessMessage"] = "Kullanıcı başarıyla güncellendi.";
                return RedirectToAction(nameof(UserList));
            }

            ModelState.AddModelError("", "Kullanıcı güncellenirken bir hata oluştu.");
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            // First delete all reservations associated with this user
            var userReservations = await _reservationService.GetUserReservationsAsync(id);
            foreach (var reservation in userReservations)
            {
                await _reservationService.DeleteReservationAsync(reservation.ReservationID);
            }

            var success = await _userService.DeleteUserAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Kullanıcı başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Kullanıcı silinirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(UserList));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteReservation(int id)
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var success = await _reservationService.DeleteReservationAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Rezervasyon başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Rezervasyon silinirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(ReservationList));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Payments()
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var payments = await _paymentService.GetAllPaymentsWithUserNameAsync();
            return View(payments);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PaymentsByUser(int userId)
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var payments = await _paymentService.GetUserPaymentsWithUserNameAsync(userId);
            ViewBag.SelectedUser = userId;
            return View("Payments", payments);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> SearchPayments(string searchTerm)
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var payments = await _paymentService.SearchPaymentsWithUserNameAsync(searchTerm);
            ViewBag.SearchTerm = searchTerm;
            return View("Payments", payments);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Statistics()
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            var userStats = new UserStatsViewModel
            {
                TotalUsers = await _userService.GetTotalUsersCountAsync(),
                ActiveUsers = await _userService.GetActiveUsersCountAsync(),
                InactiveUsers = await _userService.GetInactiveUsersCountAsync(),
                UsersLastMonth = await _userService.GetUsersRegisteredLastMonthCountAsync()
            };

            ViewBag.TotalHouses = await _tinyHouseService.GetTotalHousesCountAsync();
            ViewBag.ActiveHostByHouse = await _tinyHouseService.GetActiveHostCountAsync();
            ViewBag.ActiveHostByReservation = await _reservationService.GetActiveHostCountByReservationAsync();
            ViewBag.TotalReservations = await _reservationService.GetTotalReservationsCountAsync();
            ViewBag.CompletedReservations = await _reservationService.GetCompletedReservationsCountAsync();
            ViewBag.ActiveTenants = await _reservationService.GetActiveTenantWithReservationCountAsync();
            ViewBag.HousesWithReservation = await _tinyHouseService.GetHousesWithReservationCountAsync();
            ViewBag.HousesWithoutReservation = await _tinyHouseService.GetHousesWithoutReservationCountAsync();
            ViewBag.ReservationCountByLocation = await _reservationService.GetReservationCountByLocationAsync();

            var topLocation = await _tinyHouseService.GetTopLocationByHouseCountAsync();
            ViewBag.TopLocation = topLocation.Location;
            ViewBag.TopLocationHouseCount = topLocation.Count;

            ViewBag.TotalReviews = await _commentService.GetTotalCommentCountAsync();
            var avgStars = await _commentService.GetAverageStarAsync();
            ViewBag.AvgStars = Math.Round(avgStars, 2);

            var allLocations = ((IEnumerable<(string, int)>)await _reservationService.GetReservationCountByLocationAsync()).ToList();
            ViewBag.Top5Locations = allLocations.Take(5).ToList();
            ViewBag.AllLocations = allLocations.Select(x => x.Item1).Distinct().ToList();
            ViewBag.AllLocationCounts = allLocations.ToDictionary(x => x.Item1, x => x.Item2);

            // Türkiye'deki tüm iller
            var turkishCities = new List<string>
            {
                "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Amasya", "Ankara", "Antalya", "Artvin", "Aydın", "Balıkesir",
                "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur", "Bursa", "Çanakkale", "Çankırı", "Çorum", "Denizli",
                "Diyarbakır", "Edirne", "Elazığ", "Erzincan", "Erzurum", "Eskişehir", "Gaziantep", "Giresun", "Gümüşhane", "Hakkari",
                "Hatay", "Isparta", "Mersin", "İstanbul", "İzmir", "Kars", "Kastamonu", "Kayseri", "Kırklareli", "Kırşehir",
                "Kocaeli", "Konya", "Kütahya", "Malatya", "Manisa", "Kahramanmaraş", "Mardin", "Muğla", "Muş", "Nevşehir",
                "Niğde", "Ordu", "Rize", "Sakarya", "Samsun", "Siirt", "Sinop", "Sivas", "Tekirdağ", "Tokat",
                "Trabzon", "Tunceli", "Şanlıurfa", "Uşak", "Van", "Yozgat", "Zonguldak", "Aksaray", "Bayburt", "Karaman",
                "Kırıkkale", "Batman", "Şırnak", "Bartın", "Ardahan", "Iğdır", "Yalova", "Karabük", "Kilis", "Osmaniye", "Düzce"
            };
            ViewBag.TurkishCities = turkishCities;

            return View(userStats);
        }

        [HttpGet]
        public async Task<IActionResult> CreateUser()
        {
            var user = await GetCurrentUser();
            if (user == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(User user)
        {
            var currentUser = await GetCurrentUser();
            if (currentUser == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(user);

            try
            {
                // Hash the password
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
                user.IsActive = true;

                await _userService.CreateUserAsync(user);
                TempData["SuccessMessage"] = "Kullanıcı başarıyla oluşturuldu.";
                return RedirectToAction(nameof(UserList));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(user);
            }
        }
    }
} 