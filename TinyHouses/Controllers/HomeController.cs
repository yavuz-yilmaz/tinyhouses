using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TinyHouses.Models;
using TinyHouses.Services;
using System.Security.Claims;
using System.Collections.Generic;
using System.Linq;
using TinyHouses.ViewModels;
using TinyHouses.Context;
using Dapper;

namespace TinyHouses.Controllers
{
    public class HomeController : Controller
    {
        private readonly TinyHouseService _tinyHouseService;
        private readonly UserService _userService;
        private readonly ReservationService _reservationService;
        private readonly PaymentService _paymentService;
        private readonly CommentService _commentService;
        private readonly NotificationService _notificationService;
        private readonly DapperContext _context;

        public HomeController(TinyHouseService tinyHouseService, UserService userService,
            ReservationService reservationService,
            PaymentService paymentService,
            CommentService commentService,
            NotificationService notificationService,
            DapperContext context)
        {
            _tinyHouseService = tinyHouseService;
            _userService = userService;
            _reservationService = reservationService;
            _paymentService = paymentService;
            _commentService = commentService;
            _notificationService = notificationService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var houses = await _tinyHouseService.GetAllHousesAsync();
            ViewBag.Cities = new List<string> {
                "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Amasya", "Ankara", "Antalya", "Artvin", "Aydın", "Balıkesir",
                "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur", "Bursa", "Çanakkale", "Çankırı", "Çorum", "Denizli",
                "Diyarbakır", "Edirne", "Elazığ", "Erzincan", "Erzurum", "Eskişehir", "Gaziantep", "Giresun", "Gümüşhane", "Hakkari",
                "Hatay", "Isparta", "Mersin", "İstanbul", "İzmir", "Kars", "Kastamonu", "Kayseri", "Kırklareli", "Kırşehir",
                "Kocaeli", "Konya", "Kütahya", "Malatya", "Manisa", "Kahramanmaraş", "Mardin", "Muğla", "Muş", "Nevşehir",
                "Niğde", "Ordu", "Rize", "Sakarya", "Samsun", "Siirt", "Sinop", "Sivas", "Tekirdağ", "Tokat",
                "Trabzon", "Tunceli", "Şanlıurfa", "Uşak", "Van", "Yozgat", "Zonguldak", "Aksaray", "Bayburt", "Karaman",
                "Kırıkkale", "Batman", "Şırnak", "Bartın", "Ardahan", "Iğdır", "Yalova", "Karabük", "Kilis", "Osmaniye", "Düzce"
            };
            return View(houses);
        }

        public async Task<IActionResult> Search(string city, string region, decimal? minPrice, decimal? maxPrice, int? minRating, int? maxGuests)
        {
            var houses = await _tinyHouseService.SearchHousesAsync(city, region, minPrice, maxPrice, minRating, maxGuests);
            ViewBag.Cities = new List<string> {
                "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Amasya", "Ankara", "Antalya", "Artvin", "Aydın", "Balıkesir",
                "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur", "Bursa", "Çanakkale", "Çankırı", "Çorum", "Denizli",
                "Diyarbakır", "Edirne", "Elazığ", "Erzincan", "Erzurum", "Eskişehir", "Gaziantep", "Giresun", "Gümüşhane", "Hakkari",
                "Hatay", "Isparta", "Mersin", "İstanbul", "İzmir", "Kars", "Kastamonu", "Kayseri", "Kırklareli", "Kırşehir",
                "Kocaeli", "Konya", "Kütahya", "Malatya", "Manisa", "Kahramanmaraş", "Mardin", "Muğla", "Muş", "Nevşehir",
                "Niğde", "Ordu", "Rize", "Sakarya", "Samsun", "Siirt", "Sinop", "Sivas", "Tekirdağ", "Tokat",
                "Trabzon", "Tunceli", "Şanlıurfa", "Uşak", "Van", "Yozgat", "Zonguldak", "Aksaray", "Bayburt", "Karaman",
                "Kırıkkale", "Batman", "Şırnak", "Bartın", "Ardahan", "Iğdır", "Yalova", "Karabük", "Kilis", "Osmaniye", "Düzce"
            };
            ViewBag.SelectedCity = city;
            ViewBag.SelectedRegion = region;
            ViewBag.SelectedMinPrice = minPrice;
            ViewBag.SelectedMaxPrice = maxPrice;
            ViewBag.SelectedMinRating = minRating;
            ViewBag.SelectedMaxGuests = maxGuests;
            return View("Index", houses);
        }

