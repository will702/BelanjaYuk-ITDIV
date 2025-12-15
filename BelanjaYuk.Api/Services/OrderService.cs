using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Models;
using BelanjaYuk.Shared.DTOs.Orders;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Api.Services;

public class OrderService : IOrderService
{
    private readonly BelanjaYukDbContext _context;
    private readonly ILogger<OrderService> _logger;

    public OrderService(BelanjaYukDbContext context, ILogger<OrderService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<OrderDto>> GetOrdersAsync(Guid userId, DateTime? fromDate = null, DateTime? toDate = null, string status = "Completed")
    {
        // Enforce fromDate <= toDate
        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
        {
            fromDate = toDate;
        }

        var query = _context.BuyerTransactions
            .Include(t => t.Payment)
            .Include(t => t.TransactionDetails)
                .ThenInclude(d => d.Product)
                    .ThenInclude(p => p.ProductImages.OrderBy(img => img.DisplayOrder).ThenBy(img => img.CreatedAt))
            .Include(t => t.TransactionDetails)
                .ThenInclude(d => d.Product)
                    .ThenInclude(p => p.Category)
            .Include(t => t.TransactionDetails)
                .ThenInclude(d => d.Reviews.Where(r => r.IdUser == userId))
            .Where(t => t.IdUser == userId);

        // Filter by status (default: Completed)
        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status == status);
        }

        // Filter by date range
        if (fromDate.HasValue)
        {
            query = query.Where(t => t.TransactionDate >= fromDate.Value.Date);
        }

        if (toDate.HasValue)
        {
            query = query.Where(t => t.TransactionDate <= toDate.Value.Date.AddDays(1).AddSeconds(-1));
        }

        // If no date filter, default to recent (last 3 months)
        if (!fromDate.HasValue && !toDate.HasValue)
        {
            var threeMonthsAgo = DateTime.UtcNow.AddMonths(-3);
            query = query.Where(t => t.TransactionDate >= threeMonthsAgo);
        }

        var transactions = await query
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();

        return transactions.Select(t => MapToOrderDto(t, userId)).ToList();
    }

    public async Task<bool> SubmitReviewAsync(Guid userId, SubmitReviewRequest request)
    {
        // Validate transaction detail belongs to user
        var transactionDetail = await _context.BuyerTransactionDetails
            .Include(d => d.Transaction)
            .FirstOrDefaultAsync(d => d.IdTransactionDetail == request.IdTransactionDetail);

        if (transactionDetail == null || transactionDetail.Transaction.IdUser != userId)
        {
            return false;
        }

        // Check if review already exists
        var existingReview = await _context.ProductReviews
            .FirstOrDefaultAsync(r => r.IdUser == userId && r.IdTransactionDetail == request.IdTransactionDetail);

        if (existingReview != null)
        {
            return false; // Review already exists, use update instead
        }

        // Validate comment length if provided
        if (!string.IsNullOrEmpty(request.Comment) && (request.Comment.Length < 5 || request.Comment.Length > 1000))
        {
            return false;
        }

        var review = new TrProductReview
        {
            IdReview = Guid.NewGuid(),
            IdUser = userId,
            IdProduct = transactionDetail.IdProduct,
            IdTransactionDetail = request.IdTransactionDetail,
            Rating = request.Rating,
            Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.ProductReviews.Add(review);

        // Update product rating and review count
        await UpdateProductRating(transactionDetail.IdProduct);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateReviewAsync(Guid userId, Guid reviewId, SubmitReviewRequest request)
    {
        var review = await _context.ProductReviews
            .Include(r => r.TransactionDetail)
                .ThenInclude(d => d.Transaction)
            .FirstOrDefaultAsync(r => r.IdReview == reviewId && r.IdUser == userId);

        if (review == null)
        {
            return false;
        }

        // Validate transaction detail belongs to user
        if (review.TransactionDetail.Transaction.IdUser != userId)
        {
            return false;
        }

        // Validate comment length if provided
        if (!string.IsNullOrEmpty(request.Comment) && (request.Comment.Length < 5 || request.Comment.Length > 1000))
        {
            return false;
        }

        review.Rating = request.Rating;
        review.Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim();
        review.UpdatedAt = DateTime.UtcNow;

        // Update product rating
        await UpdateProductRating(review.IdProduct);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteReviewAsync(Guid userId, Guid reviewId)
    {
        var review = await _context.ProductReviews
            .FirstOrDefaultAsync(r => r.IdReview == reviewId && r.IdUser == userId);

        if (review == null)
        {
            return false;
        }

        var productId = review.IdProduct;

        _context.ProductReviews.Remove(review);
        await _context.SaveChangesAsync();

        // Update product rating
        await UpdateProductRating(productId);

        return true;
    }

    private async Task UpdateProductRating(Guid productId)
    {
        var reviews = await _context.ProductReviews
            .Where(r => r.IdProduct == productId)
            .ToListAsync();

        if (reviews.Count > 0)
        {
            var averageRating = reviews.Average(r => r.Rating);
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                product.Rating = Math.Round((decimal)averageRating, 1);
                product.ReviewCount = reviews.Count;
            }
        }
        else
        {
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                product.Rating = null;
                product.ReviewCount = 0;
            }
        }
    }

    private OrderDto MapToOrderDto(TrBuyerTransaction transaction, Guid userId)
    {
        var items = transaction.TransactionDetails.Select(detail =>
        {
            var primaryImage = detail.Product.ProductImages
                .FirstOrDefault(img => img.IsPrimary) ?? detail.Product.ProductImages.FirstOrDefault();

            // Get review for this transaction detail
            var review = detail.Reviews.FirstOrDefault(r => r.IdUser == userId);

            return new OrderItemDto
            {
                IdTransactionDetail = detail.IdTransactionDetail,
                IdProduct = detail.IdProduct,
                ProductName = detail.Product.ProductName,
                ProductImageUrl = primaryImage?.ImageUrl,
                Price = detail.Price,
                DiscountPercent = detail.DiscountPercent,
                DiscountAmount = detail.DiscountAmount,
                FinalPrice = detail.FinalPrice ?? detail.Price,
                Quantity = detail.Qty,
                Subtotal = (detail.FinalPrice ?? detail.Price) * detail.Qty,
                Review = review != null ? new ReviewDto
                {
                    IdReview = review.IdReview,
                    Rating = review.Rating,
                    Comment = review.Comment,
                    CreatedAt = review.CreatedAt,
                    UpdatedAt = review.UpdatedAt
                } : null
            };
        }).ToList();

        return new OrderDto
        {
            IdTransaction = transaction.IdTransaction,
            TransactionNumber = transaction.TransactionNumber,
            TransactionDate = transaction.TransactionDate,
            TotalAmount = transaction.TotalAmount,
            Status = transaction.Status,
            PaymentMethod = transaction.Payment.PaymentName,
            Items = items
        };
    }
}

