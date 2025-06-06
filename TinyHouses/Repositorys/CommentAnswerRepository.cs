using Dapper;
using TinyHouses.Context;
using TinyHouses.Models;

namespace TinyHouses.Repositories;

public class CommentAnswerRepository : GenericRepository<CommentAnswer>
{
    public CommentAnswerRepository(DapperContext context) : base(context, "CommentAnswers")
    {
    }

    public async Task<IEnumerable<CommentAnswer>> GetAnswersByCommentIdAsync(int commentId)
    {
        const string sql = @"
            SELECT ca.*, u.Username
            FROM CommentAnswers ca
            INNER JOIN Users u ON ca.UserID = u.UserID
            WHERE ca.CommentID = @CommentId
            ORDER BY ca.CreatedAt ASC";

        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<CommentAnswer, User, CommentAnswer>(sql,
            (answer, user) => {
                answer.User = user;
                return answer;
            },
            new { CommentId = commentId },
            splitOn: "Username");
    }

    public async Task<IEnumerable<CommentAnswer>> GetAnswersByUserIdAsync(int userId)
    {
        const string sql = @"
            SELECT ca.*, c.CommentText, c.TinyHouseID, u.Username
            FROM CommentAnswers ca
            INNER JOIN Comments c ON ca.CommentID = c.CommentID
            INNER JOIN Users u ON ca.UserID = u.UserID
            WHERE ca.UserID = @UserId
            ORDER BY ca.CreatedAt DESC";

        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<CommentAnswer, Comment, User, CommentAnswer>(sql,
            (answer, comment, user) => {
                answer.ParentComment = comment;
                answer.User = user;
                return answer;
            },
            new { UserId = userId },
            splitOn: "CommentText,Username");
    }

    public async Task<bool> IsHouseOwnerAsync(int userId, int commentId)
    {
        const string sql = @"
            SELECT COUNT(*) 
            FROM Comments c
            INNER JOIN TinyHouses t ON c.TinyHouseID = t.TinyHouseID
            WHERE c.CommentID = @CommentId AND t.OwnerID = @UserId";

        using var connection = _context.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(sql, new { CommentId = commentId, UserId = userId });
        return count > 0;
    }
    
    public async Task<bool> UpdateAsync(CommentAnswer entity)
    {
        try
        {
            using var connection = _context.CreateConnection();
            var sql = @"
            UPDATE CommentAnswers 
            SET UserID = @UserID, 
                CommentID = @CommentID, 
                Answer = @Answer, 
                CreatedAt = @CreatedAt, 
                UpdatedAt = @UpdatedAt 
            WHERE CommentAnswerID = @CommentAnswerID";

            var parameters = new
            {
                entity.CommentAnswerID,
                entity.UserID,
                entity.CommentID,
                entity.Answer,
                entity.CreatedAt,
                entity.UpdatedAt
            };

            var result = await connection.ExecuteAsync(sql, parameters);
            return result > 0;
        }
        catch (Exception ex)
        {
            // Hata günlüğe kaydedilebilir
            return false;
        }
    }

    public async Task<CommentAnswer> AddAsync(CommentAnswer entity)
    {
        using var connection = _context.CreateConnection();
        var sql = @"
            INSERT INTO CommentAnswers (UserID, CommentID, Answer, CreatedAt)
            VALUES (@UserID, @CommentID, @Answer, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int)";
        var id = await connection.QuerySingleAsync<int>(sql, new
        {
            entity.UserID,
            entity.CommentID,
            entity.Answer,
            entity.CreatedAt
        });
        entity.CommentAnswerID = id;
        return entity;
    }
}