using Dapper;
using TinyHouses.Context;
using TinyHouses.Models;

namespace TinyHouses.Repositories;

public class ReservationRepository : GenericRepository<Reservation>
{
    public ReservationRepository(DapperContext context) : base(context, "Reservations")
    {
    }

    public async Task<IEnumerable<Reservation>> GetUserReservationsAsync(int userId)
    {
        const string sql = @"
        SELECT 
            r.ReservationID,
            r.UserID,
            r.TinyHouseID,
            r.StartDate,
            r.EndDate,
            r.Status,
            t.TinyHouseID,
            t.Name,
            t.Location,
            t.PricePerNight,
            t.IsAvailable,
            t.IsPopular,
            t.ImageUrl,
            t.OwnerID
        FROM Reservations r
        INNER JOIN TinyHouses t ON r.TinyHouseID = t.TinyHouseID
        WHERE r.UserID = @UserId";

        using var connection = _context.CreateConnection();

        return await connection.QueryAsync<Reservation, TinyHouse, Reservation>(
            sql,
            (reservation, tinyHouse) =>
            {
                reservation.TinyHouse = tinyHouse;
                return reservation;
            },
            new { UserId = userId },
            splitOn: "TinyHouseID"
        );
    }

    public async Task<IEnumerable<Reservation>> GetHouseReservationsAsync(int houseId)
    {
        const string sql = @"
            SELECT 
                r.ReservationID,
                r.UserID,
                r.TinyHouseID,
                r.StartDate,
                r.EndDate,
                r.Status,
                u.Username,
                u.Email
            FROM Reservations r
            INNER JOIN Users u ON r.UserID = u.UserID
            WHERE r.TinyHouseID = @HouseId";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Reservation>(sql, new { HouseId = houseId });
    }

    public async Task<bool> IsHouseAvailableAsync(int houseId, DateTime startDate, DateTime endDate)
    {
        const string sql = @"
        SELECT COUNT(*) 
        FROM Reservations 
        WHERE TinyHouseID = @HouseId 
        AND Status NOT IN ('Cancelled', 'Rejected')
        AND (StartDate < @EndDate AND EndDate > @StartDate)";
    
        using var connection = _context.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(sql, new { HouseId = houseId, StartDate = startDate, EndDate = endDate });
        return count == 0;
    }

    public override async Task<bool> UpdateAsync(Reservation reservation)
    {
        const string sql = @"
        UPDATE Reservations
        SET UserID = @UserID,
            TinyHouseID = @TinyHouseID,
            StartDate = @StartDate,
            EndDate = @EndDate,
            Status = @Status
        WHERE ReservationID = @ReservationID";

        using var connection = _context.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new
        {
            reservation.UserID,
            reservation.TinyHouseID,
            reservation.StartDate,
            reservation.EndDate,
            reservation.Status,
            reservation.ReservationID
        });
    
        return affectedRows > 0;
    }

    public async Task<IEnumerable<Reservation>> GetAllReservationsWithDetailsAsync()
    {
        const string sql = @"
            SELECT 
                r.ReservationID,
                r.UserID,
                r.TinyHouseID,
                r.StartDate,
                r.EndDate,
                r.Status,
                t.TinyHouseID,
                t.Name,
                t.Location,
                t.PricePerNight,
                t.IsAvailable,
                t.IsPopular,
                t.ImageUrl,
                t.OwnerID,
                u.UserID,
                u.Username,
                u.Email,
                u.Fullname,
                u.Role,
                u.IsActive
            FROM Reservations r
            INNER JOIN TinyHouses t ON r.TinyHouseID = t.TinyHouseID
            INNER JOIN Users u ON r.UserID = u.UserID";

        using var connection = _context.CreateConnection();

        var reservationDict = new Dictionary<int, Reservation>();

        await connection.QueryAsync<Reservation, TinyHouse, User, Reservation>(
            sql,
            (reservation, tinyHouse, user) =>
            {
                if (!reservationDict.TryGetValue(reservation.ReservationID, out var reservationEntry))
                {
                    reservationEntry = reservation;
                    reservationDict.Add(reservation.ReservationID, reservationEntry);
                }

                reservationEntry.TinyHouse = tinyHouse;
                reservationEntry.User = user;
                return reservationEntry;
            },
            splitOn: "TinyHouseID,UserID"
        );

        return reservationDict.Values;
    }

    public async Task<int> GetTotalReservationsCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Reservations";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetCompletedReservationsCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Reservations WHERE Status = 'Completed'";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetActiveTenantCountAsync()
    {
        const string sql = @"
            SELECT COUNT(DISTINCT UserID) 
            FROM Reservations 
            WHERE Status = 'Approved' 
            AND EndDate >= GETDATE()";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetActiveHostCountByReservationAsync()
    {
        const string sql = @"
            SELECT COUNT(DISTINCT t.OwnerID)
            FROM Reservations r
            INNER JOIN TinyHouses t ON r.TinyHouseID = t.TinyHouseID
            WHERE r.Status = 'Approved'
            AND r.EndDate >= GETDATE()";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetActiveTenantWithReservationCountAsync()
    {
        const string sql = @"
            SELECT COUNT(DISTINCT UserID)
            FROM Reservations
            WHERE Status = 'Approved'
            AND EndDate >= GETDATE()";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<IEnumerable<(string Location, int ReservationCount)>> GetReservationCountByLocationAsync()
    {
        const string sql = @"
            SELECT t.Location, COUNT(*) as ReservationCount
            FROM Reservations r
            INNER JOIN TinyHouses t ON r.TinyHouseID = t.TinyHouseID
            GROUP BY t.Location";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<(string Location, int ReservationCount)>(sql);
    }
    
    // ReservationRepository sınıfına eklenecek
    public async Task<IEnumerable<Reservation>> GetReservationsByHouseIdsAsync(List<int> houseIds)
    {
        if (houseIds == null || !houseIds.Any())
        {
            return new List<Reservation>();
        }

        var sql = @"
        SELECT 
            r.ReservationID,
            r.UserID,
            r.TinyHouseID,
            r.StartDate,
            r.EndDate,
            r.Status,
            t.TinyHouseID,
            t.Name,
            t.Location,
            t.PricePerNight,
            t.IsAvailable,
            t.IsPopular,
            t.ImageUrl,
            t.OwnerID,
            u.UserID,
            u.Username,
            u.Email,
            u.Fullname,
            u.Role,
            u.IsActive
        FROM Reservations r
        INNER JOIN TinyHouses t ON r.TinyHouseID = t.TinyHouseID
        INNER JOIN Users u ON r.UserID = u.UserID
        WHERE r.TinyHouseID IN @HouseIds";

        using var connection = _context.CreateConnection();
    
        var reservationDict = new Dictionary<int, Reservation>();

        await connection.QueryAsync<Reservation, TinyHouse, User, Reservation>(
            sql,
            (reservation, tinyHouse, user) =>
            {
                if (!reservationDict.TryGetValue(reservation.ReservationID, out var reservationEntry))
                {
                    reservationEntry = reservation;
                    reservationDict.Add(reservation.ReservationID, reservationEntry);
                }

                reservationEntry.TinyHouse = tinyHouse;
                reservationEntry.User = user;
                return reservationEntry;
            },
            new { HouseIds = houseIds },
            splitOn: "TinyHouseID,UserID"
        );

        return reservationDict.Values;
    }

    public async Task<ReservationStatistics> GetReservationStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null) // Stored Procedure
    {
        const string sql = "EXEC GetReservationStatistics @StartDate, @EndDate";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<ReservationStatistics>(sql, new { StartDate = startDate, EndDate = endDate });
    }
} 