// Login Page - Client-side Validation and UX

// Load TokenManager utility
const script = document.createElement('script');
script.src = '/js/token-manager.js';
document.head.appendChild(script);

document.addEventListener('DOMContentLoaded', function() {
    setupValidation();
    loadRememberedEmail();
});

function setupValidation() {
    const form = document.getElementById('loginForm');
    const emailOrPhoneInput = document.getElementById('emailOrPhone');
    const passwordInput = document.getElementById('password');
    const loginBtn = document.getElementById('loginBtn');

    // Real-time validation
    emailOrPhoneInput.addEventListener('input', function() {
        validateEmailOrPhone(this);
        updateSubmitButton();
    });

    passwordInput.addEventListener('input', function() {
        validatePassword(this);
        updateSubmitButton();
    });

    // Form submission
    form.addEventListener('submit', async function(e) {
        e.preventDefault();
        
        // Clear previous errors
        clearErrors();
        hideMessages();

        const isValid = validateForm();
        if (!isValid) {
            return;
        }

        await submitLogin();
    });
}

function validateEmailOrPhone(input) {
    const value = input.value.trim();
    const errorElement = document.getElementById('emailOrPhoneError');
    
    if (value === '') {
        showError(input, errorElement, 'Email atau nomor HP wajib diisi.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validatePassword(input) {
    const value = input.value;
    const errorElement = document.getElementById('passwordError');
    
    if (value === '') {
        showError(input, errorElement, 'Password wajib diisi.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateForm() {
    const emailOrPhoneValid = validateEmailOrPhone(document.getElementById('emailOrPhone'));
    const passwordValid = validatePassword(document.getElementById('password'));
    
    return emailOrPhoneValid && passwordValid;
}

function updateSubmitButton() {
    const emailOrPhone = document.getElementById('emailOrPhone').value.trim();
    const password = document.getElementById('password').value;
    const loginBtn = document.getElementById('loginBtn');
    
    loginBtn.disabled = !(emailOrPhone && password);
}

function showError(input, errorElement, message) {
    input.classList.add('error');
    input.classList.remove('field-valid');
    errorElement.textContent = message;
}

function clearError(input, errorElement) {
    input.classList.remove('error');
    input.classList.add('field-valid');
    errorElement.textContent = '';
}

function clearErrors() {
    document.querySelectorAll('.error-message').forEach(el => el.textContent = '');
    document.querySelectorAll('.form-control').forEach(el => {
        el.classList.remove('error', 'field-valid');
    });
}

function hideMessages() {
    document.getElementById('successMessage').style.display = 'none';
    document.getElementById('errorMessage').style.display = 'none';
}

function showMessage(elementId, message) {
    const element = document.getElementById(elementId);
    element.textContent = message;
    element.style.display = 'block';
}

async function submitLogin() {
    const emailOrPhone = document.getElementById('emailOrPhone').value.trim();
    const password = document.getElementById('password').value;
    const rememberMe = document.getElementById('rememberMe').checked;
    const returnUrl = getUrlParameter('returnUrl') || '/';

    const loginBtn = document.getElementById('loginBtn');
    loginBtn.disabled = true;
    loginBtn.textContent = 'Memproses...';

    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/auth/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                emailOrPhone: emailOrPhone,
                password: password,
                rememberMe: rememberMe
            })
        });

        const result = await response.json();

        if (response.ok && result.success) {
            // Store token using TokenManager
            const expirationDate = new Date(result.data.expiresAt);
            TokenManager.setToken(result.data.token, expirationDate, rememberMe);
            
            if (rememberMe) {
                TokenManager.setRememberedEmail(emailOrPhone);
            }

            showMessage('successMessage', 'Login berhasil! Mengalihkan...');
            
            setTimeout(() => {
                window.location.href = returnUrl;
            }, 1000);
        } else {
            showMessage('errorMessage', result.message || 'Email/nomor HP atau password salah.');
            loginBtn.disabled = false;
            loginBtn.textContent = 'Login';
        }
    } catch (error) {
        console.error('Login error:', error);
        showMessage('errorMessage', 'Terjadi kesalahan saat menghubungi server.');
        loginBtn.disabled = false;
        loginBtn.textContent = 'Login';
    }
}

function loadRememberedEmail() {
    const rememberedEmail = TokenManager.getRememberedEmail();
    if (rememberedEmail) {
        document.getElementById('emailOrPhone').value = rememberedEmail;
        document.getElementById('rememberMe').checked = true;
        updateSubmitButton();
    }
}

function getUrlParameter(name) {
    const urlParams = new URLSearchParams(window.location.search);
    return urlParams.get(name);
}

// Password toggle
function togglePassword(fieldId) {
    const input = document.getElementById(fieldId);
    const button = input.nextElementSibling;
    
    if (input.type === 'password') {
        input.type = 'text';
        button.textContent = '🙈';
    } else {
        input.type = 'password';
        button.textContent = '👁️';
    }
}

