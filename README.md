# 🏡 TinyHouses: Revolutionizing Cozy Living

Welcome to **TinyHouses**, the ultimate platform for discovering and booking unique tiny homes! Whether you're a wanderer seeking a minimalist getaway or a host sharing your charming space, we've got you covered. Built with cutting-edge tech—ASP.NET Core MVC, Dapper, MSSQL, and a sleek frontend with Bootstrap, FullCalendar, and FontAwesome—TinyHouses delivers a seamless, modern experience.

## 🚀 What's TinyHouses All About?

TinyHouses is a vibrant web app that connects adventurers with cozy, sustainable tiny homes. Users can effortlessly browse, book, and review listings, while hosts manage their properties with ease. Our mission? To make tiny living accessible, delightful, and community-driven!

## ✨ Core Features
- **Sign Up & Log In**: Jump in with secure registration and profile management.
- **Explore Tiny Homes**: Filter by city, price, rating, or guest capacity for the perfect stay.
- **Immersive Details**: Dive into house photos, descriptions, features, and interactive booking calendars.
- **Hassle-Free Booking**: Reserve your dates with a real-time availability calendar.
- **Rate & Review**: Share your experience with ratings and comments post-stay.
- **Host Hub**: Hosts can manage listings, bookings, and guest reviews like pros.
- **Secure Payments**: Mock payment system for smooth, worry-free transactions.
- **Admin Powerhouse**: Admins oversee users, listings, bookings, and reviews with full control.

## 🛠️ Tech Stack & Architecture
We’re all about clean, scalable code:
- **Models**: Core entities like User, TinyHouse, Reservation, Comment, and Payment.
- **Repositories**: Lightning-fast data access with Dapper (e.g., UserRepository).
- **ViewModels**: Streamlined data transfer between controllers and views.
- **Controllers**: MVC magic with HomeController, AccountController, and more.
- **Views**: Razor-powered, responsive templates.
- **Context**: DapperContext for seamless database connections.

## 📂 Project Structure
- `TinyHouses/Models/` - Data models
- `TinyHouses/Repositories/` - Dapper-driven repositories
- `TinyHouses/Controllers/` - MVC controllers
- `TinyHouses/Views/` - Razor views
- `TinyHouses/ViewModels/` - ViewModels
- `TinyHouses/Context/DapperContext.cs` - Database connection hub

## 🗄️ Database Schema
Our database is designed for efficiency:
- **Users**: UserID, Username, Email, PasswordHash, Fullname, Role, etc.
- **TinyHouses**: TinyHouseID, Name, Location, PricePerNight, OwnerID, etc.
- **Reservations**: ReservationID, UserID, TinyHouseID, StartDate, EndDate, etc.
- **Comments**: CommentID, UserID, TinyHouseID, Star, CommentText, etc.
- **Payments**: PaymentID, ReservationID, Amount, Status, etc.

### ER Diagram
![ER Diagram](https://i.imgur.com/LhXnPsV.png)

## 👥 User Roles
- **Explorer**: Search, book, and review tiny homes.
- **Host**: Manage listings and bookings with a dedicated dashboard.
- **Admin**: Rule the platform with full control over users, listings, and more.

## ⚙️ How It Works
1. **Join the Community**: Sign up with hashed passwords; log in via username or email.
2. **Find Your Vibe**: Filter homes by city, price, or capacity on our sleek homepage.
3. **Book Your Stay**: Pick dates via an interactive calendar; conflicts are auto-blocked.
4. **Pay with Ease**: Test payments with our mock credit card system.
5. **Share the Love**: Post-stay reviews and ratings to help the community thrive.

## 🎨 Frontend Flair
- **Interactive Calendar**: FullCalendar for booking at a glance.
- **Stylish Icons**: FontAwesome for that extra polish.
- **Slick UI**: Modern, intuitive, and user-obsessed.

## 🖼️ Main Page Screenshot
![Main Page](https://i.imgur.com/D0L6mwX.png)

For more screenshots (Login, Register, Admin, House Details, Owner Dashboard), check out our [Screenshots Gallery](SCREENSHOTS.md).

For detailed test scenarios, see our [Test Scenarios](TEST_SCENARIOS.md).

## 💻 Developer Notes
- **Repository Pattern**: Keeps data access clean and modular.
- **Dapper**: Fast, lightweight SQL queries.
- **Async/Await**: Smooth, performant code.
- **Security**: Hashed passwords, role-based access, and robust form validations.

## 🌟 Built By
- [Yavuz Selim Yılmaz](https://github.com/yavuz-yilmaz)  
- [Metehan Kızılcık](https://github.com/mo-tunn)

## License

[MIT](https://choosealicense.com/licenses/mit/)