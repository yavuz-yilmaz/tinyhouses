using TinyHouses.DTOs;
using TinyHouses.Models;
using TinyHouses.Repositories;
using Microsoft.AspNetCore.Http;

namespace TinyHouses.Services;

public class UserService
{
    private readonly UserRepository _userRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(UserRepository userRepository, IHttpContextAccessor httpContextAccessor)
    {
        _userRepository = userRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public async Task<IEnumerable<User>> SearchUsersAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllUsersAsync();

        return await _userRepository.SearchUsersAsync(searchTerm);
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _userRepository.GetUserByEmailAsync(email);
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        return await _userRepository.GetUserByUsernameAsync(username);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        return await _userRepository.AddAsync(user);
    }

    public async Task<bool> UpdateUserAsync(User user)
    {
        return await _userRepository.UpdateAsync(user);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        return await _userRepository.DeleteAsync(id);
    }

    public async Task<User> RegisterUserAsync(RegisterUserDto registerUserDto)
    {
        // Email ve kullanıcı adı kontrolü
        var existingUserByEmail = await _userRepository.GetUserByEmailAsync(registerUserDto.Email);
        if (existingUserByEmail != null)
        {
            throw new Exception("Bu email adresi zaten kayıtlı.");
        }

        var existingUserByUsername = await _userRepository.GetUserByUsernameAsync(registerUserDto.Username);
        if (existingUserByUsername != null)
        {
            throw new Exception("Bu kullanıcı adı zaten kullanılıyor.");
        }

        // Yeni kullanıcı oluştur
        var user = new User
        {
            Username = registerUserDto.Username,
            Email = registerUserDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerUserDto.Password),
            Fullname = registerUserDto.Fullname,
            Role = registerUserDto.Role,
            IsActive = true
        };

        return await _userRepository.AddAsync(user);
    }

    public async Task<User?> ValidateUserAsync(string email, string password)
    {
        var user = await _userRepository.GetUserByEmailAsync(email);
        if (user == null)
        {
            return null;
        }

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            return null;
        }

        return user;
    }

    public async Task<int> GetTotalUsersCountAsync()
    {
        return await _userRepository.GetCountAsync();
    }

    public async Task<int> GetActiveUsersCountAsync()
    {
        return await _userRepository.GetActiveUsersCountAsync();
    }

    public async Task<int> GetInactiveUsersCountAsync()
    {
        return await _userRepository.GetInactiveUsersCountAsync();
    }

    public async Task<int> GetUsersRegisteredLastMonthCountAsync()
    {
        return await _userRepository.GetUsersRegisteredLastMonthCountAsync();
    }

    public int GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst("UserID");
        return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
    }
}