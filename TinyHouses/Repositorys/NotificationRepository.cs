using Dapper;
using TinyHouses.Context;
using TinyHouses.Models;

namespace TinyHouses.Repositories;

public class NotificationRepository : GenericRepository<Notification>
{
    public NotificationRepository(DapperContext context) : base(context, "Notifications")
    {
    }

    public async Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(int userId)
    {
        const string sql = "SELECT * FROM dbo.fn_GetUnreadNotifications(@UserID)"; // Database Function
        using var connection = _context.CreateConnection(); 
        return await connection.QueryAsync<Notification>(sql, new { UserID = userId });
    }

    public async Task<bool> MarkAsReadAsync(int notificationId)
    {
        const string sql = @"
            UPDATE Notifications
            SET IsRead = 1
            WHERE NotificationID = @NotificationID";

        using var connection = _context.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { NotificationID = notificationId });
        return affectedRows > 0;
    }

    public async Task<int> CreateNotificationAsync(Notification notification)
    {
        // Önce bildirimi ekle
        const string insertSql = @"
            INSERT INTO Notifications (UserID, Title, Message)
            VALUES (@UserID, @Title, @Message)";

        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(insertSql, new
        {
            UserID = notification.UserID,
            Title = notification.Title,
            Message = notification.Message
        });

        // Sonra eklenen bildirimi fonksiyon ile al
        const string selectSql = "SELECT * FROM dbo.fn_CreateNotification(@UserID, @Title, @Message)"; // Database Function
        var result = await connection.QuerySingleAsync<Notification>(selectSql, new
        {
            UserID = notification.UserID,
            Title = notification.Title,
            Message = notification.Message
        });

        return result.NotificationID;
    }
} 