using Ecommerce.API.DTOs.Checkout;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;

namespace Ecommerce.API.Services;

public class CheckoutService : ICheckoutService
{
    private readonly ICheckoutRepository _repository;
    private readonly ILogger<CheckoutService> _logger;

    public CheckoutService(
        ICheckoutRepository repository,
        ILogger<CheckoutService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<CheckoutResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto dto)
    {
        // 1. Validate delivery address
        if (string.IsNullOrWhiteSpace(dto.DeliveryAddress))
        {
            throw new ArgumentException(
                "Delivery address is required.");
        }

        // 2. Validate payment method
        var allowedMethods = new[]
        {
            "UPI",
            "Card",
            "NetBanking",
            "Wallet"
        };

        if (string.IsNullOrWhiteSpace(dto.PaymentMethod) ||
            !allowedMethods.Contains(
                dto.PaymentMethod,
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid payment method.");
        }

        // Begin database transaction
        await using var transaction =
            await _repository.BeginTransactionAsync();

        try
        {
            // 3. Retrieve customer cart
            var cart = await _repository.GetCartByUserIdAsync(userId);

            if (cart == null || !cart.CartItems.Any())
            {
                throw new InvalidOperationException(
                    "Your cart is empty.");
            }

            // 4. Validate products and quantities
            foreach (var item in cart.CartItems)
            {
                if (item.Quantity <= 0)
                {
                    throw new ArgumentException(
                        "Invalid product quantity.");
                }

                if (item.Product == null)
                {
                    throw new InvalidOperationException(
                        "Product information is unavailable.");
                }

                if (!item.Product.IsActive)
                {
                    throw new InvalidOperationException(
                        $"{item.Product.ProductName} is unavailable.");
                }

                if (item.Product.StockQuantity < item.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for {item.Product.ProductName}.");
                }
            }

            // 5. Calculate total using current product prices
            decimal totalAmount = 0;

            var orderItems = new List<OrderItem>();

            foreach (var item in cart.CartItems)
            {
                decimal currentPrice = item.Product!.Price;

                decimal subtotal = currentPrice * item.Quantity;

                totalAmount += subtotal;

                orderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = currentPrice,
                    Subtotal = subtotal
                });
            }

            // 6. Create order
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                OrderStatus = "Pending",
                DeliveryAddress = dto.DeliveryAddress
            };

            await _repository.AddOrderAsync(order);

            await _repository.SaveChangesAsync();

            // 7. Assign generated OrderId to order items
            foreach (var item in orderItems)
            {
                item.OrderId = order.OrderId;
            }

            // 8. Add order items
            await _repository.AddOrderItemsAsync(orderItems);

            // 9. Deduct product stock
            foreach (var item in orderItems)
            {
                bool stockReduced =
                    await _repository.ReduceStockAsync(
                        item.ProductId,
                        item.Quantity);

                if (!stockReduced)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for product ID {item.ProductId}.");
                }
            }

            // 10. Simulate payment
            var payment = new Payment
            {
                OrderId = order.OrderId,
                Amount = totalAmount,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = "Successful",
                TransactionId = $"TXN-{Guid.NewGuid():N}",
                PaymentDate = DateTime.UtcNow
            };

            await _repository.AddPaymentAsync(payment);

            // 11. Update order status
            order.OrderStatus = "Paid";

            // 12. Prepare response items BEFORE clearing the cart
            var responseItems = orderItems.Select(item =>
            {
                var cartItem = cart.CartItems.First(
                    ci => ci.ProductId == item.ProductId);

                return new CheckoutItemResponseDto
                {
                    ProductId = item.ProductId,
                    ProductName = cartItem.Product!.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Subtotal = item.Subtotal
                };

            }).ToList();

            // 13. Clear customer cart
            await _repository.ClearCartAsync(cart);

            // 14. Save all changes
            await _repository.SaveChangesAsync();

            // 15. Prepare checkout response
            var response = new CheckoutResponseDto
            {
                OrderId = order.OrderId,
                UserId = order.UserId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.OrderStatus,
                DeliveryAddress = order.DeliveryAddress,
                PaymentStatus = payment.PaymentStatus,
                TransactionId = payment.TransactionId,
                Items = responseItems
            };

            // 16. Commit transaction
            await transaction.CommitAsync();

            _logger.LogInformation(
                "Checkout successful. OrderId: {OrderId}, UserId: {UserId}",
                order.OrderId,
                userId);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Checkout failed for UserId: {UserId}",
                userId);

            try
            {
                await transaction.RollbackAsync();
            }
            catch (Exception rollbackException)
            {
                _logger.LogError(
                    rollbackException,
                    "Transaction rollback failed for UserId: {UserId}",
                    userId);
            }

            throw;
        }
    }
}