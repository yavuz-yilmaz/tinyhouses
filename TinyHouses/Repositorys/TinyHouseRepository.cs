using Dapper;
using TinyHouses.Context;
using TinyHouses.Models;

namespace TinyHouses.Repositories;

public class TinyHouseRepository : GenericRepository<TinyHouse>
{
    public TinyHouseRepository(DapperContext context) : base(context, "TinyHouses")
    {
    }

    public override async Task<TinyHouse> AddAsync(TinyHouse house)
    {
        try
        {
            Console.WriteLine("Starting AddAsync in TinyHouseRepository");
            const string sql = @"
                INSERT INTO TinyHouses (
                    Name, Description, Location, City, Region, 
                    PricePerNight, MaxGuests, SizeSqm, BedCount, 
                    BathroomCount, HasKitchen, HasWifi, 
                    HasAirConditioner, HasGarden, Rating,
                    IsAvailable, IsPopular, ImageUrl, OwnerID, CreatedAt
                )
                VALUES (
                    @Name, @Description, @Location, @City, @Region,
                    @PricePerNight, @MaxGuests, @SizeSqm, @BedCount,
                    @BathroomCount, @HasKitchen, @HasWifi,
                    @HasAirConditioner, @HasGarden, @Rating,
                    @IsAvailable, @IsPopular, @ImageUrl, @OwnerID, @CreatedAt
                );
                SELECT CAST(SCOPE_IDENTITY() as int)";

            Console.WriteLine("SQL Query prepared");
            using var connection = _context.CreateConnection();
            Console.WriteLine("Database connection created");

            var parameters = new
            {
                house.Name,
                house.Description,
                house.Location,
                house.City,
                house.Region,
                house.PricePerNight,
                house.MaxGuests,
                house.SizeSqm,
                house.BedCount,
                house.BathroomCount,
                house.HasKitchen,
                house.HasWifi,
                house.HasAirConditioner,
                house.HasGarden,
                house.Rating,
                house.IsAvailable,
                house.IsPopular,
                house.ImageUrl,
                house.OwnerID,
                house.CreatedAt
            };

            Console.WriteLine("Executing SQL query with parameters");
            var id = await connection.QuerySingleAsync<int>(sql, parameters);
            Console.WriteLine($"Query executed successfully. New ID: {id}");

            house.TinyHouseID = id;
            return house;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"DB Insert Error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    public async Task<IEnumerable<TinyHouse>> GetPopularHousesAsync()
    {
        const string sql = @"
            SELECT 
                TinyHouseID,
                Name,
                Description,
                Location,
                City,
                Region,
                PricePerNight,
                MaxGuests,
                SizeSqm,
                BedCount,
                BathroomCount,
                HasKitchen,
                HasWifi,
                HasAirConditioner,
                HasGarden,
                Rating,
                IsAvailable,
                IsPopular,
                OwnerID,
                ImageUrl,
                CreatedAt
            FROM TinyHouses 
            WHERE IsPopular = 1 AND IsAvailable = 1";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<TinyHouse>(sql);
    }

    public async Task<IEnumerable<TinyHouse>> SearchHousesAsync(string location, decimal? minPrice, decimal? maxPrice)
    {
        var sql = @"
            SELECT 
                TinyHouseID,
                Name,
                Description,
                Location,
                City,
                Region,
                PricePerNight,
                MaxGuests,
                SizeSqm,
                BedCount,
                BathroomCount,
                HasKitchen,
                HasWifi,
                HasAirConditioner,
                HasGarden,
                Rating,
                IsAvailable,
                IsPopular,
                OwnerID,
                ImageUrl,
                CreatedAt
            FROM TinyHouses 
            WHERE IsAvailable = 1";
        var parameters = new DynamicParameters();

        if (!string.IsNullOrEmpty(location))
        {
            sql += " AND (Location LIKE @Location OR City LIKE @Location OR Region LIKE @Location)";
            parameters.Add("Location", $"%{location}%");
        }

        if (minPrice.HasValue)
        {
            sql += " AND PricePerNight >= @MinPrice";
            parameters.Add("MinPrice", minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            sql += " AND PricePerNight <= @MaxPrice";
            parameters.Add("MaxPrice", maxPrice.Value);
        }

        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<TinyHouse>(sql, parameters);
    }

    public async Task<IEnumerable<TinyHouse>> GetHousesByOwnerIdAsync(int ownerId)
    {
        const string sql = @"
            SELECT 
                TinyHouseID,
                Name,
                Description,
                Location,
                City,
                Region,
                PricePerNight,
                MaxGuests,
                SizeSqm,
                BedCount,
                BathroomCount,
                HasKitchen,
                HasWifi,
                HasAirConditioner,
                HasGarden,
                Rating,
                IsAvailable,
                IsPopular,
                OwnerID,
                ImageUrl,
                CreatedAt
            FROM TinyHouses 
            WHERE OwnerID = @OwnerId";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<TinyHouse>(sql, new { OwnerId = ownerId });
    }

    public override async Task<TinyHouse?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT 
                TinyHouseID,
                Name,
                Description,
                Location,
                City,
                Region,
                PricePerNight,
                MaxGuests,
                SizeSqm,
                BedCount,
                BathroomCount,
                HasKitchen,
                HasWifi,
                HasAirConditioner,
                HasGarden,
                Rating,
                IsAvailable,
                IsPopular,
                OwnerID,
                ImageUrl,
                CreatedAt
            FROM TinyHouses 
            WHERE TinyHouseID = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<TinyHouse>(sql, new { Id = id });
    }

    public override async Task<IEnumerable<TinyHouse>> GetAllAsync()
    {
        const string sql = @"
            SELECT 
                TinyHouseID,
                Name,
                Description,
                Location,
                City,
                Region,
                PricePerNight,
                MaxGuests,
                SizeSqm,
                BedCount,
                BathroomCount,
                HasKitchen,
                HasWifi,
                HasAirConditioner,
                HasGarden,
                Rating,
                IsAvailable,
                IsPopular,
                OwnerID,
                ImageUrl,
                CreatedAt
            FROM TinyHouses";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<TinyHouse>(sql);
    }

    public override async Task<bool> UpdateAsync(TinyHouse house)
    {
        // Önce mevcut evi getir
        var existingHouse = await GetByIdAsync(house.TinyHouseID);
        if (existingHouse == null) return false;

        const string sql = @"
            UPDATE TinyHouses 
            SET Name = @Name,
                Description = @Description,
                Location = @Location,
                City = @City,
                Region = @Region,
                PricePerNight = @PricePerNight,
                MaxGuests = @MaxGuests,
                SizeSqm = @SizeSqm,
                BedCount = @BedCount,
                BathroomCount = @BathroomCount,
                HasKitchen = @HasKitchen,
                HasWifi = @HasWifi,
                HasAirConditioner = @HasAirConditioner,
                HasGarden = @HasGarden,
                Rating = @Rating,
                IsAvailable = @IsAvailable,
                IsPopular = @IsPopular,
                ImageUrl = @ImageUrl
            WHERE TinyHouseID = @TinyHouseID";

        using var connection = _context.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new
        {
            house.TinyHouseID,
            house.Name,
            house.Description,
            house.Location,
            house.City,
            house.Region,
            house.PricePerNight,
            house.MaxGuests,
            house.SizeSqm,
            house.BedCount,
            house.BathroomCount,
            house.HasKitchen,
            house.HasWifi,
            house.HasAirConditioner,
            house.HasGarden,
            Rating = existingHouse.Rating, // Mevcut rating'i koru
            house.IsAvailable,
            house.IsPopular,
            house.ImageUrl
        });
        return affectedRows > 0;
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        // Önce rezervasyonları sil
        const string deleteReservationsSql = "DELETE FROM Reservations WHERE TinyHouseID = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(deleteReservationsSql, new { Id = id });

        // Sonra TinyHouse'u sil (LogDeletedListings trigger'ı otomatik olarak çalışacak) // Trigger
        const string deleteHouseSql = "DELETE FROM TinyHouses WHERE TinyHouseID = @Id";
        var affectedRows = await connection.ExecuteAsync(deleteHouseSql, new { Id = id });
        return affectedRows > 0;
    }

    public async Task<int> GetTotalHousesCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM TinyHouses";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetActiveHostCountAsync()
    {
        const string sql = @"SELECT COUNT(DISTINCT OwnerID) FROM TinyHouses WHERE OwnerID IS NOT NULL";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetHousesWithReservationCountAsync()
    {
        const string sql = @"SELECT COUNT(DISTINCT t.TinyHouseID)
                            FROM TinyHouses t
                            INNER JOIN Reservations r ON t.TinyHouseID = r.TinyHouseID";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetHousesWithoutReservationCountAsync()
    {
        const string sql = @"SELECT COUNT(*)
                            FROM TinyHouses t
                            WHERE NOT EXISTS (
                                SELECT 1 FROM Reservations r WHERE r.TinyHouseID = t.TinyHouseID
                            )";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<(string Location, int Count)> GetTopLocationByHouseCountAsync()
    {
        const string sql = @"
            SELECT TOP 1 Location, COUNT(*) AS HouseCount
            FROM TinyHouses
            GROUP BY Location
            ORDER BY HouseCount DESC";
        using var connection = _context.CreateConnection();
        var result = await connection.QueryFirstOrDefaultAsync<(string, int)>(sql);
        return result;
    }

    public async Task<IEnumerable<HostIncomeReport>> GetHostIncomeReportAsync(int hostId, DateTime? startDate = null, DateTime? endDate = null) // Stored Procedure
    {
        const string sql = "EXEC GetHostIncomeReport @HostId, @StartDate, @EndDate";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<HostIncomeReport>(sql, new { HostId = hostId, StartDate = startDate, EndDate = endDate });
    }
} 