using Ecommerce.API.DTOs.Checkout;

namespace Ecommerce.API.Services.Interfaces;

public interface ICheckoutService
{
    Task<CheckoutResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto dto);
}