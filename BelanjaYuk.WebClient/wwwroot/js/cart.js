// Cart Management JavaScript

let cart = null;
let paymentMethods = [];

document.addEventListener('DOMContentLoaded', function() {
    initializeCart();
});

async function initializeCart() {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) {
        window.location.href = '/Account/Login';
        return;
    }

    await Promise.all([
        loadCart(),
        loadPaymentMethods()
    ]);

    setupEventListeners();
}

async function loadCart() {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) return;

    document.getElementById('loadingState').style.display = 'block';
    document.getElementById('emptyState').style.display = 'none';
    document.getElementById('cartWithItems').style.display = 'none';

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/cart`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const result = await response.json();

        document.getElementById('loadingState').style.display = 'none';

        if (result.success && result.data) {
            cart = result.data;
            
            // API returns PascalCase (Items, Subtotal, etc.)
            const items = cart.Items || cart.items || [];
            if (items.length > 0) {
                renderCart();
                updateSummary();
            } else {
                document.getElementById('emptyState').style.display = 'block';
            }
        } else {
            document.getElementById('emptyState').style.display = 'block';
        }
    } catch (error) {
        console.error('Error loading cart:', error);
        document.getElementById('loadingState').style.display = 'none';
        document.getElementById('emptyState').style.display = 'block';
    }
}

async function loadPaymentMethods() {
    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/payments`);
        const result = await response.json();

        if (result.success && result.data) {
            paymentMethods = result.data.filter(p => p.isActive && (p.paymentName.toLowerCase().includes('transfer') || p.paymentName.toLowerCase().includes('cod')));
            
            const paymentSelect = document.getElementById('paymentMethod');
            paymentSelect.innerHTML = '<option value="">Pilih Metode Pembayaran</option>';
            
            paymentMethods.forEach(payment => {
                const option = document.createElement('option');
                option.value = payment.idPayment;
                option.textContent = payment.paymentName;
                paymentSelect.appendChild(option);
            });
        }
    } catch (error) {
        console.error('Error loading payment methods:', error);
    }
}

function setupEventListeners() {
    // Shipping cost change
    document.getElementById('shippingCost').addEventListener('input', function() {
        updateSummary();
        validateCheckout();
    });

    // Payment method change
    document.getElementById('paymentMethod').addEventListener('change', function() {
        validateCheckout();
    });
}

function renderCart() {
    const tbody = document.getElementById('cartTableBody');
    tbody.innerHTML = '';

    // API returns PascalCase
    const items = cart.Items || cart.items || [];
    
    items.forEach(item => {
        const row = document.createElement('tr');
        
        // Handle both PascalCase and camelCase from API
        const idCart = item.IdCart || item.idCart;
        const productImageUrl = item.ProductImageUrl || item.productImageUrl;
        const productName = item.ProductName || item.productName;
        const categoryName = item.CategoryName || item.categoryName;
        const price = item.Price || item.price || 0;
        const discountPercent = item.DiscountPercent || item.discountPercent;
        const discountAmount = item.DiscountAmount || item.discountAmount;
        const finalPrice = item.FinalPrice || item.finalPrice || 0;
        const quantity = item.Quantity || item.quantity || 1;
        const subtotal = item.Subtotal || item.subtotal || 0;
        
        const hasDiscount = (discountPercent && discountPercent > 0) || (discountAmount && discountAmount > 0);
        
        row.innerHTML = `
            <td>
                <div class="cart-item">
                    ${productImageUrl 
                        ? `<img src="${productImageUrl}" alt="${productName}" class="cart-item-image" />`
                        : '<div class="cart-item-image" style="background: #eee; display: flex; align-items: center; justify-content: center;">No Image</div>'
                    }
                    <div class="cart-item-info">
                        <div class="cart-item-name">${productName}</div>
                        ${categoryName ? `<div class="cart-item-category">${categoryName}</div>` : ''}
                    </div>
                </div>
            </td>
            <td>
                <div class="price-section">
                    ${hasDiscount 
                        ? `<span class="original-price">${formatCurrency(price)}</span>`
                        : ''
                    }
                    <span class="final-price">${formatCurrency(finalPrice)}</span>
                </div>
            </td>
            <td>
                <div class="quantity-controls">
                    <button class="quantity-btn" onclick="updateQuantity('${idCart}', ${quantity - 1})" ${quantity <= 1 ? 'disabled' : ''}>-</button>
                    <input type="number" class="quantity-input" value="${quantity}" min="1" max="99" 
                           onchange="updateQuantity('${idCart}', parseInt(this.value))" />
                    <button class="quantity-btn" onclick="updateQuantity('${idCart}', ${quantity + 1})" ${quantity >= 99 ? 'disabled' : ''}>+</button>
                </div>
            </td>
            <td>
                <strong>${formatCurrency(subtotal)}</strong>
            </td>
            <td>
                <button class="delete-btn" onclick="deleteCartItem('${idCart}')" title="Hapus">🗑️</button>
            </td>
        `;
        
        tbody.appendChild(row);
    });

    document.getElementById('cartWithItems').style.display = 'block';
}