        public async Task<IActionResult> House(int id)
        {
            var house = await _tinyHouseService.GetHouseByIdAsync(id);
            if (house == null)
                return NotFound();

            User? host = null;
            if (house.OwnerID > 0)
            {
                host = await _userService.GetUserByIdAsync(house.OwnerID);
            }

            var comments = await _commentService.GetCommentsByTinyHouseIdAsync(id);
            var commentAnswers = new Dictionary<int, CommentAnswer>();
            foreach (var comment in comments)
            {
                var answers = await _commentService.GetAnswersByCommentIdAsync(comment.CommentID);
                if (answers.Any())
                {
                    commentAnswers[comment.CommentID] = answers.FirstOrDefault();
                }
            }

            var viewModel = new HouseViewModel
            {
                House = house,
                Reservations = await _reservationService.GetHouseReservationsAsync(id),
                Host = host,
                Comments = comments,
                CommentAnswers = commentAnswers
            };

            return View(viewModel);
        }

        [Authorize]
        public async Task<IActionResult> Payment(int reservationId)
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _userService.GetUserByEmailAsync(userEmail);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var reservation = await _reservationService.GetReservationByIdAsync(reservationId);
            if (reservation == null)
                return NotFound();

            if (reservation.UserID != user.UserID)
                return NotFound();

            var houseId = reservation.TinyHouseID;
            var house = await _tinyHouseService.GetHouseByIdAsync(houseId);
            if (house == null)
                return NotFound();

            // Check is payment exists

            var payment = await _paymentService.GetPaymentByReservationIdAsync(reservationId);

            if (payment == null)
            {
                payment = new Payment
                {
                    CreatedAt = DateTime.Now,
                    ReservationID = reservationId,
                    UserID = user.UserID,
                    Amount = house.PricePerNight * (reservation.EndDate - reservation.StartDate).Days,
                    Status = "Pending"
                };
                payment = await _paymentService.CreatePaymentAsync(payment);
            }

