// Seller Dashboard - Product Management

let currentSellerId = null;
let categories = [];
let products = [];
let searchTimeout = null;

// Initialize on page load
document.addEventListener('DOMContentLoaded', function() {
    initializeDashboard();
});

async function initializeDashboard() {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) {
        window.location.href = '/Account/Login';
        return;
    }

    try {
        // Get seller profile
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const sellerResponse = await fetch(`${apiBaseUrl}/sellers/me`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        if (sellerResponse.ok) {
            const sellerResult = await sellerResponse.json();
            if (sellerResult.success && sellerResult.data) {
                currentSellerId = sellerResult.data.idUserSeller;
                loadCategories();
                loadProducts();
            } else {
                // User doesn't have seller profile yet
                window.location.href = '/Seller/Register';
            }
        } else if (sellerResponse.status === 404) {
            window.location.href = '/Seller/Register';
        } else {
            console.error('Error loading seller profile');
        }
    } catch (error) {
        console.error('Error:', error);
    }

    // Setup event listeners
    setupEventListeners();
}

function setupEventListeners() {
    // Search with debounce (min 2 chars)
    document.getElementById('productSearch').addEventListener('input', function(e) {
        const searchTerm = e.target.value.trim();
        
        clearTimeout(searchTimeout);
        
        if (searchTerm.length === 0) {
            loadProducts();
        } else if (searchTerm.length >= 2) {
            searchTimeout = setTimeout(() => {
                searchProducts(searchTerm);
            }, 300);
        }
    });

    // Add product button
    document.getElementById('addProductBtn').addEventListener('click', function() {
        openProductModal();
    });

    // Modal close
    document.querySelector('.close')?.addEventListener('click', closeProductModal);
    document.getElementById('cancelBtn')?.addEventListener('click', closeProductModal);

    // Product form submit
    document.getElementById('productForm')?.addEventListener('submit', handleProductSubmit);
}

async function loadCategories() {
    const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
    try {
        const response = await fetch(`${apiBaseUrl}/categories`);
        const result = await response.json();
        
        if (result.success && result.data) {
            categories = result.data;
            const categorySelect = document.getElementById('productCategory');
            categorySelect.innerHTML = '<option value="">Pilih Kategori</option>';
            
            categories.forEach(cat => {
                const option = document.createElement('option');
                option.value = cat.idCategory;
                option.textContent = cat.categoryName;
                categorySelect.appendChild(option);
            });
        }
    } catch (error) {
        console.error('Error loading categories:', error);
    }
}

async function loadProducts() {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token || !currentSellerId) return;

    document.getElementById('loadingState').style.display = 'block';
    document.getElementById('productsTable').style.display = 'none';
    document.getElementById('emptyState').style.display = 'none';

    try {
        // Load seller's products by filtering
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/products?sellerId=${currentSellerId}&pageSize=100`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const result = await response.json();

        document.getElementById('loadingState').style.display = 'none';

        if (result.success && result.data && result.data.data) {
            products = result.data.data.filter(p => p.idUserSeller === currentSellerId);
            renderProducts(products);
        } else {
            products = [];
            renderProducts([]);
        }
    } catch (error) {
        console.error('Error loading products:', error);
        document.getElementById('loadingState').style.display = 'none';
        products = [];
        renderProducts([]);
    }
}

function renderProducts(productsToRender) {
    const tbody = document.getElementById('productsTableBody');
    tbody.innerHTML = '';

    if (productsToRender.length === 0) {
        document.getElementById('productsTable').style.display = 'none';
        document.getElementById('emptyState').style.display = 'block';
        return;
    }

    document.getElementById('productsTable').style.display = 'table';
    document.getElementById('emptyState').style.display = 'none';

    productsToRender.forEach(product => {
        const row = document.createElement('tr');
        
        const primaryImage = product.images && product.images.length > 0 
            ? product.images.find(img => img.isPrimary) || product.images[0]
            : null;

        row.innerHTML = `
            <td>
                ${primaryImage 
                    ? `<img src="${primaryImage.imageUrl}" alt="${product.productName}" style="width: 50px; height: 50px; object-fit: cover;" />`
                    : '<span>No Image</span>'
                }
            </td>
            <td>${product.productName}</td>
            <td>
                ${product.discountPercent || product.discountAmount 
                    ? `<span style="text-decoration: line-through; color: gray;">${formatCurrency(product.price)}</span><br/>
                       <span style="color: red; font-weight: bold;">${formatCurrency(product.finalPrice)}</span>`
                    : formatCurrency(product.price)
                }
            </td>
            <td>${product.stock}</td>
            <td>
                <button class="btn btn-sm btn-warning" onclick="editProduct('${product.idProduct}')">Edit</button>
                <button class="btn btn-sm btn-danger" onclick="deleteProduct('${product.idProduct}')">Hapus</button>
            </td>
        `;
        
        tbody.appendChild(row);
    });
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('id-ID', {
        style: 'currency',
        currency: 'IDR',
        minimumFractionDigits: 0
    }).format(amount);
}

async function searchProducts(searchTerm) {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token || !currentSellerId) return;

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/products?search=${encodeURIComponent(searchTerm)}&sellerId=${currentSellerId}&pageSize=100`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const result = await response.json();

        if (result.success && result.data && result.data.data) {
            // Filter to only show seller's products
            const filteredProducts = result.data.data.filter(p => p.idUserSeller === currentSellerId);
            renderProducts(filteredProducts);
        }
    } catch (error) {
        console.error('Error searching products:', error);
    }
}

