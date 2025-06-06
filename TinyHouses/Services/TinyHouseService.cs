using TinyHouses.Models;
using TinyHouses.Repositories;
using System.Data;
using Dapper;
using TinyHouses.Context;

namespace TinyHouses.Services;

public class TinyHouseService
{
    private readonly TinyHouseRepository _tinyHouseRepository;
    private readonly DapperContext _dapperContext;
    private readonly UserService _userService;

    public TinyHouseService(TinyHouseRepository tinyHouseRepository, DapperContext dapperContext, UserService userService)
    {
        _tinyHouseRepository = tinyHouseRepository;
        _dapperContext = dapperContext;
        _userService = userService;
    }

    public async Task<IEnumerable<TinyHouse>> GetAllHousesAsync()
    {
        var houses = await _tinyHouseRepository.GetAllAsync();
        var activeHouses = new List<TinyHouse>();

        foreach (var house in houses)
        {
            var owner = await _userService.GetUserByIdAsync(house.OwnerID);
            if (owner != null && owner.IsActive && house.IsAvailable)
            {
                activeHouses.Add(house);
            }
        }

        return activeHouses;
    }

    public async Task<TinyHouse?> GetHouseByIdAsync(int id)
    {
        var house = await _tinyHouseRepository.GetByIdAsync(id);
        if (house == null) return null;

        var owner = await _userService.GetUserByIdAsync(house.OwnerID);
        if (owner == null || !owner.IsActive) return null;

        return house;
    }

    public async Task<IEnumerable<TinyHouse>> GetPopularHousesAsync()
    {
        var houses = await _tinyHouseRepository.GetPopularHousesAsync();
        var activeHouses = new List<TinyHouse>();

        foreach (var house in houses)
        {
            var owner = await _userService.GetUserByIdAsync(house.OwnerID);
            if (owner != null && owner.IsActive && house.IsAvailable)
            {
                activeHouses.Add(house);
            }
        }

        return activeHouses;
    }

    public async Task<IEnumerable<TinyHouse>> SearchHousesAsync(string city, string region, decimal? minPrice, decimal? maxPrice, int? minRating, int? maxGuests)
    {
        var houses = await _tinyHouseRepository.GetAllAsync();
        var activeHouses = new List<TinyHouse>();
        
        foreach (var house in houses)
        {
            var owner = await _userService.GetUserByIdAsync(house.OwnerID);
            if (owner == null || !owner.IsActive || !house.IsAvailable) continue;

            if (!string.IsNullOrEmpty(city) && house.City != city) continue;
            if (!string.IsNullOrEmpty(region) && house.Region != region) continue;
            if (minPrice.HasValue && house.PricePerNight < minPrice.Value) continue;
            if (maxPrice.HasValue && house.PricePerNight > maxPrice.Value) continue;
            if (minRating.HasValue && minRating.Value > 1 && house.Rating < minRating.Value) continue;
            if (maxGuests.HasValue && house.MaxGuests < maxGuests.Value) continue;

            activeHouses.Add(house);
        }
        
        return activeHouses;
    }

    public async Task<IEnumerable<TinyHouse>> GetHousesByOwnerIdAsync(int ownerId)
    {
        var owner = await _userService.GetUserByIdAsync(ownerId);
        if (owner == null || !owner.IsActive) return new List<TinyHouse>();

        return await _tinyHouseRepository.GetHousesByOwnerIdAsync(ownerId);
    }

    public async Task<TinyHouse> CreateHouseAsync(TinyHouse house)  
    {
        try
        {
            Console.WriteLine($"Creating house: {house.Name}");
            var result = await _tinyHouseRepository.AddAsync(house);
            Console.WriteLine($"House created successfully with ID: {result.TinyHouseID}");
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in CreateHouseAsync: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    public async Task<bool> UpdateHouseAsync(TinyHouse house)
    {
        return await _tinyHouseRepository.UpdateAsync(house);
    }

    public async Task<bool> DeleteHouseAsync(int id)
    {
        return await _tinyHouseRepository.DeleteAsync(id);
    }

    public async Task<int> GetTotalHousesCountAsync()
    {
        return await _tinyHouseRepository.GetTotalHousesCountAsync();
    }

    public async Task<int> GetActiveHostCountAsync()
    {
        return await _tinyHouseRepository.GetActiveHostCountAsync();
    }

    public async Task<int> GetHousesWithReservationCountAsync()
    {
        return await _tinyHouseRepository.GetHousesWithReservationCountAsync();
    }

    public async Task<int> GetHousesWithoutReservationCountAsync()
    {
        return await _tinyHouseRepository.GetHousesWithoutReservationCountAsync();
    }

    public async Task<(string Location, int Count)> GetTopLocationByHouseCountAsync()
    {
        return await _tinyHouseRepository.GetTopLocationByHouseCountAsync();
    }

    public async Task<IEnumerable<string>> GetAllCitiesAsync()
    {
        var houses = await _tinyHouseRepository.GetAllAsync();
        return houses.Select(h => h.City).Distinct().OrderBy(c => c);
    }

    public async Task<IEnumerable<string>> GetRegionsByCityAsync(string city)
    {
        var houses = await _tinyHouseRepository.GetAllAsync();
        return houses.Where(h => h.City == city)
                    .Select(h => h.Region)
                    .Distinct()
                    .OrderBy(r => r);
    }

    public async Task<IEnumerable<HostIncomeReport>> GetHostIncomeReportAsync(int hostId) // Stored Procodure  
    {
        var parameters = new DynamicParameters();
        parameters.Add("@HostID", hostId);

        using (var connection = _dapperContext.CreateConnection())
        {
            return await connection.QueryAsync<HostIncomeReport>(
                "GetHostIncomeReport",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }
    }
} 