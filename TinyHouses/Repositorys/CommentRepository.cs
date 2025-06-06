using Dapper;
using TinyHouses.Context;
using TinyHouses.Models;

namespace TinyHouses.Repositories;

public class CommentRepository : GenericRepository<Comment>
{
    public CommentRepository(DapperContext context) : base(context, "Comments")
    {
    }

    public async Task<IEnumerable<Comment>> GetCommentsByTinyHouseIdAsync(int tinyHouseId)
    {
        const string sql = @"
            SELECT c.*, u.Username, u.Email
            FROM Comments c
            INNER JOIN Users u ON c.UserID = u.UserID
            WHERE c.TinyHouseID = @TinyHouseId
            ORDER BY c.CreatedAt DESC";

        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Comment, User, Comment>(sql,
            (comment, user) => {
                comment.User = user;
                return comment;
            },
            new { TinyHouseId = tinyHouseId },
            splitOn: "Username");
    }

    public async Task<IEnumerable<Comment>> GetCommentsByUserIdAsync(int userId)
    {
        const string sql = @"
            SELECT c.*, t.Name as TinyHouseName, t.ImageUrl
            FROM Comments c
            INNER JOIN TinyHouses t ON c.TinyHouseID = t.TinyHouseID
            WHERE c.UserID = @UserId
            ORDER BY c.CreatedAt DESC";

        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Comment, TinyHouse, Comment>(sql,
            (comment, tinyHouse) => {
                comment.TinyHouse = tinyHouse;
                return comment;
            },
            new { UserId = userId },
            splitOn: "TinyHouseName");
    }

    public async Task<IEnumerable<Comment>> GetCommentsByHostIdAsync(int hostId)
    {
        const string sql = @"
        SELECT c.*, u.Username, u.Email, t.TinyHouseID, t.Name, t.Location, t.PricePerNight, t.ImageUrl, t.IsAvailable, t.IsPopular, t.OwnerID, t.CreatedAt as THCreatedAt
        FROM Comments c
        INNER JOIN TinyHouses t ON c.TinyHouseID = t.TinyHouseID
        INNER JOIN Users u ON c.UserID = u.UserID
        WHERE t.OwnerID = @HostId
        ORDER BY c.CreatedAt DESC";

        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Comment, User, TinyHouse, Comment>(sql,
            (comment, user, tinyHouse) => {
                comment.User = user;
                comment.TinyHouse = tinyHouse;
                return comment;
            },
            new { HostId = hostId },
            splitOn: "Username,TinyHouseID");
    }

    public async Task<bool> HasUserStayedInHouseAsync(int userId, int tinyHouseId)
    {
        const string sql = @"
            SELECT COUNT(*) 
            FROM Reservations r
            WHERE r.UserID = @UserId 
              AND r.TinyHouseID = @TinyHouseId
              AND r.EndDate < GETDATE()";

        using var connection = _context.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(sql, new { UserId = userId, TinyHouseId = tinyHouseId });
        return count > 0;
    }

    public async Task<int> GetTotalCommentCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Comments";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<double> GetAverageStarAsync()
    {
        const string sql = "SELECT AVG(CAST(Star AS FLOAT)) FROM Comments";
        using var connection = _context.CreateConnection();
        var result = await connection.ExecuteScalarAsync<double?>(sql);
        return result ?? 0;
    }
}