            var viewModel = new PaymentViewModel
            {
                House = house,
                Reservation = reservation,
                Payment = payment,
                TotalDays = (reservation.EndDate - reservation.StartDate).Days,
                TotalPrice = house.PricePerNight * (reservation.EndDate - reservation.StartDate).Days
            };
            return View(viewModel);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ProcessPayment(int houseId, int reservationId)
        {
            var reservation = await _reservationService.GetReservationByIdAsync(reservationId);
            if (reservation == null)
                return NotFound();

            var house = await _tinyHouseService.GetHouseByIdAsync(houseId);
            if (house == null)
                return NotFound();

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _userService.GetUserByEmailAsync(userEmail);
            if (user == null)
                return RedirectToAction("Login", "Account");

            if (reservation.UserID != user.UserID)
                return NotFound();

            try
            {
                // Ödeme işlemini gerçekleştir
                var payment = await _paymentService.GetPaymentByReservationIdAsync(reservationId);

                if (payment == null)
                {
                    // Yeni ödeme oluştur
                    payment = new Payment
                    {
                        ReservationID = reservationId,
                        UserID = user.UserID,
                        Amount = house.PricePerNight * (reservation.EndDate - reservation.StartDate).Days,
                        Status = "Pending",
                        PaymentMethod = "Credit Card",
                        PaymentDate = null,
                        CreatedAt = DateTime.Now
                    };

                    payment = await _paymentService.CreatePaymentAsync(payment);
                }

                // Ödeme durumunu güncelle
                var success = await _paymentService.UpdatePaymentStatusAsync(
                    payment.PaymentID,
                    "Completed",
                    DateTime.Now,
                    "Credit Card");

                if (success)
                {
                    // Güncellenmiş ödeme bilgilerini al
                    payment = await _paymentService.GetPaymentByIdAsync(payment.PaymentID);

                    // Bildirim ve e-posta gönder
                    await _notificationService.SendPaymentCompletionNotificationAsync(
                        payment,
                        userEmail,
                        house,
                        reservation
                    );

                    TempData["Message"] = "Ödeme başarıyla tamamlandı!";
                    return RedirectToAction("MyReservations");
                }
                else
                {
                    throw new Exception("Ödeme durumu güncellenemedi.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ödeme işlemi sırasında bir hata oluştu: " + ex.Message);

                var viewModel = new PaymentViewModel
                {
                    House = house,
                    Reservation = reservation,
                    Payment = await _paymentService.GetPaymentByReservationIdAsync(reservationId),
                    TotalDays = (reservation.EndDate - reservation.StartDate).Days,
                    TotalPrice = house.PricePerNight * (reservation.EndDate - reservation.StartDate).Days
                };

                return View("Payment", viewModel);
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Reserve(int houseId, DateTime startDate, DateTime endDate)
        {
            var house = await _tinyHouseService.GetHouseByIdAsync(houseId);
            if (house == null)
                return NotFound();

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _userService.GetUserByEmailAsync(userEmail);
            if (user == null)
                return RedirectToAction("Login", "Account");

            if (startDate >= endDate)
            {
                ModelState.AddModelError("", "Çıkış tarihi giriş tarihinden sonra olmalıdır.");
                var viewModel = new HouseViewModel
                {
                    House = house,
                    Reservations = await _reservationService.GetHouseReservationsAsync(houseId)
                };
                return View("House", viewModel);
            }

            // Uygunluk kontrolü
            var isAvailable = await _reservationService.IsHouseAvailableAsync(houseId, startDate, endDate);
            if (!isAvailable)
            {
                ModelState.AddModelError("", "Seçilen tarihlerde ev müsait değil.");
                var viewModel = new HouseViewModel
                {
                    House = house,
                    Reservations = await _reservationService.GetHouseReservationsAsync(houseId)
                };
                return View("House", viewModel);
            }

            var reservation = new Reservation
            {
                TinyHouseID = houseId,
                UserID = user.UserID,
                StartDate = startDate,
                EndDate = endDate,
                Status = "Pending"
            };
            var newReservation = await _reservationService.CreateReservationAsync(reservation);
            TempData["Message"] = "Rezervasyon kaydınızın onaylanması için ödemeyi tamamlayın.";
            return RedirectToAction("Payment", new { reservationId = newReservation.ReservationID });
        }

        [Authorize]
        public async Task<IActionResult> MyReservations()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _userService.GetUserByEmailAsync(userEmail);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var userReservations = await _reservationService.GetUserReservationsAsync(user.UserID);
            return View(userReservations);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CancelReservation(int id)
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _userService.GetUserByEmailAsync(userEmail);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var reservation = await _reservationService.GetReservationByIdAsync(id);
            if (reservation == null || reservation.UserID != user.UserID)
            {
                return NotFound();
            }

            // Sadece Pending durumundaki rezervasyonlar iptal edilebilir
            if (reservation.Status == "Pending")
            {
                reservation.Status = "Cancelled";
                var success = await _reservationService.UpdateReservationAsync(reservation);
                if (success)
                {
                    TempData["Message"] = "Rezervasyon başarıyla iptal edildi.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Rezervasyon iptal edilirken bir hata oluştu.";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Sadece bekleyen rezervasyonlar iptal edilebilir.";
            }

            return RedirectToAction(nameof(MyReservations));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddComment(int TinyHouseID, string CommentText, byte Star)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
                var now = DateTime.Now;
                using (var connection = _context.CreateConnection())
                {
                    var sql = @"INSERT INTO Comments (UserID, TinyHouseID, CommentText, Star, CreatedAt, UpdatedAt)
                                VALUES (@UserID, @TinyHouseID, @CommentText, @Star, @CreatedAt, @UpdatedAt)";
                    await connection.ExecuteAsync(sql, new
                    {
                        UserID = userId,
                        TinyHouseID,
                        CommentText,
                        Star,
                        CreatedAt = now,
                        UpdatedAt = now
                    });

                    // Yeni eklenen yorumdan sonra ortalama puanı güncelle
                    var avgSql = @"SELECT AVG(CAST(Star AS FLOAT)) FROM Comments WHERE TinyHouseID = @TinyHouseID";
                    var avgRating = await connection.ExecuteScalarAsync<decimal?>(avgSql, new { TinyHouseID });
                    var updateSql = @"UPDATE TinyHouses SET Rating = @Rating WHERE TinyHouseID = @TinyHouseID";
                    await connection.ExecuteAsync(updateSql, new { Rating = avgRating ?? 0, TinyHouseID });

                    // Update IsPopular based on comment count and average rating
                    var commentCountSql = @"SELECT COUNT(*) FROM Comments WHERE TinyHouseID = @TinyHouseID";
                    var commentCount = await connection.ExecuteScalarAsync<int>(commentCountSql, new { TinyHouseID });
                    if (commentCount >= 10 && avgRating > 3.5m)
                    {
                        var updateIsPopularSql = @"UPDATE TinyHouses SET IsPopular = 1 WHERE TinyHouseID = @TinyHouseID";
                        await connection.ExecuteAsync(updateIsPopularSql, new { TinyHouseID });
                    }

                    // Ev sahibine bildirim gönder
                    var houseSql = @"SELECT t.*, u.UserID as OwnerID, u.Username as OwnerUsername 
                                   FROM TinyHouses t 
                                   INNER JOIN Users u ON t.OwnerID = u.UserID 
                                   WHERE t.TinyHouseID = @TinyHouseID";
                    var house = await connection.QueryFirstOrDefaultAsync<dynamic>(houseSql, new { TinyHouseID });
                    
                    if (house != null)
                    {
                        var commenterSql = @"SELECT Username FROM Users WHERE UserID = @UserID";
                        var commenter = await connection.QueryFirstOrDefaultAsync<dynamic>(commenterSql, new { UserID = userId });
                        
                        if (commenter != null)
                        {
                            await _notificationService.SendCommentNotificationAsync(
                                new Comment { UserID = house.OwnerID, TinyHouseID = TinyHouseID },
                                house.Name,
                                commenter.Username
                            );
                        }
                    }
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddRating(int TinyHouseID, int ReservationID, int Rating)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
                var now = DateTime.Now;
                using (var connection = _context.CreateConnection())
                {
                    var sql = @"INSERT INTO Reviews (TinyHouseID, UserID, Rating, CreatedAt)
                                VALUES (@TinyHouseID, @UserID, @Rating, @CreatedAt)";
                    await connection.ExecuteAsync(sql, new
                    {
                        TinyHouseID,
                        UserID = userId,
                        Rating,
                        CreatedAt = now
                    });
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new { notifications = new List<Notification>() });

            var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
            var notifications = await _notificationService.GetUnreadNotificationsAsync(userId);
            return PartialView("_NotificationsPartial", notifications);
        }

        [HttpPost]
        public async Task<IActionResult> MarkNotificationAsRead(int notificationId)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new { success = false, message = "Oturum açmanız gerekiyor." });

            var success = await _notificationService.MarkAsReadAsync(notificationId);
            return Json(new { success });
        }
    }
}
