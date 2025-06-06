using TinyHouses.Models;
using TinyHouses.Repositories;

namespace TinyHouses.Services;

public class ReservationService
{
    private readonly ReservationRepository _reservationRepository;

    public ReservationService(ReservationRepository reservationRepository)
    {
        _reservationRepository = reservationRepository;
    }

    public async Task<IEnumerable<Reservation>> GetAllReservationsAsync()
    {
        return await _reservationRepository.GetAllAsync();
    }

    public async Task<Reservation?> GetReservationByIdAsync(int id)
    {
        return await _reservationRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Reservation>> GetUserReservationsAsync(int userId)
    {
        return await _reservationRepository.GetUserReservationsAsync(userId);
    }

    public async Task<Reservation> CreateReservationAsync(Reservation reservation)
    {
        return await _reservationRepository.AddAsync(reservation);
    }

    public async Task<bool> UpdateReservationAsync(Reservation reservation)
    {
        return await _reservationRepository.UpdateAsync(reservation);
    }

    public async Task<bool> DeleteReservationAsync(int id)
    {
        return await _reservationRepository.DeleteAsync(id);
    }

    public async Task<bool> IsHouseAvailableAsync(int houseId, DateTime startDate, DateTime endDate)
    {
        return await _reservationRepository.IsHouseAvailableAsync(houseId, startDate, endDate);
    }

    public async Task<List<Reservation>> GetHouseReservationsAsync(int houseId)
    {
        var reservationEnum = await _reservationRepository.GetHouseReservationsAsync(houseId);
        return reservationEnum.ToList();
    }

    public async Task<int> GetTotalReservationsCountAsync()
    {
        return await _reservationRepository.GetTotalReservationsCountAsync();
    }

    public async Task<int> GetCompletedReservationsCountAsync()
    {
        return await _reservationRepository.GetCompletedReservationsCountAsync();
    }

    public async Task<int> GetActiveTenantCountAsync()
    {
        return await _reservationRepository.GetActiveTenantCountAsync();
    }

    public async Task<int> GetActiveHostCountByReservationAsync()
    {
        return await _reservationRepository.GetActiveHostCountByReservationAsync();
    }

    public async Task<IEnumerable<Reservation>> GetAllReservationsWithDetailsAsync()
    {
        return await _reservationRepository.GetAllReservationsWithDetailsAsync();
    }

    public async Task<int> GetActiveTenantWithReservationCountAsync()
    {
        return await _reservationRepository.GetActiveTenantWithReservationCountAsync();
    }

    public async Task<IEnumerable<(string Location, int ReservationCount)>> GetReservationCountByLocationAsync()
    {
        return await _reservationRepository.GetReservationCountByLocationAsync();
    }
    
    // ReservationService sınıfına eklenecek
    public async Task<IEnumerable<Reservation>> GetReservationsByHouseIdsAsync(List<int> houseIds)
    {
        return await _reservationRepository.GetReservationsByHouseIdsAsync(houseIds);
    }

    public async Task<ReservationStatistics> GetReservationStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null) // Stored Procedure 
    {
        return await _reservationRepository.GetReservationStatisticsAsync(startDate, endDate);
    }
} 