function updateSummary() {
    if (!cart) return;

    let shippingCost = parseFloat(document.getElementById('shippingCost').value) || 0;
    if (shippingCost < 0) {
        document.getElementById('shippingCost').value = 0;
        shippingCost = 0;
    }

    // API returns PascalCase
    const subtotal = cart.Subtotal || cart.subtotal || 0;
    const total = subtotal + shippingCost;

    document.getElementById('subtotalAmount').textContent = formatCurrency(subtotal);
    document.getElementById('totalAmount').textContent = formatCurrency(total);
}

function validateCheckout() {
    // API returns PascalCase
    const items = cart && (cart.Items || cart.items) || [];
    const hasItems = items.length > 0;
    const hasPayment = document.getElementById('paymentMethod').value !== '';
    
    const checkoutBtn = document.getElementById('checkoutBtn');
    checkoutBtn.disabled = !(hasItems && hasPayment);
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('id-ID', {
        style: 'currency',
        currency: 'IDR',
        minimumFractionDigits: 0
    }).format(amount);
}

async function updateQuantity(cartItemId, newQuantity) {
    if (newQuantity < 1 || newQuantity > 99) {
        return;
    }

    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) return;

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/cart/items/${cartItemId}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({ quantity: newQuantity })
        });

        const result = await response.json();

        if (response.ok && result.success) {
            // Reload cart
            await loadCart();
            validateCheckout();
        } else {
            alert(result.message || 'Gagal memperbarui jumlah.');
        }
    } catch (error) {
        console.error('Error updating quantity:', error);
        alert('Terjadi kesalahan saat memperbarui jumlah.');
    }
}

async function deleteCartItem(cartItemId) {
    if (!confirm('Apakah Anda yakin ingin menghapus item ini dari keranjang?')) {
        return;
    }

    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) return;

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/cart/items/${cartItemId}`, {
            method: 'DELETE',
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const result = await response.json();

        if (response.ok && result.success) {
            // Reload cart
            await loadCart();
            validateCheckout();
        } else {
            alert(result.message || 'Gagal menghapus item.');
        }
    } catch (error) {
        console.error('Error deleting cart item:', error);
        alert('Terjadi kesalahan saat menghapus item.');
    }
}

// Checkout handler
document.getElementById('checkoutBtn').addEventListener('click', async function() {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) return;

    const paymentId = document.getElementById('paymentMethod').value;
    const shippingCost = parseFloat(document.getElementById('shippingCost').value) || 0;

    if (!paymentId) {
        alert('Silakan pilih metode pembayaran.');
        return;
    }

    // API returns PascalCase
    const items = cart && (cart.Items || cart.items) || [];
    if (items.length === 0) {
        alert('Keranjang kosong.');
        return;
    }

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/cart/checkout`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({
                paymentId: paymentId,
                shippingCost: shippingCost
            })
        });

        const result = await response.json();

        if (response.ok && result.success) {
            document.getElementById('successMessage').textContent = `Checkout berhasil! Nomor transaksi: ${result.data.transactionNumber}`;
            document.getElementById('successMessage').style.display = 'block';
            document.getElementById('errorMessage').style.display = 'none';

            // Redirect to orders page after 2 seconds
            setTimeout(() => {
                window.location.href = '/Orders';
            }, 2000);
        } else {
            document.getElementById('errorMessage').textContent = result.message || 'Gagal melakukan checkout.';
            document.getElementById('errorMessage').style.display = 'block';
            document.getElementById('successMessage').style.display = 'none';
        }
    } catch (error) {
        console.error('Error during checkout:', error);
        document.getElementById('errorMessage').textContent = 'Terjadi kesalahan saat melakukan checkout.';
        document.getElementById('errorMessage').style.display = 'block';
        document.getElementById('successMessage').style.display = 'none';
    }
});

