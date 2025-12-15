// Token Management Utility - Handles Remember Me token persistence

const TokenManager = {
    // Get token from localStorage (remember me) or sessionStorage
    getToken: function() {
        // Check localStorage first (remember me)
        const rememberedToken = localStorage.getItem('authToken');
        const tokenExpiration = localStorage.getItem('tokenExpiration');
        
        if (rememberedToken && tokenExpiration) {
            const expirationDate = new Date(tokenExpiration);
            if (expirationDate > new Date()) {
                // Token still valid
                return rememberedToken;
            } else {
                // Token expired, clean up
                localStorage.removeItem('authToken');
                localStorage.removeItem('tokenExpiration');
                localStorage.removeItem('rememberedEmail');
            }
        }
        
        // Fall back to sessionStorage
        return sessionStorage.getItem('authToken');
    },

    // Set token based on remember me preference
    setToken: function(token, expirationDate, rememberMe = false) {
        if (rememberMe) {
            localStorage.setItem('authToken', token);
            localStorage.setItem('tokenExpiration', expirationDate.toISOString());
        } else {
            sessionStorage.setItem('authToken', token);
        }
    },

    // Clear all tokens
    clearToken: function() {
        sessionStorage.removeItem('authToken');
        localStorage.removeItem('authToken');
        localStorage.removeItem('tokenExpiration');
        localStorage.removeItem('rememberedEmail');
    },
    
    // Alias for clearToken (for backward compatibility)
    removeToken: function() {
        this.clearToken();
    },

    // Check if token exists and is valid
    hasValidToken: function() {
        const token = this.getToken();
        if (!token) return false;
        
        // Token exists, check expiration if in localStorage
        const tokenExpiration = localStorage.getItem('tokenExpiration');
        if (tokenExpiration) {
            const expirationDate = new Date(tokenExpiration);
            return expirationDate > new Date();
        }
        
        return true; // sessionStorage token (valid for session)
    },

    // Get remembered email
    getRememberedEmail: function() {
        return localStorage.getItem('rememberedEmail');
    },

    // Set remembered email
    setRememberedEmail: function(email) {
        localStorage.setItem('rememberedEmail', email);
    }
};

// Auto-check token validity on page load
document.addEventListener('DOMContentLoaded', function() {
    const token = TokenManager.getToken();
    if (!token && window.location.pathname !== '/Account/Login' && window.location.pathname !== '/Account/Register') {
        // Only redirect if not already on login/register pages
        // This prevents redirect loops
    }
});

