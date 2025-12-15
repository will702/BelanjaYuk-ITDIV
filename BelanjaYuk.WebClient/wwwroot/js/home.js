// Home Page - Product Listing with Search and Categories

let currentPage = 1;
let pageSize = 12;
let totalPages = 1;
let currentCategory = '';
let currentSearch = '';
let categories = [];

document.addEventListener('DOMContentLoaded', function() {
    initializeHome();
});

async function initializeHome() {
    await loadCategories();
    await loadProducts();
    setupEventListeners();
}

async function loadCategories() {
    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/categories`);
        const result = await response.json();

        if (result.success && result.data) {
            categories = result.data;
            renderCategories();
        }
    } catch (error) {
        console.error('Error loading categories:', error);
    }
}

function renderCategories() {
    const container = document.getElementById('categoryFilter');
    
    // Add "Semua" option
    const allChip = document.createElement('div');
    allChip.className = 'category-chip active';
    allChip.dataset.categoryId = '';
    allChip.textContent = 'Semua';
    allChip.addEventListener('click', () => selectCategory(''));
    
    container.innerHTML = '';
    container.appendChild(allChip);

    // Add category chips
    categories.forEach(cat => {
        const chip = document.createElement('div');
        chip.className = 'category-chip';
        chip.dataset.categoryId = cat.idCategory || cat.IdCategory;
        chip.textContent = cat.categoryName || cat.CategoryName;
        chip.addEventListener('click', () => selectCategory(chip.dataset.categoryId));
        container.appendChild(chip);
    });
}

function selectCategory(categoryId) {
    currentCategory = categoryId;
    currentPage = 1;
    
    // Update active state
    document.querySelectorAll('.category-chip').forEach(chip => {
        if (chip.dataset.categoryId === categoryId) {
            chip.classList.add('active');
        } else {
            chip.classList.remove('active');
        }
    });

    loadProducts();
}

async function loadProducts() {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    
    document.getElementById('loadingSpinner').style.display = 'block';
    document.getElementById('productsGrid').style.display = 'none';
    document.getElementById('emptyState').style.display = 'none';
    document.getElementById('pagination').style.display = 'none';

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        let url = `${apiBaseUrl}/products?page=${currentPage}&pageSize=${pageSize}`;
        
        if (currentSearch) {
            url += `&search=${encodeURIComponent(currentSearch)}`;
        }
        
        if (currentCategory) {
            url += `&categoryId=${currentCategory}`;
        }

        const headers = {};
        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }

        const response = await fetch(url, { headers });
        const result = await response.json();

        document.getElementById('loadingSpinner').style.display = 'none';

        if (result.success && result.data) {
            const products = result.data.data || result.data.Data || [];
            totalPages = result.data.totalPages || result.data.TotalPages || 1;

            if (products.length > 0) {
                renderProducts(products);
                renderPagination();
            } else {
                document.getElementById('emptyState').style.display = 'block';
            }
        } else {
            document.getElementById('emptyState').style.display = 'block';
        }
    } catch (error) {
        console.error('Error loading products:', error);
        document.getElementById('loadingSpinner').style.display = 'none';
        document.getElementById('emptyState').style.display = 'block';
    }
}

function renderProducts(products) {
    const grid = document.getElementById('productsGrid');
    grid.innerHTML = '';
    grid.style.display = 'grid';

    products.forEach(product => {
        const card = document.createElement('div');
        card.className = 'product-card';
        
        const productId = product.idProduct || product.IdProduct;
        const productName = product.productName || product.ProductName;
        const categoryName = product.categoryName || product.CategoryName || '';
        const sellerName = product.sellerName || product.SellerName || '';
        const price = product.price || product.Price || 0;
        const discountPercent = product.discountPercent || product.DiscountPercent;
        const discountAmount = product.discountAmount || product.DiscountAmount;
        const finalPrice = product.finalPrice || product.FinalPrice || price;
        const rating = product.rating || product.Rating || 0;
        const stock = product.stock || product.Stock || 0;
        const images = product.images || product.Images || [];
        const primaryImage = images.find(img => (img.isPrimary || img.IsPrimary)) || images[0];
        const imageUrl = primaryImage ? (primaryImage.imageUrl || primaryImage.ImageUrl) : null;

        const hasDiscount = (discountPercent && discountPercent > 0) || (discountAmount && discountAmount > 0);

        let stockClass = 'stock-available';
        let stockText = `Stok: ${stock}`;
        if (stock === 0) {
            stockClass = 'stock-out';
            stockText = 'Stok Habis';
        } else if (stock < 10) {
            stockClass = 'stock-low';
            stockText = `Stok Terbatas (${stock})`;
        }

        card.innerHTML = `
            ${imageUrl 
                ? `<img src="${imageUrl}" alt="${productName}" class="product-image" />`
                : '<div class="product-image" style="background: #eee; display: flex; align-items: center; justify-content: center; color: #999;">No Image</div>'
            }
            <div class="product-info">
                <div class="product-category">${categoryName}</div>
                ${sellerName ? `<div class="product-seller">Toko: ${sellerName}</div>` : ''}
                <div class="product-name">${productName}</div>
                
                <div class="product-price">
                    ${hasDiscount 
                        ? `<span class="original-price">${formatCurrency(price)}</span>`
                        : ''
                    }
                    <span class="final-price">${formatCurrency(finalPrice)}</span>
                </div>

                <div class="product-rating">
                    <span class="rating-display">
                        <span class="rating-stars">${getRatingStars(rating)}</span>
                        <span class="rating-number">${rating.toFixed(1)}</span>
                    </span>
                </div>

                <div class="product-stock ${stockClass}">${stockText}</div>

                <button class="btn btn-primary btn-add-cart" 
                        onclick="addToCart('${productId}')"
                        ${stock === 0 ? 'disabled' : ''}>
                    ${stock === 0 ? 'Stok Habis' : 'Tambah ke Keranjang'}
                </button>
            </div>
        `;

        grid.appendChild(card);
    });
}

function getRatingStars(rating) {
    const fullStars = Math.floor(rating);
    const hasHalfStar = rating - fullStars >= 0.5;
    let stars = '★'.repeat(fullStars);
    if (hasHalfStar) {
        stars += '☆';
    }
    stars += '☆'.repeat(5 - fullStars - (hasHalfStar ? 1 : 0));
    return stars;
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('id-ID', {
        style: 'currency',
        currency: 'IDR',
        minimumFractionDigits: 0
    }).format(amount);
}

function setupEventListeners() {
    // Search input validation and submit
    const searchInput = document.getElementById('searchInput');
    const searchBtn = document.getElementById('searchBtn');

    searchInput.addEventListener('input', function() {
        // Validate: disallow only spaces/symbols
        const value = this.value.trim();
        const hasValidChars = /[a-zA-Z0-9]/.test(value);
        
        if (value && !hasValidChars) {
            this.value = '';
            showToast('error', 'Pencarian tidak valid', 'Masukkan kata kunci yang valid (huruf atau angka)');
        }
    });

    searchInput.addEventListener('keypress', function(e) {
        if (e.key === 'Enter') {
            performSearch();
        }
    });

    searchBtn.addEventListener('click', performSearch);
}

function performSearch() {
    const searchValue = document.getElementById('searchInput').value.trim();
    
    // Validate: must contain at least one alphanumeric character
    if (searchValue && !/[a-zA-Z0-9]/.test(searchValue)) {
        showToast('error', 'Pencarian tidak valid', 'Masukkan kata kunci yang valid (huruf atau angka)');
        return;
    }

    currentSearch = searchValue;
    currentPage = 1;
    loadProducts();
}

async function addToCart(productId) {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    
    if (!token) {
        showToast('error', 'Login Diperlukan', 'Silakan login terlebih dahulu untuk menambahkan produk ke keranjang');
        setTimeout(() => {
            window.location.href = '/Account/Login?returnUrl=' + encodeURIComponent(window.location.pathname);
        }, 1500);
        return;
    }

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/cart/items`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({
                productId: productId,
                quantity: 1
            })
        });

        const result = await response.json();

        if (response.ok && result.success) {
            showToast('success', 'Berhasil', 'Produk telah ditambahkan ke keranjang');
        } else {
            showToast('error', 'Gagal', result.message || 'Gagal menambahkan produk ke keranjang');
        }
    } catch (error) {
        console.error('Error adding to cart:', error);
        showToast('error', 'Kesalahan', 'Terjadi kesalahan saat menambahkan produk');
    }
}

