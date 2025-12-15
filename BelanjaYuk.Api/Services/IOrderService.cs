using BelanjaYuk.Shared.DTOs.Orders;

namespace BelanjaYuk.Api.Services;

public interface IOrderService
{
    Task<List<OrderDto>> GetOrdersAsync(Guid userId, DateTime? fromDate = null, DateTime? toDate = null, string status = "Completed");
    Task<bool> SubmitReviewAsync(Guid userId, SubmitReviewRequest request);
    Task<bool> UpdateReviewAsync(Guid userId, Guid reviewId, SubmitReviewRequest request);
    Task<bool> DeleteReviewAsync(Guid userId, Guid reviewId);
}

