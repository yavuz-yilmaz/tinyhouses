using TinyHouses.Models;
using TinyHouses.Repositories;

namespace TinyHouses.Services;

public class NotificationService
{
    private readonly NotificationRepository _notificationRepository;
    private readonly IEmailService _emailService;

    public NotificationService(NotificationRepository notificationRepository, IEmailService emailService)
    {
        _notificationRepository = notificationRepository;
        _emailService = emailService;
    }

    public async Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(int userId)
    {
        return await _notificationRepository.GetUnreadNotificationsAsync(userId);
    }

    public async Task<bool> MarkAsReadAsync(int notificationId)
    {
        return await _notificationRepository.MarkAsReadAsync(notificationId);
    }

    public async Task SendReservationApprovalNotificationAsync(Reservation reservation, string userEmail)
    {
        if (string.IsNullOrEmpty(userEmail))
        {
            return;
        }

        var notification = new Notification
        {
            UserID = reservation.UserID,
            Title = "Rezervasyon Onaylandı",
            Message = $"Rezervasyonunuz onaylandı. Rezervasyon detayları: {reservation.StartDate:d} - {reservation.EndDate:d}",
            IsRead = false,
            CreatedAt = DateTime.Now
        };

        await _notificationRepository.CreateNotificationAsync(notification);

        // E-posta gönder
        var emailBody = $@"
            <h2>Rezervasyon Onaylandı</h2>
            <p>Sayın Müşterimiz,</p>
            <p>Rezervasyonunuz onaylanmıştır.</p>
            <p><strong>Rezervasyon Detayları:</strong></p>
            <ul>
                <li>Giriş Tarihi: {reservation.StartDate:d}</li>
                <li>Çıkış Tarihi: {reservation.EndDate:d}</li>
                <li>Durum: Onaylandı</li>
            </ul>
            <p>İyi tatiller dileriz!</p>";

        await _emailService.SendEmailAsync(userEmail, "Rezervasyon Onaylandı", emailBody);
    }

    public async Task SendCommentNotificationAsync(Comment comment, string houseTitle, string commenterName)
    {
        var notification = new Notification
        {
            UserID = comment.UserID,
            Title = "Yeni Yorum",
            Message = $"{houseTitle} ilanınıza {commenterName} tarafından yorum gelmiştir",
            IsRead = false,
            CreatedAt = DateTime.Now
        };

        await _notificationRepository.CreateNotificationAsync(notification);
    }

    public async Task SendCommentAnswerNotificationAsync(CommentAnswer answer, string houseTitle, string hostName)
    {
        var notification = new Notification
        {
            UserID = answer.ParentComment.UserID,
            Title = "Yorumunuza Yanıt",
            Message = $"{hostName} tarafından {houseTitle} ilanındaki yorumunuza yanıt verildi",
            IsRead = false,
            CreatedAt = DateTime.Now
        };

        await _notificationRepository.CreateNotificationAsync(notification);
    }

    public async Task SendPaymentCompletionNotificationAsync(Payment payment, string userEmail, TinyHouse house, Reservation reservation)
    {
        if (string.IsNullOrEmpty(userEmail))
        {
            return;
        }

        var notification = new Notification
        {
            UserID = payment.UserID,
            Title = "Ödeme Başarılı",
            Message = "Ödeme başarılı, detaylar e-postanızdadır.",
            IsRead = false,
            CreatedAt = DateTime.Now
        };

        await _notificationRepository.CreateNotificationAsync(notification);

        // E-posta gönder
        var emailBody = $@"
            <h2>Ödeme Başarıyla Tamamlandı</h2>
            <p>Sayın Müşterimiz,</p>
            <p>Ödemeniz başarıyla tamamlanmıştır.</p>
            <p><strong>Ödeme Detayları:</strong></p>
            <ul>
                <li>Ev: {house.Name}</li>
                <li>Konum: {house.Location}</li>
                <li>Giriş Tarihi: {reservation.StartDate:d}</li>
                <li>Çıkış Tarihi: {reservation.EndDate:d}</li>
                <li>Toplam Tutar: {payment.Amount:C}</li>
                <li>Ödeme Tarihi: {payment.PaymentDate?.ToString("dd.MM.yyyy HH:mm") ?? DateTime.Now.ToString("dd.MM.yyyy HH:mm")}</li>
                <li>Ödeme Yöntemi: {payment.PaymentMethod}</li>
            </ul>
            <p>İyi tatiller dileriz!</p>";

        await _emailService.SendEmailAsync(userEmail, "Ödeme Başarılı", emailBody);
    }

    public async Task SendReservationRejectionNotificationAsync(Reservation reservation, string userEmail)
    {
        if (string.IsNullOrEmpty(userEmail))
        {
            return;
        }

        var notification = new Notification
        {
            UserID = reservation.UserID,
            Title = "Rezervasyon Reddedildi",
            Message = "Rezervasyon talebiniz reddedildi.",
            IsRead = false,
            CreatedAt = DateTime.Now
        };

        await _notificationRepository.CreateNotificationAsync(notification);

        // E-posta gönder
        var emailBody = $@"
            <h2>Rezervasyon Reddedildi</h2>
            <p>Sayın Müşterimiz,</p>
            <p>Rezervasyon talebiniz reddedilmiştir.</p>
            <p><strong>Rezervasyon Detayları:</strong></p>
            <ul>
                <li>Giriş Tarihi: {reservation.StartDate:d}</li>
                <li>Çıkış Tarihi: {reservation.EndDate:d}</li>
                <li>Durum: Reddedildi</li>
            </ul>
            <p>Başka bir ev için rezervasyon yapmak isterseniz, sitemizi ziyaret edebilirsiniz.</p>
            <p>İyi günler dileriz.</p>";

        await _emailService.SendEmailAsync(userEmail, "Rezervasyon Reddedildi", emailBody);
    }
} 