function showToast(type, title, message) {
    const container = document.getElementById('toastContainer');
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    
    toast.innerHTML = `
        <div class="toast-message">${title}</div>
        <div class="toast-detail">${message}</div>
    `;

    container.appendChild(toast);

    // Auto remove after 3 seconds
    setTimeout(() => {
        toast.style.animation = 'slideIn 0.3s ease-out reverse';
        setTimeout(() => {
            toast.remove();
        }, 300);
    }, 3000);
}

function renderPagination() {
    if (totalPages <= 1) {
        document.getElementById('pagination').style.display = 'none';
        return;
    }

    document.getElementById('pagination').style.display = 'flex';
    document.getElementById('pageInfo').textContent = `Halaman ${currentPage} dari ${totalPages}`;
    document.getElementById('prevPage').disabled = currentPage === 1;
    document.getElementById('nextPage').disabled = currentPage === totalPages;

    document.getElementById('prevPage').onclick = () => {
        if (currentPage > 1) {
            currentPage--;
            loadProducts();
            window.scrollTo({ top: 0, behavior: 'smooth' });
        }
    };

    document.getElementById('nextPage').onclick = () => {
        if (currentPage < totalPages) {
            currentPage++;
            loadProducts();
            window.scrollTo({ top: 0, behavior: 'smooth' });
        }
    };
}

