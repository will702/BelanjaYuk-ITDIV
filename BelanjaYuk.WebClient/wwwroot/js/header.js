// Header script to show seller shop name when user is a seller

function loadSellerShopLink() {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    const shopLinkContainer = document.getElementById('shopLinkContainer');
    const registerSellerLinkContainer = document.getElementById('registerSellerLinkContainer');
    
    if (!token) {
        // Hide both links if not logged in
        if (shopLinkContainer) {
            shopLinkContainer.style.display = 'none';
        }
        if (registerSellerLinkContainer) {
            registerSellerLinkContainer.style.display = 'none';
        }
        return;
    }

    // Check if user is seller and get shop name
    const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
    fetch(`${apiBaseUrl}/sellers/me`, {
        headers: {
            'Authorization': `Bearer ${token}`
        }
    })
    .then(response => {
        if (response.ok) {
            return response.json();
        }
        return null;
    })
    .then(result => {
        const shopLinkContainer = document.getElementById('shopLinkContainer');
        const registerSellerLinkContainer = document.getElementById('registerSellerLinkContainer');
        
        if (result && result.success && result.data) {
            // User is a seller - show shop name button
            const sellerName = result.data.sellerName;
            const shopLink = document.getElementById('shopLink');
            
            if (shopLink && shopLinkContainer) {
                shopLink.textContent = sellerName;
                shopLink.href = '/Seller/Dashboard';
                shopLinkContainer.style.display = 'block';
            }
            
            // Hide register seller link
            if (registerSellerLinkContainer) {
                registerSellerLinkContainer.style.display = 'none';
            }
        } else {
            // User is logged in but NOT a seller - show register seller link
            if (shopLinkContainer) {
                shopLinkContainer.style.display = 'none';
            }
            
            if (registerSellerLinkContainer) {
                registerSellerLinkContainer.style.display = 'block';
            }
        }
    })
    .catch(error => {
        console.error('Error loading seller info:', error);
        const shopLinkContainer = document.getElementById('shopLinkContainer');
        const registerSellerLinkContainer = document.getElementById('registerSellerLinkContainer');
        const currentToken = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
        
        if (shopLinkContainer) {
            shopLinkContainer.style.display = 'none';
        }
        // If logged in but error, show register seller link as fallback
        if (registerSellerLinkContainer && currentToken) {
            registerSellerLinkContainer.style.display = 'block';
        }
    });
}

// Run on page load
document.addEventListener('DOMContentLoaded', function() {
    loadSellerShopLink();
    updateHeaderAuthStatus();
});

// Also update login/logout status
function updateHeaderAuthStatus() {
    loadSellerShopLink();
    
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    const loginLink = document.getElementById('loginLink') || document.querySelector('.nav-menu a[href="/Account/Login"]');
    
    if (token && loginLink) {
        loginLink.textContent = 'Keluar';
        loginLink.href = '#';
        // Remove old listeners to prevent duplicates
        const newLoginLink = loginLink.cloneNode(true);
        loginLink.parentNode.replaceChild(newLoginLink, loginLink);
        newLoginLink.addEventListener('click', function(e) {
            e.preventDefault();
            e.stopPropagation();
            
            // Clear all tokens
            if (typeof TokenManager !== 'undefined') {
                if (TokenManager.clearToken) {
                    TokenManager.clearToken();
                } else if (TokenManager.removeToken) {
                    TokenManager.removeToken();
                }
            }
            
            // Fallback: clear tokens manually
            sessionStorage.removeItem('authToken');
            localStorage.removeItem('authToken');
            localStorage.removeItem('tokenExpiration');
            localStorage.removeItem('rememberedEmail');
            
            // Clear all seller-related UI immediately
            const shopLinkContainer = document.getElementById('shopLinkContainer');
            const registerSellerLinkContainer = document.getElementById('registerSellerLinkContainer');
            if (shopLinkContainer) shopLinkContainer.style.display = 'none';
            if (registerSellerLinkContainer) registerSellerLinkContainer.style.display = 'none';
            
            // Redirect to home page (will reload and show "Masuk")
            window.location.href = '/';
        });
    } else if (!token && loginLink) {
        loginLink.textContent = 'Masuk';
        loginLink.href = '/Account/Login';
    }
}

