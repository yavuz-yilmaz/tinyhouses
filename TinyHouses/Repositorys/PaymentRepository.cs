using Dapper;
using TinyHouses.Context;
using TinyHouses.Models;

namespace TinyHouses.Repositories;

public class PaymentRepository : GenericRepository<Payment>
{
    public PaymentRepository(DapperContext context) : base(context, "Payments")
    {
    }

    public async Task<IEnumerable<Payment>> GetReservationPaymentsAsync(int reservationId)
    {
        const string sql = @"
            SELECT 
                PaymentID,
                ReservationID,
                Amount,
                PaymentDate,
                PaymentMethod,
                Status
            FROM Payments 
            WHERE ReservationID = @ReservationId";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Payment>(sql, new { ReservationId = reservationId });
    }

    public async Task<Payment?> GetLatestPaymentAsync(int reservationId)
    {
        const string sql = @"
            SELECT TOP 1
                PaymentID,
                ReservationID,
                Amount,
                PaymentDate,
                PaymentMethod,
                Status
            FROM Payments 
            WHERE ReservationID = @ReservationId
            ORDER BY PaymentDate DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Payment>(sql, new { ReservationId = reservationId });
    }

    public async Task<IEnumerable<Payment>> GetUserPaymentsAsync(int userId)
    {
        const string sql = @"
            SELECT 
                PaymentID,
                UserID,
                ReservationID,
                Amount,
                PaymentDate,
                PaymentMethod,
                Status
            FROM Payments 
            WHERE UserID = @UserId";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Payment>(sql, new { UserId = userId });
    }
    
    public async Task<Payment> GetPaymentByReservationIdAsync(int reservationId)
    {
        const string sql = @"
        SELECT 
            PaymentID,
            ReservationID,
            Amount,
            PaymentDate,
            PaymentMethod,
            Status,
            CreatedAt
        FROM Payments 
        WHERE ReservationID = @reservationId";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Payment>(sql, new { reservationId });
    }
    
    public async Task<bool> UpdatePaymentStatusAsync(int paymentId, string status, DateTime? paymentDate, string paymentMethod)
    {
        const string sql = @"
        UPDATE Payments
        SET Status = @Status, 
            PaymentDate = @PaymentDate, 
            PaymentMethod = @PaymentMethod
        WHERE PaymentID = @PaymentID";

        using var connection = _context.CreateConnection();
        var parameters = new
        {
            PaymentID = paymentId,
            Status = status,
            PaymentDate = paymentDate,
            PaymentMethod = paymentMethod
        };
    
        var affectedRows = await connection.ExecuteAsync(sql, parameters);
        return affectedRows > 0;
    }

    public async Task<IEnumerable<Payment>> GetAllPaymentsWithUserNameAsync()
    {
        const string sql = @"
            SELECT p.*, u.UserName
            FROM Payments p
            LEFT JOIN Users u ON p.UserID = u.UserID
        ";
        using var connection = _context.CreateConnection();
        var payments = await connection.QueryAsync<Payment>(sql);
        return payments;
    }

    public async Task<IEnumerable<Payment>> GetUserPaymentsWithUserNameAsync(int userId)
    {
        const string sql = @"
            SELECT p.*, u.UserName
            FROM Payments p
            LEFT JOIN Users u ON p.UserID = u.UserID
            WHERE p.UserID = @UserId
        ";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Payment>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<Payment>> SearchPaymentsWithUserNameAsync(string searchTerm)
    {
        var sql = @"
            SELECT p.*, u.UserName
            FROM Payments p
            LEFT JOIN Users u ON p.UserID = u.UserID
            WHERE (@SearchTerm IS NULL OR
                   u.UserName LIKE @LikeTerm OR
                   CAST(p.ReservationID AS NVARCHAR) LIKE @LikeTerm OR
                   p.Status LIKE @LikeTerm
            )";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Payment>(sql, new { SearchTerm = searchTerm, LikeTerm = $"%{searchTerm}%" });
    }
    
    // PaymentRepository sınıfına eklenmeli
    public async Task<IEnumerable<Payment>> GetPaymentsForHostInDateRangeAsync(int hostId, DateTime startDate, DateTime endDate)
    {
        var sql = @"
        SELECT p.*
        FROM Payments p
        INNER JOIN Reservations r ON p.ReservationID = r.ReservationID
        INNER JOIN TinyHouses t ON r.TinyHouseID = t.TinyHouseID
        WHERE t.OwnerID = @HostId
          AND p.PaymentDate BETWEEN @StartDate AND @EndDate
          AND p.Status = 'Completed'";
    
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Payment>(sql, 
            new { HostId = hostId, StartDate = startDate, EndDate = endDate });
    }

    public async Task<IEnumerable<Payment>> GetPaymentsByReservationIdsAsync(IEnumerable<int> reservationIds)
    {
        const string sql = @"
            SELECT 
                PaymentID,
                ReservationID,
                UserID,
                Amount,
                PaymentDate,
                PaymentMethod,
                Status,
                CreatedAt
            FROM Payments
            WHERE ReservationID IN @ReservationIds";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Payment>(sql, new { ReservationIds = reservationIds });
    }
} 