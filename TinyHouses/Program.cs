using Microsoft.AspNetCore.Authentication.Cookies;
using TinyHouses.Context;
using TinyHouses.Repositories;
using TinyHouses.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Giriş sayfası yolu
        options.LogoutPath = "/Account/Logout"; // Çıkış sayfası yolu
        options.AccessDeniedPath = "/Account/AccessDenied"; // Yetkisiz erişim sayfası
        options.Cookie.Name = "TinyHouseCookie"; // Cookie adı
        options.Cookie.HttpOnly = true; // Güvenlik için HttpOnly
        options.ExpireTimeSpan = TimeSpan.FromDays(7); // Cookie süresi
        options.SlidingExpiration = true; // Süre uzatma
    });
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();  // ✅ Burayı buraya taşıyoruz

// Add Dapper Context
builder.Services.AddScoped<DapperContext>();

// Add Repositories
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<TinyHouseRepository>();
builder.Services.AddScoped<ReservationRepository>();
builder.Services.AddScoped<PaymentRepository>();
builder.Services.AddScoped<CommentRepository>();
builder.Services.AddScoped<CommentAnswerRepository>();
builder.Services.AddScoped<NotificationRepository>();

// Add Services
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<TinyHouseService>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<CommentService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.UseSession();  // Session middleware'ini ekliyoruz

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
