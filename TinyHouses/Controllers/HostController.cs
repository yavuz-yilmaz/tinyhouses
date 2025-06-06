using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TinyHouses.Models;
using TinyHouses.Services;
using TinyHouses.ViewModels;
using TinyHouses.Context;
using Dapper;

namespace TinyHouses.Controllers;

public class HostController : Controller
{
    private readonly TinyHouseService _tinyHouseService;
    private readonly UserService _userService;
    private readonly ReservationService _reservationService;
    private readonly PaymentService _paymentService;
    private readonly CommentService _commentService;
    private readonly NotificationService _notificationService;
    private readonly DapperContext _context;

    public HostController(TinyHouseService tinyHouseService, UserService userService,
        ReservationService reservationService, PaymentService paymentService,
        CommentService commentService, NotificationService notificationService,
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

    [Authorize(Roles = "Host,Admin")]
    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
        var userInDb = await _userService.GetUserByIdAsync(userId);
        if (userInDb == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Kiracının yayındaki ilan sayısı
        var userListings = await _tinyHouseService.GetHousesByOwnerIdAsync(userId);
        ViewBag.TotalListings = userListings.Count();

        // Kiracının yayındaki ilanlarına gelen rezervasyon talebi sayısı
        var houseIds = userListings.Select(h => h.TinyHouseID).ToList();
        var reservations = await _reservationService.GetReservationsByHouseIdsAsync(houseIds);
        ViewBag.TotalReservationRequests = reservations.Count();

        // Aylık ödemeler
        var firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        var monthlyPayments =
            await _paymentService.GetPaymentsForHostInDateRangeAsync(userId, firstDayOfMonth, lastDayOfMonth);
        ViewBag.MonthlyPayments = monthlyPayments.Sum(p => p.Amount);

        // İlanlara gelen yorum sayısı
        var comments = await _commentService.GetCommentsByHostIdAsync(userId);
        ViewBag.TotalReviews = comments.Count();

        // Rezervasyon İstatistikleri (stored procedure)
        var reservationStats = await _reservationService.GetReservationStatisticsAsync();
        ViewBag.ReservationStats = reservationStats;

        return View();
    }

    [Authorize(Roles = "Host,Admin")]
    public IActionResult AddListing()
    {
        return View();
    }

    [Authorize(Roles = "Host,Admin")]
    [HttpPost]
    public async Task<IActionResult> AddListing(TinyHouse house)
    {
        try
        {
            // Debug için model state hatalarını logla
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Model Error: {error.ErrorMessage}");
                }
                return View(house);
            }

            var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
            Console.WriteLine($"UserID: {userId}");

            var userInDb = await _userService.GetUserByIdAsync(userId);
            if (userInDb == null)
            {
                ModelState.AddModelError("",
                    $"Kullanıcı (ID: {userId}) veritabanında bulunamadı. Lütfen tekrar giriş yapın.");
                return View(house);
            }

            Console.WriteLine($"House data: Name={house.Name}, Description={house.Description}, Location={house.Location}");

            house.OwnerID = userId;
            house.IsAvailable = true;
            house.IsPopular = false;
            house.CreatedAt = DateTime.Now;

            var createdHouse = await _tinyHouseService.CreateHouseAsync(house);
            Console.WriteLine($"Created house ID: {createdHouse.TinyHouseID}");

            TempData["SuccessMessage"] = "İlan başarıyla eklendi.";
            return RedirectToAction(nameof(MyListings));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in AddListing: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            ModelState.AddModelError("", "İlan eklenirken bir hata oluştu: " + ex.Message);
            return View(house);
        }
    }

    [Authorize(Roles = "Host,Admin")]
    public async Task<IActionResult> MyListings()
    {
        var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
        var userInDb = await _userService.GetUserByIdAsync(userId);
        if (userInDb == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var userListings = await _tinyHouseService.GetHousesByOwnerIdAsync(userId);
        return View(userListings);
    }

    [Authorize(Roles = "Host,Admin")]
    [HttpPost]
    public async Task<IActionResult> DeleteListing(int id)
    {
        var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
        var house = await _tinyHouseService.GetHouseByIdAsync(id);

        if (house == null || house.OwnerID != userId)
        {
            TempData["ErrorMessage"] = "İlan bulunamadı veya silme yetkiniz yok.";
            return RedirectToAction(nameof(MyListings));
        }

        var success = await _tinyHouseService.DeleteHouseAsync(id);
        if (success)
        {
            TempData["SuccessMessage"] = "İlan başarıyla silindi.";
        }
        else
        {
            TempData["ErrorMessage"] = "İlan silinirken bir hata oluştu.";
        }

        return RedirectToAction(nameof(MyListings));
    }

    [Authorize(Roles = "Host,Admin")]
    public async Task<IActionResult> EditListing(int id)
    {
        var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
        var house = await _tinyHouseService.GetHouseByIdAsync(id);

        if (house == null)
        {
            TempData["ErrorMessage"] = "İlan bulunamadı.";
            return RedirectToAction(nameof(MyListings));
        }

        // Admin kullanıcısı için yetki kontrolünü atla
        if (!User.IsInRole("Admin") && house.OwnerID != userId)
        {
            TempData["ErrorMessage"] = "Düzenleme yetkiniz yok.";
            return RedirectToAction(nameof(MyListings));
        }

        return View(house);
    }

    [Authorize(Roles = "Host,Admin")]
    [HttpPost]
    public async Task<IActionResult> EditListing(TinyHouse house)
    {
        if (!ModelState.IsValid)
            return View(house);

        try
        {
            var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
            var existingHouse = await _tinyHouseService.GetHouseByIdAsync(house.TinyHouseID);

            if (existingHouse == null)
            {
                TempData["ErrorMessage"] = "İlan bulunamadı.";
                return RedirectToAction(nameof(MyListings));
            }

            // Admin kullanıcısı için yetki kontrolünü atla
            if (!User.IsInRole("Admin") && existingHouse.OwnerID != userId)
            {
                TempData["ErrorMessage"] = "Düzenleme yetkiniz yok.";
                return RedirectToAction(nameof(MyListings));
            }

            // Tüm alanları güncelle
            house.OwnerID = existingHouse.OwnerID; // Mevcut sahibini koru
            house.CreatedAt = existingHouse.CreatedAt;
            house.IsPopular = existingHouse.IsPopular;

            var success = await _tinyHouseService.UpdateHouseAsync(house);
            if (success)
            {
                TempData["SuccessMessage"] = "İlan başarıyla güncellendi.";
                return RedirectToAction(nameof(MyListings));
            }
            else
            {
                ModelState.AddModelError("", "İlan güncellenirken bir hata oluştu.");
                return View(house);
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "İlan güncellenirken bir hata oluştu: " + ex.Message);
            return View(house);
        }
    }

    [Authorize(Roles = "Host,Admin")]
    public async Task<IActionResult> Reservations()
    {
        var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
        var userInDb = await _userService.GetUserByIdAsync(userId);
        if (userInDb == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Host'un tüm evlerini al
        var userListings = await _tinyHouseService.GetHousesByOwnerIdAsync(userId);
        var houseIds = userListings.Select(h => h.TinyHouseID).ToList();

        // Bu evlere ait tüm rezervasyonları al
        var reservations = await _reservationService.GetReservationsByHouseIdsAsync(houseIds);

        // Rezervasyonlar için gerekli ödeme bilgilerini al
        foreach (var reservation in reservations)
        {
            reservation.Payment = await _paymentService.GetPaymentByReservationIdAsync(reservation.ReservationID);
        }

        // Rezervasyon İstatistikleri - Sadece bu host'un evlerine ait rezervasyonlar için
        var reservationStats = new ReservationStatistics
        {
            TotalReservations = reservations.Count(),
            PendingReservations = reservations.Count(r => r.Status == "Pending"),
            ApprovedReservations = reservations.Count(r => r.Status == "Approved"),
            CancelledReservations = reservations.Count(r => r.Status == "Cancelled"),
            RejectedReservations = reservations.Count(r => r.Status == "Rejected"),
            TotalRevenue = reservations
                .Where(r => r.Payment != null && r.Payment.Status == "Completed")
                .Select(r => r.Payment.Amount)
                .DefaultIfEmpty(0m)
                .Sum(),
            AverageStayDuration = reservations.Any() 
                ? (decimal)reservations.Average(r => (r.EndDate - r.StartDate).TotalDays)
                : 0m
        };
        ViewBag.ReservationStats = reservationStats;

        return View(reservations);
    }

    [Authorize(Roles = "Host,Admin")]
    [HttpPost]
    public async Task<IActionResult> ApproveReservation(int reservationId)
    {
        var reservation = await _reservationService.GetReservationByIdAsync(reservationId);
        if (reservation == null)
            return NotFound();

        var house = await _tinyHouseService.GetHouseByIdAsync(reservation.TinyHouseID);
        if (house == null || house.OwnerID != _userService.GetCurrentUserId())
            return NotFound();

        reservation.Status = "Approved";
        var success = await _reservationService.UpdateReservationAsync(reservation);
        if (success)
        {
            // Kullanıcı e-posta adresini al
            var user = await _userService.GetUserByIdAsync(reservation.UserID);
            if (user != null && !string.IsNullOrEmpty(user.Email))
            {
                await _notificationService.SendReservationApprovalNotificationAsync(reservation, user.Email);
            }
            TempData["Message"] = "Rezervasyon onaylandı.";
        }
        else
        {
            TempData["ErrorMessage"] = "Rezervasyon onaylanırken bir hata oluştu.";
        }

        return RedirectToAction(nameof(Reservations));
    }

    [Authorize(Roles = "Host,Admin")]
    [HttpPost]
    public async Task<IActionResult> RejectReservation(int reservationId)
    {
        var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");

        // Rezervasyonu al
        var reservation = await _reservationService.GetReservationByIdAsync(reservationId);
        if (reservation == null)
        {
            TempData["ErrorMessage"] = "Rezervasyon bulunamadı.";
            return RedirectToAction(nameof(Reservations));
        }

        // Rezervasyon ile ilişkili evi kontrol et
        var house = await _tinyHouseService.GetHouseByIdAsync(reservation.TinyHouseID);
        if (house == null || house.OwnerID != userId)
        {
            TempData["ErrorMessage"] = "Bu rezervasyonu reddetme yetkiniz bulunmamaktadır.";
            return RedirectToAction(nameof(Reservations));
        }

        // Rezervasyonu reddet
        reservation.Status = "Rejected";
        var success = await _reservationService.UpdateReservationAsync(reservation);

        if (success)
        {
            // Kullanıcı e-posta adresini al
            var user = await _userService.GetUserByIdAsync(reservation.UserID);
            if (user != null && !string.IsNullOrEmpty(user.Email))
            {
                await _notificationService.SendReservationRejectionNotificationAsync(reservation, user.Email);
            }
            TempData["SuccessMessage"] = "Rezervasyon başarıyla reddedildi.";
        }
        else
        {
            TempData["ErrorMessage"] = "Rezervasyon reddedilirken bir hata oluştu.";
        }

        return RedirectToAction(nameof(Reservations));
    }

    [Authorize(Roles = "Host,Admin")]
    public async Task<IActionResult> Payments()
    {
        var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
        var userInDb = await _userService.GetUserByIdAsync(userId);
        if (userInDb == null)
        {
            return RedirectToAction("Login", "Account");
        }

        try
        {
            // Hostun evlerini bul
            var houses = await _tinyHouseService.GetHousesByOwnerIdAsync(userId);
            var houseIds = houses.Select(h => h.TinyHouseID).ToList();

            // O evlere ait rezervasyonları bul
            var reservations = await _reservationService.GetReservationsByHouseIdsAsync(houseIds);
            var reservationIds = reservations.Select(r => r.ReservationID).ToList();

            // O rezervasyonlara ait ödemeleri bul
            var payments = await _paymentService.GetPaymentsByReservationIdsAsync(reservationIds);

            // Stored procedure ile gelir raporunu al
            var incomeReport = await _tinyHouseService.GetHostIncomeReportAsync(userId);

            // ViewBag değerlerini set et
            ViewBag.TotalIncome = payments.Where(p => p.Status == "Completed").Sum(p => p.Amount);

            // Aylık gelir hesaplama
            var firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            ViewBag.MonthlyIncome = payments
                .Where(p => p.Status == "Completed" &&
                            p.PaymentDate.HasValue &&
                            p.PaymentDate.Value >= firstDayOfMonth &&
                            p.PaymentDate.Value <= lastDayOfMonth)
                .Sum(p => p.Amount);

            ViewBag.CompletedPaymentsCount = payments.Count(p => p.Status == "Completed");
            ViewBag.PendingPaymentsCount = payments.Count(p => p.Status == "Pending");

            // İllere göre ödeme dağılımı
            var houseLocations = houses.ToDictionary(h => h.TinyHouseID, h => h.City);
            var locationPayments = payments
                .Where(p => p.Status == "Completed")
                .Join(reservations, p => p.ReservationID, r => r.ReservationID, (p, r) => new { Payment = p, Reservation = r })
                .Where(x => houseLocations.ContainsKey(x.Reservation.TinyHouseID))
                .GroupBy(x => houseLocations[x.Reservation.TinyHouseID])
                .Select(g => new { Location = g.Key, Amount = g.Sum(x => x.Payment.Amount) })
                .ToDictionary(x => x.Location, x => x.Amount);
            ViewBag.LocationPayments = locationPayments;

            // En çok gelir getiren evler (stored procedure'den gelmeye devam)
            var topHouses = incomeReport
                .OrderByDescending(r => r.TotalIncome)
                .Take(5)
                .Select(r => new { HouseName = r.HouseName, Amount = r.TotalIncome })
                .ToList();
            ViewBag.TopHouses = topHouses;

            // ViewModel oluştur
            var viewModel = new HostPaymentsViewModel
            {
                Payments = payments,
                IncomeReport = incomeReport
            };

            return View(viewModel);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Veriler yüklenirken bir hata oluştu: " + ex.Message;
            return View(new HostPaymentsViewModel());
        }
    }

    [Authorize(Roles = "Host,Admin")]
    public async Task<IActionResult> Reviews()
    {
        var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
        var userInDb = await _userService.GetUserByIdAsync(userId);
        if (userInDb == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Host'un evlerine yapılan yorumları al
        var comments = await _commentService.GetCommentsByHostIdAsync(userId);

        // Her yorum için verilen cevapları da al
        var commentAnswers = new Dictionary<int, CommentAnswer>();
        foreach (var comment in comments)
        {
            var answers = await _commentService.GetAnswersByCommentIdAsync(comment.CommentID);
            if (answers.Any())
            {
                commentAnswers[comment.CommentID] = answers.FirstOrDefault();
            }
        }

        ViewBag.CommentAnswers = commentAnswers;

        return View(comments);
    }

    [Authorize(Roles = "Host,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCommentAnswer([FromBody] CommentAnswer commentAnswer)
    {
        if (string.IsNullOrEmpty(commentAnswer.Answer))
        {
            return Json(new { success = false, message = "Cevap metni boş olamaz." });
        }

        try
        {
            var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
            commentAnswer.UserID = userId;

            // Cevabı ekle
            var addedAnswer = await _commentService.AddCommentAnswerAsync(commentAnswer);

            // Yorum sahibine bildirim gönder
            using (var connection = _context.CreateConnection())
            {
                var sql = @"SELECT c.*, t.Name as HouseTitle, u.Username as HostName, c.UserID as CommentUserId
                           FROM Comments c
                           INNER JOIN TinyHouses t ON c.TinyHouseID = t.TinyHouseID
                           INNER JOIN Users u ON u.UserID = @HostId
                           WHERE c.CommentID = @CommentId";
                
                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(sql, new 
                { 
                    HostId = userId,
                    CommentId = commentAnswer.CommentID 
                });

                if (result != null)
                {
                    // ParentComment'i ayarla
                    addedAnswer.ParentComment = new Comment 
                    { 
                        UserID = result.CommentUserId,
                        TinyHouseID = result.TinyHouseID
                    };

                    await _notificationService.SendCommentAnswerNotificationAsync(
                        addedAnswer,
                        result.HouseTitle,
                        result.HostName
                    );
                }
            }

            return Json(new { success = true });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Cevap kaydedilirken bir hata oluştu: " + ex.Message });
        }
    }
    
    [Authorize(Roles = "Host,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCommentAnswer([FromBody] CommentAnswer commentAnswer)
    {
        if (string.IsNullOrEmpty(commentAnswer.Answer))
        {
            return Json(new { success = false, message = "Cevap metni boş olamaz." });
        }

        try
        {
            var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");

            // Cevabın gerçekten kullanıcıya ait olup olmadığını kontrol et
            var existingAnswer = await _commentService.GetCommentAnswerByIdAsync(commentAnswer.CommentAnswerID);
            if (existingAnswer == null || existingAnswer.UserID != userId)
            {
                return Json(new { success = false, message = "Bu cevabı düzenleme yetkiniz yok." });
            }

            // Yalnızca güncellenecek alanları içeren yeni bir nesne oluştur
            var updatedAnswer = new CommentAnswer
            {
                CommentAnswerID = existingAnswer.CommentAnswerID,
                UserID = existingAnswer.UserID,
                CommentID = existingAnswer.CommentID,
                Answer = commentAnswer.Answer,
                CreatedAt = existingAnswer.CreatedAt,
                UpdatedAt = DateTime.Now
            };

            // Güncellemeyi kaydet
            await _commentService.UpdateCommentAnswerAsync(updatedAnswer);

            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Cevap güncellenirken bir hata oluştu: " + ex.Message });
        }
    }
    
}