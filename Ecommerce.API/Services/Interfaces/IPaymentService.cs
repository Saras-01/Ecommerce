using Ecommerce.API.DTOs.Payment;

namespace Ecommerce.API.Services.Interfaces;

public interface IPaymentService
{
    Task<PaymentResponseDto?> ProcessPaymentAsync(
        int orderId,
        int userId,
        ProcessPaymentDto dto);

    Task<PaymentResponseDto?> GetByIdAsync(
        int paymentId,
        int userId);

    Task<IEnumerable<PaymentResponseDto>> GetMyPaymentsAsync(
        int userId);

    Task<IEnumerable<PaymentResponseDto>> GetAllAsync();
}