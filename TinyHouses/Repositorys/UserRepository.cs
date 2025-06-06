using Dapper;
using TinyHouses.Context;
using TinyHouses.Models;

namespace TinyHouses.Repositories;

public class UserRepository : GenericRepository<User>
{
    public UserRepository(DapperContext context) : base(context, "Users")
    {
    }
    
    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        const string sql = @"
            SELECT 
                UserID,
                Username,
                Email,
                PasswordHash,
                Fullname,
                IsActive,
                Role
            FROM Users 
            WHERE Username = @Username";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
    }
    
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        const string sql = @"
            SELECT 
                UserID,
                Username,
                Email,
                PasswordHash,
                Fullname,
                IsActive,
                Role
            FROM Users 
            WHERE Email = @Email";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
    }

    public override async Task<User> AddAsync(User entity)
    {
        const string sql = @"
            INSERT INTO Users (Username, Email, PasswordHash, Fullname, IsActive, Role)
            VALUES (@Username, @Email, @PasswordHash, @Fullname, @IsActive, @Role);
            SELECT CAST(SCOPE_IDENTITY() as int)";

        using var connection = _context.CreateConnection();
        var id = await connection.QuerySingleAsync<int>(sql, entity);
        entity.UserID = id;
        return entity;
    }

    public new async Task<IEnumerable<User>> GetAllAsync()
    {
        const string sql = @"
            SELECT 
                UserID,
                Username,
                Email,
                Fullname,
                Role,
                IsActive
            FROM Users";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<User>(sql);
    }

    public async Task<IEnumerable<User>> SearchUsersAsync(string searchTerm)
    {
        const string sql = @"
            SELECT 
                UserID,
                Username,
                Email,
                Fullname,
                Role,
                IsActive
            FROM Users
            WHERE Username LIKE @SearchTerm
            OR Email LIKE @SearchTerm
            OR Fullname LIKE @SearchTerm";

        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<User>(sql, new { SearchTerm = $"%{searchTerm}%" });
    }

    public async Task<int> GetUsersRegisteredLastMonthCountAsync()
    {
        const string sql = @"
            SELECT COUNT(*)
            FROM Users
            WHERE CreatedAt >= DATEADD(MONTH, -1, GETDATE())";

        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetTotalUsersCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Users";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetActiveUsersCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Users WHERE IsActive = 1";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetInactiveUsersCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Users WHERE IsActive = 0";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }
}