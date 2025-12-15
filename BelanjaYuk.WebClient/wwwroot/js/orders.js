// Orders Management JavaScript

let orders = [];
let currentReviewItemId = null;
let currentReviewRating = 0;

document.addEventListener('DOMContentLoaded', function() {
    initializeOrders();
});

async function initializeOrders() {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) {
        window.location.href = '/Account/Login';
        return;
    }

    setupEventListeners();
    await loadOrders();
}

function setupEventListeners() {
    document.getElementById('filterBtn').addEventListener('click', handleFilter);
    document.getElementById('clearBtn').addEventListener('click', handleClearFilter);
}

async function loadOrders(fromDate = null, toDate = null) {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) return;

    document.getElementById('loadingState').style.display = 'block';
    document.getElementById('emptyState').style.display = 'none';
    document.getElementById('ordersList').style.display = 'none';

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        let url = `${apiBaseUrl}/orders?status=Completed`;
        
        if (fromDate) {
            url += `&from=${fromDate}`;
        }
        if (toDate) {
            url += `&to=${toDate}`;
        }

        const response = await fetch(url, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const result = await response.json();

        document.getElementById('loadingState').style.display = 'none';

        if (result.success && result.data) {
            orders = result.data;
            if (orders.length > 0) {
                renderOrders();
            } else {
                document.getElementById('emptyState').style.display = 'block';
            }
        } else {
            document.getElementById('emptyState').style.display = 'block';
        }
    } catch (error) {
        console.error('Error loading orders:', error);
        document.getElementById('loadingState').style.display = 'none';
        document.getElementById('emptyState').style.display = 'block';
    }
}

function renderOrders() {
    const container = document.getElementById('ordersList');
    container.innerHTML = '';
    container.style.display = 'block';

    orders.forEach(order => {
        const orderCard = document.createElement('div');
        orderCard.className = 'order-card';
        
        const itemsHtml = order.Items.map(item => {
            const hasDiscount = (item.DiscountPercent && item.DiscountPercent > 0) || 
                               (item.DiscountAmount && item.DiscountAmount > 0);
            
            return `
                <div class="order-item" data-item-id="${item.IdTransactionDetail}">
                    ${item.ProductImageUrl 
                        ? `<img src="${item.ProductImageUrl}" alt="${item.ProductName}" class="order-item-image" />`
                        : '<div class="order-item-image" style="background: #eee; display: flex; align-items: center; justify-content: center;">No Image</div>'
                    }
                    <div class="order-item-details">
                        <div class="order-item-name">${item.ProductName}</div>
                        <div class="order-item-price">
                            ${hasDiscount 
                                ? `<span class="original-price">${formatCurrency(item.Price)}</span>`
                                : ''
                            }
                            <span class="final-price">${formatCurrency(item.FinalPrice)}</span>
                        </div>
                        <div class="order-item-qty">Jumlah: ${item.Quantity}</div>
                        <div class="order-item-subtotal">Subtotal: ${formatCurrency(item.Subtotal)}</div>
                        
                        <div class="order-item-actions">
                            <button class="btn-buy-again" onclick="buyAgain('${item.IdProduct}')">
                                Beli Lagi
                            </button>
                        </div>
                        
                        ${renderReviewSection(item)}
                    </div>
                </div>
            `;
        }).join('');

        orderCard.innerHTML = `
            <div class="order-header">
                <div class="order-info">
                    <div class="order-number">${order.TransactionNumber}</div>
                    <div class="order-date">${formatDate(order.TransactionDate)}</div>
                    <span class="order-status ${order.Status.toLowerCase()}">${order.Status}</span>
                </div>
                <div class="order-total">
                    <div class="order-total-label">Total Pembayaran</div>
                    <div class="order-total-amount">${formatCurrency(order.TotalAmount)}</div>
                    <div class="order-total-label" style="margin-top: 5px;">${order.PaymentMethod}</div>
                </div>
            </div>
            <div class="order-items">
                ${itemsHtml}
            </div>
        `;

        container.appendChild(orderCard);
    });

    // Setup rating stars event listeners
    setupRatingStars();
}

