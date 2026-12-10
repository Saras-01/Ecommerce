using Ecommerce.API.DTOs.Payment;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;

namespace Ecommerce.API.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repository;

    public PaymentService(IPaymentRepository repository)
    {
        _repository = repository;
    }

    // Process payment
    public async Task<PaymentResponseDto?> ProcessPaymentAsync(
        int orderId,
        int userId,
        ProcessPaymentDto dto)
    {
        var order = await _repository.GetOrderByIdAsync(orderId);

        if (order == null)
            return null;

        if (order.UserId != userId)
            throw new UnauthorizedAccessException(
                "You cannot pay for another customer's order.");

        if (order.OrderStatus != "Pending")
            throw new InvalidOperationException(
                "Payment can only be processed for pending orders.");

        if (await _repository.HasSuccessfulPaymentAsync(orderId))
            throw new InvalidOperationException(
                "This order has already been paid.");

        var allowedMethods = new[]
        {
            "UPI",
            "Card",
            "NetBanking",
            "Wallet"
        };

        if (!allowedMethods.Contains(
            dto.PaymentMethod,
            StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid payment method.");
        }

        // Simulated payment processing.
        var payment = new Payment
        {
            OrderId = order.OrderId,
            Amount = order.TotalAmount,
            PaymentMethod = dto.PaymentMethod,
            PaymentStatus = "Successful",
            TransactionId = $"TXN-{Guid.NewGuid():N}",
            PaymentDate = DateTime.UtcNow
        };

        // Update order status.
        order.OrderStatus = "Paid";

        // Both changes are saved together.
        await _repository.AddAsync(payment);

        await _repository.SaveChangesAsync();

        return MapToDto(payment);
    }

    public async Task<PaymentResponseDto?> GetByIdAsync(
        int paymentId,
        int userId)
    {
        var payment = await _repository.GetByIdAsync(paymentId);

        if (payment == null)
            return null;

        if (payment.Order?.UserId != userId)
            throw new UnauthorizedAccessException(
                "You cannot access another customer's payment.");

        return MapToDto(payment);
    }

    public async Task<IEnumerable<PaymentResponseDto>> GetMyPaymentsAsync(
        int userId)
    {
        var payments = await _repository.GetByUserIdAsync(userId);

        return payments.Select(MapToDto);
    }

    public async Task<IEnumerable<PaymentResponseDto>> GetAllAsync()
    {
        var payments = await _repository.GetAllAsync();

        return payments.Select(MapToDto);
    }

    private static PaymentResponseDto MapToDto(Payment payment)
    {
        return new PaymentResponseDto
        {
            PaymentId = payment.PaymentId,
            OrderId = payment.OrderId,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            PaymentStatus = payment.PaymentStatus,
            TransactionId = payment.TransactionId,
            PaymentDate = payment.PaymentDate
        };
    }
}