using System.ComponentModel.DataAnnotations;

namespace TinyHouses.DTOs;

public class RegisterUserDto
{
    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad soyad en az 5 karakter uzunluğunda olmalı.", MinimumLength = 5)]
    public string Fullname { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Kullanıcı adı en az 3 karakter uzunluğunda olmalı", MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Şifre zorunludur.")]
    [DataType(DataType.Password)]
    [StringLength(100, ErrorMessage = "Şifre en az 6 karakter uzunluğunda olmalı", MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor.")]
    public string ConfirmPassword { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Rol seçimi zorunludur.")]
    [RegularExpression("^(Tenant|Host)$", ErrorMessage = "Rol kiracı ya da ev sahibi olmalı.")]
    public string Role { get; set; } = "Tenant";
}