function renderReviewSection(item) {
    if (item.Review) {
        // Existing review
        const stars = Array(5).fill(0).map((_, i) => 
            i < item.Review.Rating ? '★' : '☆'
        ).reverse().join('');

        return `
            <div class="review-section">
                <div class="existing-review">
                    <div class="review-rating">
                        ${stars}
                    </div>
                    ${item.Review.Comment ? `<div class="review-comment-text">${escapeHtml(item.Review.Comment)}</div>` : ''}
                    <div class="review-date">
                        ${formatDate(item.Review.CreatedAt)}
                        ${item.Review.UpdatedAt ? ` (Diperbarui: ${formatDate(item.Review.UpdatedAt)})` : ''}
                    </div>
                    <div class="review-actions">
                        <button class="btn-review btn-edit-review" onclick="editReview('${item.IdTransactionDetail}', ${item.Review.Rating}, '${escapeHtml(item.Review.Comment || '')}', '${item.Review.IdReview}')">
                            Edit
                        </button>
                        <button class="btn-review btn-delete-review" onclick="deleteReview('${item.Review.IdReview}', '${item.IdTransactionDetail}')">
                            Hapus
                        </button>
                    </div>
                </div>
            </div>
        `;
    } else {
        // No review - show form
        return `
            <div class="review-section">
                <button class="btn-buy-again" onclick="showReviewForm('${item.IdTransactionDetail}')" style="margin-top: 10px;">
                    Beri Rating & Ulasan
                </button>
            </div>
        `;
    }
}

// Rating stars setup moved to modal

function showReviewForm(itemId) {
    showReviewModal(itemId);
}

function cancelReview(itemId) {
    closeReviewModal();
}

function editReview(itemId, rating, comment, reviewId) {
    // Show modal for editing review
    showReviewModal(itemId, rating, comment, reviewId);
}

function showReviewModal(itemId, rating = 0, comment = '', reviewId = null) {
    // Create or update modal
    let modal = document.getElementById('reviewModal');
    if (!modal) {
        modal = document.createElement('div');
        modal.id = 'reviewModal';
        modal.className = 'modal';
        modal.innerHTML = `
            <div class="modal-content">
                <span class="close" onclick="closeReviewModal()">&times;</span>
                <h2>${reviewId ? 'Edit' : 'Beri'} Rating & Ulasan</h2>
                <form id="reviewModalForm">
                    <input type="hidden" id="reviewModalItemId" />
                    <input type="hidden" id="reviewModalReviewId" />
                    
                    <div class="form-group">
                        <label>Rating *</label>
                        <div class="rating-stars-modal" id="modalRatingStars">
                            <span class="rating-star-modal" data-rating="5">☆</span>
                            <span class="rating-star-modal" data-rating="4">☆</span>
                            <span class="rating-star-modal" data-rating="3">☆</span>
                            <span class="rating-star-modal" data-rating="2">☆</span>
                            <span class="rating-star-modal" data-rating="1">☆</span>
                        </div>
                        <input type="hidden" id="modalRating" value="${rating}" />
                        <span class="error-message" id="modalRatingError"></span>
                    </div>

                    <div class="form-group">
                        <label for="modalComment">Komentar (Opsional, 5-1000 karakter)</label>
                        <textarea id="modalComment" class="form-control" rows="5" maxlength="1000">${comment}</textarea>
                        <small id="modalCommentCount">0 / 1000 karakter</small>
                        <span class="error-message" id="modalCommentError"></span>
                    </div>

                    <div class="modal-actions">
                        <button type="button" class="btn btn-secondary" onclick="closeReviewModal()">Batal</button>
                        <button type="submit" class="btn btn-primary" id="modalSubmitBtn" ${rating === 0 ? 'disabled' : ''}>${reviewId ? 'Update' : 'Kirim'} Review</button>
                    </div>
                </form>
            </div>
        `;
        document.body.appendChild(modal);
        
        // Setup rating stars
        setupModalRatingStars();
        
        // Setup comment counter
        document.getElementById('modalComment').addEventListener('input', function() {
            const length = this.value.length;
            document.getElementById('modalCommentCount').textContent = `${length} / 1000 karakter`;
        });
        
        // Setup form submission
        document.getElementById('reviewModalForm').addEventListener('submit', async function(e) {
            e.preventDefault();
            const itemId = document.getElementById('reviewModalItemId').value;
            const reviewId = document.getElementById('reviewModalReviewId').value;
            const rating = parseInt(document.getElementById('modalRating').value);
            const comment = document.getElementById('modalComment').value.trim();
            
            if (reviewId) {
                await updateReview(reviewId, itemId);
            } else {
                await submitReview(itemId);
            }
        });
    }
    
    // Set values
    document.getElementById('reviewModalItemId').value = itemId;
    document.getElementById('reviewModalReviewId').value = reviewId || '';
    document.getElementById('modalRating').value = rating;
    document.getElementById('modalComment').value = comment || '';
    document.getElementById('modalCommentCount').textContent = `${(comment || '').length} / 1000 karakter`;
    
    // Set rating stars
    if (rating > 0) {
        document.querySelectorAll('.rating-star-modal').forEach((star, index) => {
            if (5 - index <= rating) {
                star.textContent = '★';
                star.classList.add('active');
            } else {
                star.textContent = '☆';
                star.classList.remove('active');
            }
        });
        document.getElementById('modalSubmitBtn').disabled = false;
    }
    
    currentReviewItemId = itemId;
    currentReviewRating = rating;
    
    modal.style.display = 'flex';
}

