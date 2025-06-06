using TinyHouses.Models;
using TinyHouses.Repositories;

namespace TinyHouses.Services;

public class CommentService
{
    private readonly CommentRepository _commentRepository;
    private readonly CommentAnswerRepository _commentAnswerRepository;

    public CommentService(CommentRepository commentRepository, CommentAnswerRepository commentAnswerRepository)
    {
        _commentRepository = commentRepository;
        _commentAnswerRepository = commentAnswerRepository;
    }

    // Comment işlemleri
    public async Task<IEnumerable<Comment>> GetAllCommentsAsync()
    {
        return await _commentRepository.GetAllAsync();
    }

    public async Task<Comment?> GetCommentByIdAsync(int id)
    {
        return await _commentRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Comment>> GetCommentsByTinyHouseIdAsync(int tinyHouseId)
    {
        return await _commentRepository.GetCommentsByTinyHouseIdAsync(tinyHouseId);
    }

    public async Task<IEnumerable<Comment>> GetCommentsByUserIdAsync(int userId)
    {
        return await _commentRepository.GetCommentsByUserIdAsync(userId);
    }

    public async Task<IEnumerable<Comment>> GetCommentsByHostIdAsync(int hostId)
    {
        return await _commentRepository.GetCommentsByHostIdAsync(hostId);
    }

    public async Task<bool> CanUserCommentAsync(int userId, int tinyHouseId)
    {
        return await _commentRepository.HasUserStayedInHouseAsync(userId, tinyHouseId);
    }

    public async Task<Comment> CreateCommentAsync(Comment comment)
    {
        if (comment.CreatedAt == default)
            comment.CreatedAt = DateTime.Now;
            
        // Sadece evde konaklayan kişiler yorum yapabilir
        if (!await CanUserCommentAsync(comment.UserID, comment.TinyHouseID))
            throw new UnauthorizedAccessException("Sadece daha önce konakladığınız evlere yorum yapabilirsiniz.");
            
        return await _commentRepository.AddAsync(comment);
    }

    public async Task<bool> UpdateCommentAsync(Comment comment)
    {
        return await _commentRepository.UpdateAsync(comment);
    }

    public async Task<bool> DeleteCommentAsync(int id)
    {
        return await _commentRepository.DeleteAsync(id);
    }

    // CommentAnswer işlemleri
    public async Task<IEnumerable<CommentAnswer>> GetAnswersByCommentIdAsync(int commentId)
    {
        return await _commentAnswerRepository.GetAnswersByCommentIdAsync(commentId);
    }
    
    public async Task<CommentAnswer?> GetCommentAnswerByIdAsync(int id)
    {
        return await _commentAnswerRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<CommentAnswer>> GetAnswersByUserIdAsync(int userId)
    {
        return await _commentAnswerRepository.GetAnswersByUserIdAsync(userId);
    }

    public async Task<CommentAnswer> AddCommentAnswerAsync(CommentAnswer answer)
    {
        if (answer.CreatedAt == default)
            answer.CreatedAt = DateTime.Now;
            
        // Sadece ev sahipleri cevap verebilir
        if (!await _commentAnswerRepository.IsHouseOwnerAsync(answer.UserID, answer.CommentID))
            throw new UnauthorizedAccessException("Sadece kendi ilanlarınıza yapılan yorumlara cevap verebilirsiniz.");
            
        return await _commentAnswerRepository.AddAsync(answer);
    }

    public async Task<bool> UpdateCommentAnswerAsync(CommentAnswer answer)
    {
        return await _commentAnswerRepository.UpdateAsync(answer);
    }

    public async Task<bool> DeleteCommentAnswerAsync(int id)
    {
        return await _commentAnswerRepository.DeleteAsync(id);
    }

    public async Task<int> GetTotalCommentCountAsync()
    {
        return await _commentRepository.GetTotalCommentCountAsync();
    }

    public async Task<double> GetAverageStarAsync()
    {
        return await _commentRepository.GetAverageStarAsync();
    }
}