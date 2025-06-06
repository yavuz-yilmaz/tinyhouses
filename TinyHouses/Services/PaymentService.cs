using TinyHouses.Models;
using TinyHouses.Repositories;

namespace TinyHouses.Services;

public class PaymentService
{
    private readonly PaymentRepository _paymentRepository;

    public PaymentService(PaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<IEnumerable<Payment>> GetAllPaymentsAsync()
    {
        return await _paymentRepository.GetAllAsync();
    }

    public async Task<Payment?> GetPaymentByIdAsync(int id)
    {
        return await _paymentRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Payment>> GetUserPaymentsAsync(int userId)
    {
        return await _paymentRepository.GetUserPaymentsAsync(userId);
    }

    public async Task<Payment> CreatePaymentAsync(Payment payment)
    {
        if (payment.CreatedAt == default)
            payment.CreatedAt = DateTime.Now;
        return await _paymentRepository.AddAsync(payment);
    }

    public async Task<Payment> GetPaymentByReservationIdAsync(int reservationId)
    {
        return await _paymentRepository.GetPaymentByReservationIdAsync(reservationId);
    }
    public async Task<bool> UpdatePaymentAsync(Payment payment)
    {
        return await _paymentRepository.UpdateAsync(payment);
    }

    public async Task<bool> DeletePaymentAsync(int id)
    {
        return await _paymentRepository.DeleteAsync(id);
    }
    
    public async Task<bool> UpdatePaymentStatusAsync(int paymentId, string status, DateTime? paymentDate, string paymentMethod)
    {
        return await _paymentRepository.UpdatePaymentStatusAsync(paymentId, status, paymentDate, paymentMethod);
    }

    public async Task<IEnumerable<Payment>> GetAllPaymentsWithUserNameAsync()
    {
        return await _paymentRepository.GetAllPaymentsWithUserNameAsync();
    }

    public async Task<IEnumerable<Payment>> GetUserPaymentsWithUserNameAsync(int userId)
    {
        return await _paymentRepository.GetUserPaymentsWithUserNameAsync(userId);
    }

    public async Task<IEnumerable<Payment>> SearchPaymentsWithUserNameAsync(string searchTerm)
    {
        return await _paymentRepository.SearchPaymentsWithUserNameAsync(searchTerm);
    }
    
    // PaymentService sınıfına eklenmeli
    public async Task<IEnumerable<Payment>> GetPaymentsForHostInDateRangeAsync(int hostId, DateTime startDate, DateTime endDate)
    {
        return await _paymentRepository.GetPaymentsForHostInDateRangeAsync(hostId, startDate, endDate);
    }

    public async Task<IEnumerable<Payment>> GetPaymentsByReservationIdsAsync(IEnumerable<int> reservationIds)
    {
        return await _paymentRepository.GetPaymentsByReservationIdsAsync(reservationIds);
    }
} 