function closeReviewModal() {
    const modal = document.getElementById('reviewModal');
    if (modal) {
        modal.style.display = 'none';
    }
}

function setupModalRatingStars() {
    document.querySelectorAll('.rating-star-modal').forEach(star => {
        star.addEventListener('click', function() {
            const rating = parseInt(this.dataset.rating);
            currentReviewRating = rating;
            document.getElementById('modalRating').value = rating;
            
            // Update visual
            document.querySelectorAll('.rating-star-modal').forEach((s, index) => {
                if (5 - index <= rating) {
                    s.textContent = '★';
                    s.classList.add('active');
                } else {
                    s.textContent = '☆';
                    s.classList.remove('active');
                }
            });
            
            // Enable submit
            document.getElementById('modalSubmitBtn').disabled = false;
        });
    });
}

async function submitReview(itemId) {
    const modal = document.getElementById('reviewModal');
    const rating = parseInt(document.getElementById('modalRating').value) || currentReviewRating;
    const comment = document.getElementById('modalComment').value.trim() || '';
    
    if (rating === 0) {
        document.getElementById('modalRatingError').textContent = 'Silakan beri rating terlebih dahulu.';
        return;
    }
    
    document.getElementById('modalRatingError').textContent = '';
    
    if (comment && (comment.length < 5 || comment.length > 1000)) {
        document.getElementById('modalCommentError').textContent = 'Komentar harus antara 5-1000 karakter.';
        return;
    }
    
    document.getElementById('modalCommentError').textContent = '';

    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) return;

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/orders/reviews`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({
                idTransactionDetail: itemId,
                rating: rating,
                comment: comment || null
            })
        });

        const result = await response.json();

        if (response.ok && result.success) {
            closeReviewModal();
            document.getElementById('successMessage').textContent = 'Review berhasil ditambahkan.';
            document.getElementById('successMessage').style.display = 'block';
            document.getElementById('errorMessage').style.display = 'none';
            
            // Reload orders
            await loadOrders();
        } else {
            document.getElementById('errorMessage').textContent = result.message || 'Gagal menambahkan review.';
            document.getElementById('errorMessage').style.display = 'block';
            document.getElementById('successMessage').style.display = 'none';
        }
    } catch (error) {
        console.error('Error submitting review:', error);
        document.getElementById('errorMessage').textContent = 'Terjadi kesalahan saat menambahkan review.';
        document.getElementById('errorMessage').style.display = 'block';
    }
}

async function updateReview(reviewId, itemId) {
    const modal = document.getElementById('reviewModal');
    const rating = parseInt(document.getElementById('modalRating').value) || currentReviewRating;
    const comment = document.getElementById('modalComment').value.trim() || '';
    
    if (rating === 0) {
        document.getElementById('modalRatingError').textContent = 'Silakan beri rating terlebih dahulu.';
        return;
    }
    
    document.getElementById('modalRatingError').textContent = '';
    
    if (comment && (comment.length < 5 || comment.length > 1000)) {
        document.getElementById('modalCommentError').textContent = 'Komentar harus antara 5-1000 karakter.';
        return;
    }
    
    document.getElementById('modalCommentError').textContent = '';

    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) return;

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/orders/reviews/${reviewId}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({
                idTransactionDetail: itemId,
                rating: rating,
                comment: comment || null
            })
        });

        const result = await response.json();

        if (response.ok && result.success) {
            closeReviewModal();
            document.getElementById('successMessage').textContent = 'Review berhasil diperbarui.';
            document.getElementById('successMessage').style.display = 'block';
            document.getElementById('errorMessage').style.display = 'none';
            
            // Reload orders
            await loadOrders();
        } else {
            document.getElementById('errorMessage').textContent = result.message || 'Gagal memperbarui review.';
            document.getElementById('errorMessage').style.display = 'block';
            document.getElementById('successMessage').style.display = 'none';
        }
    } catch (error) {
        console.error('Error updating review:', error);
        document.getElementById('errorMessage').textContent = 'Terjadi kesalahan saat memperbarui review.';
        document.getElementById('errorMessage').style.display = 'block';
    }
}

async function deleteReview(reviewId, itemId) {
    if (!confirm('Apakah Anda yakin ingin menghapus review ini?')) {
        return;
    }

    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) return;

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/orders/reviews/${reviewId}`, {
            method: 'DELETE',
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const result = await response.json();

        if (response.ok && result.success) {
            document.getElementById('successMessage').textContent = 'Review berhasil dihapus.';
            document.getElementById('successMessage').style.display = 'block';
            document.getElementById('errorMessage').style.display = 'none';
            
            // Reload orders
            await loadOrders();
        } else {
            document.getElementById('errorMessage').textContent = result.message || 'Gagal menghapus review.';
            document.getElementById('errorMessage').style.display = 'block';
            document.getElementById('successMessage').style.display = 'none';
        }
    } catch (error) {
        console.error('Error deleting review:', error);
        document.getElementById('errorMessage').textContent = 'Terjadi kesalahan saat menghapus review.';
        document.getElementById('errorMessage').style.display = 'block';
    }
}

function buyAgain(productId) {
    window.location.href = `/?productId=${productId}`;
}

function handleFilter() {
    const fromDate = document.getElementById('dateFrom').value;
    const toDate = document.getElementById('dateTo').value;

    // Validate: from <= to
    if (fromDate && toDate && fromDate > toDate) {
        alert('Tanggal dari tidak boleh lebih besar dari tanggal sampai.');
        return;
    }

    loadOrders(fromDate || null, toDate || null);
}

function handleClearFilter() {
    document.getElementById('dateFrom').value = '';
    document.getElementById('dateTo').value = '';
    loadOrders();
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('id-ID', {
        style: 'currency',
        currency: 'IDR',
        minimumFractionDigits: 0
    }).format(amount);
}

function formatDate(dateString) {
    const date = new Date(dateString);
    return new Intl.DateTimeFormat('id-ID', {
        year: 'numeric',
        month: 'long',
        day: 'numeric'
    }).format(date);
}

function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