function openProductModal(productId = null) {
    document.getElementById('productModal').style.display = 'block';
    document.getElementById('productId').value = productId || '';
    document.getElementById('modalTitle').textContent = productId ? 'Edit Produk' : 'Tambah Produk';
    document.getElementById('productForm').reset();

    if (productId) {
        loadProductForEdit(productId);
    }
}

function closeProductModal() {
    document.getElementById('productModal').style.display = 'none';
    document.getElementById('productForm').reset();
}

async function loadProductForEdit(productId) {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) return;

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/products/${productId}`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const result = await response.json();

        if (result.success && result.data) {
            const product = result.data;
            document.getElementById('productName').value = product.productName;
            document.getElementById('productCategory').value = product.idCategory;
            document.getElementById('productDescription').value = product.description || '';
            document.getElementById('productPrice').value = product.price;
            document.getElementById('discountPercent').value = product.discountPercent || '';
            document.getElementById('productStock').value = product.stock;
        }
    } catch (error) {
        console.error('Error loading product:', error);
    }
}

async function handleProductSubmit(e) {
    e.preventDefault();
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token || !currentSellerId) return;

    const productId = document.getElementById('productId').value;
    const formData = {
        idCategory: document.getElementById('productCategory').value,
        productName: document.getElementById('productName').value,
        description: document.getElementById('productDescription').value,
        price: parseFloat(document.getElementById('productPrice').value),
        discountPercent: document.getElementById('discountPercent').value 
            ? parseFloat(document.getElementById('discountPercent').value) 
            : null,
        stock: parseInt(document.getElementById('productStock').value)
    };

    try {
        let response;
        if (productId) {
            // Update
            const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
            response = await fetch(`${apiBaseUrl}/sellers/${currentSellerId}/products/${productId}`, {
                method: 'PUT',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${token}`
                },
                body: JSON.stringify(formData)
            });
        } else {
            // Create
            const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
            response = await fetch(`${apiBaseUrl}/sellers/${currentSellerId}/products`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${token}`
                },
                body: JSON.stringify(formData)
            });
        }

        const result = await response.json();

        if (response.ok && result.success) {
            // Upload images if any
            const imageFiles = document.getElementById('productImages').files;
            if (imageFiles.length > 0) {
                const productIdForImages = productId || result.data.idProduct;
                await uploadProductImages(productIdForImages, imageFiles);
            }

            closeProductModal();
            loadProducts();
            alert(productId ? 'Produk berhasil diperbarui.' : 'Produk berhasil ditambahkan.');
        } else {
            alert(result.message || 'Terjadi kesalahan.');
        }
    } catch (error) {
        console.error('Error saving product:', error);
        alert('Terjadi kesalahan saat menyimpan produk.');
    }
}

async function uploadProductImages(productId, imageFiles) {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) return;

    const formData = new FormData();
    for (let i = 0; i < imageFiles.length; i++) {
        formData.append('images', imageFiles[i]);
    }

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/products/${productId}/images`, {
            method: 'POST',
            headers: {
                'Authorization': `Bearer ${token}`
            },
            body: formData
        });

        const result = await response.json();
        if (!response.ok || !result.success) {
            console.error('Error uploading images:', result.message);
        }
    } catch (error) {
        console.error('Error uploading images:', error);
    }
}

async function editProduct(productId) {
    openProductModal(productId);
}

async function deleteProduct(productId) {
    if (!confirm('Apakah Anda yakin ingin menghapus produk ini?')) {
        return;
    }

    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token || !currentSellerId) return;

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/sellers/${currentSellerId}/products/${productId}`, {
            method: 'DELETE',
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const result = await response.json();

        if (response.ok && result.success) {
            loadProducts();
            alert('Produk berhasil dihapus.');
        } else {
            alert(result.message || 'Terjadi kesalahan saat menghapus produk.');
        }
    } catch (error) {
        console.error('Error deleting product:', error);
        alert('Terjadi kesalahan saat menghapus produk.');
    }
}

