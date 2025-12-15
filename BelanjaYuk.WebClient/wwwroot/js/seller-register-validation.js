// Seller Register - Enhanced Client-side Validation

document.addEventListener('DOMContentLoaded', function() {
    setupSellerValidation();
});

function setupSellerValidation() {
    const form = document.getElementById('registerSellerForm');
    const sellerNameInput = document.getElementById('sellerName');
    const phoneNumberInput = document.getElementById('phoneNumber');
    const descriptionInput = document.getElementById('description');
    const addressInput = document.getElementById('address');
    const consentCheckbox = document.getElementById('consentCheckbox');
    const submitBtn = document.getElementById('submitBtn');

    // Real-time validation
    sellerNameInput.addEventListener('input', function() {
        validateSellerName(this);
        updateSubmitButton();
        updateUrlPreview(this.value.trim());
    });

    phoneNumberInput.addEventListener('input', function() {
        validatePhoneNumber(this);
        updateSubmitButton();
    });

    descriptionInput.addEventListener('input', function() {
        validateDescription(this);
        updateSubmitButton();
    });

    addressInput.addEventListener('input', function() {
        validateAddress(this);
        updateSubmitButton();
    });

    consentCheckbox.addEventListener('change', function() {
        updateSubmitButton();
    });

    // Character counters
    descriptionInput.addEventListener('input', function() {
        const length = this.value.length;
        const minChars = 30;
        const maxChars = 2000;
        if (length > 0) {
            showCharacterCount('description', length, minChars, maxChars);
        }
    });

    // Form submission
    form.addEventListener('submit', async function(e) {
        e.preventDefault();
        
        clearErrors();
        hideMessages();

        if (!validateForm()) {
            return;
        }

        await submitSellerRegistration();
    });
}

function validateSellerName(input) {
    const value = input.value.trim();
    const errorElement = document.getElementById('sellerNameError');
    
    if (value === '') {
        showError(input, errorElement, 'Nama toko wajib diisi.');
        return false;
    }
    
    if (value.length < 3) {
        showError(input, errorElement, 'Nama toko minimal 3 karakter.');
        return false;
    }
    
    if (value.length > 40) {
        showError(input, errorElement, 'Nama toko maksimal 40 karakter.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validatePhoneNumber(input) {
    const value = input.value.trim();
    const errorElement = document.getElementById('phoneNumberError');
    
    if (value === '') {
        clearError(input, errorElement);
        return true; // Optional
    }
    
    const cleaned = value.replace(/\s+/g, '').replace(/-/g, '');
    
    if (cleaned.startsWith('08')) {
        const digits = cleaned.substring(2);
        if (digits.length >= 8 && digits.length <= 11 && /^\d+$/.test(digits)) {
            clearError(input, errorElement);
            return true;
        }
    } else if (cleaned.startsWith('+628')) {
        const digits = cleaned.substring(4);
        if (digits.length >= 8 && digits.length <= 11 && /^\d+$/.test(digits)) {
            clearError(input, errorElement);
            return true;
        }
    }
    
    showError(input, errorElement, 'Nomor HP harus diawali dengan 08 atau +628 dan memiliki 10-13 digit.');
    return false;
}

function validateDescription(input) {
    const value = input.value.trim();
    const errorElement = document.getElementById('descriptionError');
    
    if (value === '') {
        showError(input, errorElement, 'Deskripsi wajib diisi.');
        return false;
    }
    
    if (value.length < 30) {
        showError(input, errorElement, 'Deskripsi minimal 30 karakter.');
        return false;
    }
    
    if (value.length > 2000) {
        showError(input, errorElement, 'Deskripsi maksimal 2000 karakter.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateAddress(input) {
    const value = input.value.trim();
    const errorElement = document.getElementById('addressError');
    
    if (value === '') {
        showError(input, errorElement, 'Alamat wajib diisi.');
        return false;
    }
    
    if (value.length < 10) {
        showError(input, errorElement, 'Alamat minimal 10 karakter.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateForm() {
    const validations = [
        validateSellerName(document.getElementById('sellerName')),
        validatePhoneNumber(document.getElementById('phoneNumber')),
        validateDescription(document.getElementById('description')),
        validateAddress(document.getElementById('address'))
    ];
    
    return validations.every(v => v === true);
}

function updateSubmitButton() {
    const consentCheckbox = document.getElementById('consentCheckbox');
    const sellerName = document.getElementById('sellerName').value.trim();
    const description = document.getElementById('description').value.trim();
    const address = document.getElementById('address').value.trim();
    const submitBtn = document.getElementById('submitBtn');
    
    const isFormValid = sellerName.length >= 3 && 
                       sellerName.length <= 40 &&
                       description.length >= 30 && 
                       description.length <= 2000 &&
                       address.length >= 10;
    
    submitBtn.disabled = !(consentCheckbox.checked && isFormValid);
}

function showCharacterCount(fieldId, current, min, max) {
    // Could add visual feedback here
    const input = document.getElementById(fieldId);
    if (current < min) {
        input.setCustomValidity(`Minimal ${min} karakter. Saat ini: ${current}`);
    } else if (current > max) {
        input.setCustomValidity(`Maksimal ${max} karakter. Saat ini: ${current}`);
    } else {
        input.setCustomValidity('');
    }
}

function showError(input, errorElement, message) {
    input.classList.add('error', 'field-invalid');
    input.classList.remove('field-valid');
    if (errorElement) {
        errorElement.textContent = message;
    }
}

function clearError(input, errorElement) {
    input.classList.remove('error', 'field-invalid');
    input.classList.add('field-valid');
    if (errorElement) {
        errorElement.textContent = '';
    }
}

function clearErrors() {
    document.querySelectorAll('.error-message').forEach(el => el.textContent = '');
    document.querySelectorAll('.form-control').forEach(el => {
        el.classList.remove('error', 'field-valid', 'field-invalid');
    });
}

function hideMessages() {
    const successMsg = document.getElementById('successMessage');
    const errorMsg = document.getElementById('errorMessage');
    if (successMsg) successMsg.style.display = 'none';
    if (errorMsg) errorMsg.style.display = 'none';
}

// URL Preview and Uniqueness Check
let urlCheckTimeout = null;

function updateUrlPreview(sellerName) {
    if (!sellerName || sellerName.length < 3) {
        document.getElementById('urlPreviewGroup').style.display = 'none';
        return;
    }

    // Generate URL slug (same logic as backend)
    let slug = sellerName.toLowerCase()
        .replace(/[^a-z0-9]+/g, '-')
        .replace(/^-+|-+$/g, '');
    
    if (slug.length > 50) {
        slug = slug.substring(0, 50).replace(/-+$/, '');
    }

    const previewElement = document.getElementById('urlSlugPreview');
    previewElement.textContent = slug;
    document.getElementById('urlPreviewGroup').style.display = 'block';

    // Check uniqueness (debounced)
    clearTimeout(urlCheckTimeout);
    urlCheckTimeout = setTimeout(() => {
        checkUrlUniqueness(slug);
    }, 500);
}

async function checkUrlUniqueness(urlSlug) {
    const token = TokenManager ? TokenManager.getToken() : (sessionStorage.getItem('authToken') || localStorage.getItem('authToken'));
    if (!token) return;

    try {
        const apiBaseUrl = '/api/v1';
        // Note: We'd need an endpoint to check URL uniqueness
        // For now, we'll validate on submit
        const errorElement = document.getElementById('urlSlugError');
        if (errorElement) {
            errorElement.textContent = '';
        }
    } catch (error) {
        console.error('Error checking URL uniqueness:', error);
    }
}

