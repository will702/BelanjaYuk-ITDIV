// Register Page - Client-side Validation and UX

document.addEventListener('DOMContentLoaded', function() {
    loadGenders();
    setupValidation();
});

async function loadGenders() {
    try {
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/diagnostics/genders`);
        
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        
        const result = await response.json();
        const genderSelect = document.getElementById('idGender');
        
        if (!genderSelect) {
            console.error('Gender select element not found');
            return;
        }
        
        // Clear existing options except the first one
        genderSelect.innerHTML = '<option value="">Pilih Jenis Kelamin</option>';
        
        if (result.success && result.data && Array.isArray(result.data) && result.data.length > 0) {
            result.data.forEach(gender => {
                const option = document.createElement('option');
                // Handle both PascalCase and camelCase from API
                const genderId = gender.idGender || gender.IdGender;
                const genderName = gender.genderName || gender.GenderName;
                
                if (genderId && genderName) {
                    option.value = genderId;
                    option.textContent = genderName;
                    genderSelect.appendChild(option);
                }
            });
            
            console.log(`Loaded ${result.data.length} gender options`);
        } else {
            // Fallback: Add default options if API doesn't return data
            console.warn('No gender data from API, using fallback');
            const fallbackGenders = [
                { id: '11111111-1111-1111-1111-111111111111', name: 'Laki-laki' },
                { id: '22222222-2222-2222-2222-222222222222', name: 'Perempuan' }
            ];
            
            fallbackGenders.forEach(gender => {
                const option = document.createElement('option');
                option.value = gender.id;
                option.textContent = gender.name;
                genderSelect.appendChild(option);
            });
        }
    } catch (error) {
        console.error('Error loading genders:', error);
        
        // Fallback on error
        const genderSelect = document.getElementById('idGender');
        if (genderSelect) {
            const fallbackGenders = [
                { id: '11111111-1111-1111-1111-111111111111', name: 'Laki-laki' },
                { id: '22222222-2222-2222-2222-222222222222', name: 'Perempuan' }
            ];
            
            fallbackGenders.forEach(gender => {
                const option = document.createElement('option');
                option.value = gender.id;
                option.textContent = gender.name;
                genderSelect.appendChild(option);
            });
        }
    }
}

function setupValidation() {
    const form = document.getElementById('registerForm');
    
    // Real-time validation for all fields
    setupFieldValidation('fullName', validateFullName);
    setupFieldValidation('username', validateUsername);
    setupFieldValidation('email', validateEmail);
    setupFieldValidation('phoneNumber', validatePhoneNumber, false); // Optional
    setupFieldValidation('password', validatePassword);
    setupFieldValidation('confirmPassword', function() {
        return validateConfirmPassword(this);
    });
    setupFieldValidation('dateOfBirth', validateDateOfBirth);
    setupFieldValidation('idGender', validateGender);
    
    // Optional address fields
    setupFieldValidation('addressLine1', validateAddressLine1, false);
    setupFieldValidation('province', validateProvince, false);
    setupFieldValidation('city', validateCity, false);
    setupFieldValidation('subdistrict', validateSubdistrict, false);
    setupFieldValidation('postalCode', validatePostalCode, false);

    // Form submission
    form.addEventListener('submit', async function(e) {
        e.preventDefault();
        
        clearErrors();
        hideMessages();

        if (!validateForm()) {
            return;
        }

        await submitRegister();
    });

    // Password confirmation real-time check
    document.getElementById('password').addEventListener('input', function() {
        validateConfirmPassword(document.getElementById('confirmPassword'));
    });

    document.getElementById('confirmPassword').addEventListener('input', function() {
        validateConfirmPassword(this);
    });
}

function setupFieldValidation(fieldId, validator, required = true) {
    const input = document.getElementById(fieldId);
    if (!input) return;

    input.addEventListener('blur', function() {
        validator(this);
    });

    if (required) {
        input.addEventListener('input', function() {
            validator(this);
            updateSubmitButton();
        });
    } else {
        input.addEventListener('input', function() {
            validator(this);
        });
    }
}

function validateFullName(input) {
    const value = input.value.trim();
    const errorElement = document.getElementById('fullNameError');
    
    if (value === '') {
        showError(input, errorElement, 'Nama lengkap wajib diisi.');
        return false;
    }
    
    if (value.length < 3) {
        showError(input, errorElement, 'Nama lengkap minimal 3 karakter.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateUsername(input) {
    const value = input.value.trim();
    const errorElement = document.getElementById('usernameError');
    
    if (value === '') {
        showError(input, errorElement, 'Username wajib diisi.');
        return false;
    }
    
    if (value.length < 5) {
        showError(input, errorElement, 'Username minimal 5 karakter.');
        return false;
    }
    
    if (value.length > 30) {
        showError(input, errorElement, 'Username maksimal 30 karakter.');
        return false;
    }
    
    if (!/^[a-z0-9_]+$/.test(value)) {
        showError(input, errorElement, 'Username hanya boleh mengandung huruf kecil, angka, dan underscore.');
        return false;
    }
    
    if (value.startsWith('_') || value.endsWith('_')) {
        showError(input, errorElement, 'Username tidak boleh diawali atau diakhiri dengan underscore.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateEmail(input) {
    const value = input.value.trim();
    const errorElement = document.getElementById('emailError');
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    
    if (value === '') {
        showError(input, errorElement, 'Email wajib diisi.');
        return false;
    }
    
    if (!emailRegex.test(value)) {
        showError(input, errorElement, 'Format email tidak valid.');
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
        return true; // Optional field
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

function validatePassword(input) {
    const value = input.value;
    const errorElement = document.getElementById('passwordError');
    
    if (value === '') {
        showError(input, errorElement, 'Password wajib diisi.');
        return false;
    }
    
    if (value.length < 8) {
        showError(input, errorElement, 'Password minimal 8 karakter.');
        return false;
    }
    
    const hasUpper = /[A-Z]/.test(value);
    const hasLower = /[a-z]/.test(value);
    const hasDigit = /\d/.test(value);
    
    if (!hasUpper || !hasLower || !hasDigit) {
        showError(input, errorElement, 'Password harus mengandung huruf besar, huruf kecil, dan angka.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateConfirmPassword(input) {
    const value = input.value;
    const passwordValue = document.getElementById('password').value;
    const errorElement = document.getElementById('confirmPasswordError');
    
    if (value === '') {
        showError(input, errorElement, 'Konfirmasi password wajib diisi.');
        return false;
    }
    
    if (value !== passwordValue) {
        showError(input, errorElement, 'Konfirmasi password tidak sama dengan password.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateDateOfBirth(input) {
    const value = input.value;
    const errorElement = document.getElementById('dateOfBirthError');
    
    if (value === '') {
        showError(input, errorElement, 'Tanggal lahir wajib diisi.');
        return false;
    }
    
    const dob = new Date(value);
    const today = new Date();
    let age = today.getFullYear() - dob.getFullYear();
    const monthDiff = today.getMonth() - dob.getMonth();
    if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < dob.getDate())) {
        age--;
    }
    
    if (age < 13) {
        showError(input, errorElement, 'Tanggal lahir harus memenuhi minimal usia 13 tahun.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateGender(input) {
    const value = input.value;
    const errorElement = document.getElementById('idGenderError');
    
    if (value === '') {
        showError(input, errorElement, 'Jenis kelamin wajib diisi.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateAddressLine1(input) {
    const value = input.value.trim();
    const errorElement = document.getElementById('addressLine1Error');
    
    if (value === '') {
        clearError(input, errorElement);
        return true; // Optional
    }
    
    if (value.length < 10) {
        showError(input, errorElement, 'Alamat minimal 10 karakter.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateProvince(input) {
    const addressLine1 = document.getElementById('addressLine1').value.trim();
    const value = input.value.trim();
    const errorElement = document.getElementById('provinceError');
    
    if (addressLine1 === '') {
        clearError(input, errorElement);
        return true; // Not required if address not filled
    }
    
    if (value === '') {
        showError(input, errorElement, 'Provinsi wajib diisi jika alamat diisi.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateCity(input) {
    const addressLine1 = document.getElementById('addressLine1').value.trim();
    const value = input.value.trim();
    const errorElement = document.getElementById('cityError');
    
    if (addressLine1 === '') {
        clearError(input, errorElement);
        return true;
    }
    
    if (value === '') {
        showError(input, errorElement, 'Kota wajib diisi jika alamat diisi.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateSubdistrict(input) {
    const addressLine1 = document.getElementById('addressLine1').value.trim();
    const value = input.value.trim();
    const errorElement = document.getElementById('subdistrictError');
    
    if (addressLine1 === '') {
        clearError(input, errorElement);
        return true;
    }
    
    if (value === '') {
        showError(input, errorElement, 'Kecamatan wajib diisi jika alamat diisi.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validatePostalCode(input) {
    const addressLine1 = document.getElementById('addressLine1').value.trim();
    const value = input.value.trim();
    const errorElement = document.getElementById('postalCodeError');
    
    if (addressLine1 === '') {
        clearError(input, errorElement);
        return true;
    }
    
    if (value === '') {
        showError(input, errorElement, 'Kode pos wajib diisi jika alamat diisi.');
        return false;
    }
    
    if (!/^\d{5}$/.test(value)) {
        showError(input, errorElement, 'Kode pos harus 5 digit.');
        return false;
    }
    
    clearError(input, errorElement);
    return true;
}

function validateForm() {
    const validations = [
        validateFullName(document.getElementById('fullName')),
        validateUsername(document.getElementById('username')),
        validateEmail(document.getElementById('email')),
        validatePhoneNumber(document.getElementById('phoneNumber')),
        validatePassword(document.getElementById('password')),
        validateConfirmPassword(document.getElementById('confirmPassword')),
        validateDateOfBirth(document.getElementById('dateOfBirth')),
        validateGender(document.getElementById('idGender')),
        validateAddressLine1(document.getElementById('addressLine1')),
        validateProvince(document.getElementById('province')),
        validateCity(document.getElementById('city')),
        validateSubdistrict(document.getElementById('subdistrict')),
        validatePostalCode(document.getElementById('postalCode'))
    ];
    
    return validations.every(v => v === true);
}

function updateSubmitButton() {
    const registerBtn = document.getElementById('registerBtn');
    // Button enabled/disabled handled by form validation
}

function showError(input, errorElement, message) {
    input.classList.add('error', 'field-invalid');
    input.classList.remove('field-valid');
    errorElement.textContent = message;
}

function clearError(input, errorElement) {
    input.classList.remove('error', 'field-invalid');
    input.classList.add('field-valid');
    errorElement.textContent = '';
}

function clearErrors() {
    document.querySelectorAll('.error-message').forEach(el => el.textContent = '');
    document.querySelectorAll('.form-control').forEach(el => {
        el.classList.remove('error', 'field-valid', 'field-invalid');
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

async function submitRegister() {
    const registerBtn = document.getElementById('registerBtn');
    registerBtn.disabled = true;
    registerBtn.textContent = 'Memproses...';

    const formData = {
        fullName: document.getElementById('fullName').value.trim(),
        username: document.getElementById('username').value.trim(),
        email: document.getElementById('email').value.trim(),
        phoneNumber: document.getElementById('phoneNumber').value.trim() || null,
        password: document.getElementById('password').value,
        confirmPassword: document.getElementById('confirmPassword').value,
        dateOfBirth: document.getElementById('dateOfBirth').value,
        idGender: (() => {
            const genderValue = document.getElementById('idGender').value;
            return genderValue && genderValue.trim() !== '' ? genderValue : null;
        })(),
        addressLine1: document.getElementById('addressLine1').value.trim() || null,
        province: document.getElementById('province').value.trim() || null,
        city: document.getElementById('city').value.trim() || null,
        subdistrict: document.getElementById('subdistrict').value.trim() || null,
        postalCode: document.getElementById('postalCode').value.trim() || null
    };

    try {
        // Use full API URL from configuration or fallback
        const apiBaseUrl = window.API_BASE_URL || 'http://localhost:5244/api/v1';
        const response = await fetch(`${apiBaseUrl}/auth/register`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(formData)
        });

        let result;
        try {
            result = await response.json();
        } catch (jsonError) {
            console.error('Failed to parse JSON response:', jsonError);
            showMessage('errorMessage', 'Server mengembalikan respons yang tidak valid. Pastikan API berjalan.');
            registerBtn.disabled = false;
            registerBtn.textContent = 'Daftar';
            return;
        }

        if (response.ok && result.success) {
            // Store token (registration doesn't use remember-me, use sessionStorage)
             if (result.data && result.data.token) {
                const expirationDate = result.data.expiresAt ? new Date(result.data.expiresAt) : null;
                if (typeof TokenManager !== 'undefined') {
                    TokenManager.setToken(result.data.token, expirationDate, false);
                } else {
                    sessionStorage.setItem('authToken', result.data.token);
                }
            }
            
            showMessage('successMessage', 'Registrasi berhasil! Mengalihkan...');
            
            setTimeout(() => {
                window.location.href = '/';
            }, 1500);
        } else {
            if (result.errors && result.errors.length > 0) {
                result.errors.forEach(error => {
                    showMessage('errorMessage', error);
                });
            } else {
                showMessage('errorMessage', result.message || 'Terjadi kesalahan saat registrasi.');
            }
            registerBtn.disabled = false;
            registerBtn.textContent = 'Daftar';
        }
    } catch (error) {
        console.error('Register error:', error);
        let errorMsg = 'Terjadi kesalahan saat menghubungi server.';
        
        // More specific error messages
        if (error.message) {
            if (error.message.includes('Failed to fetch') || error.message.includes('NetworkError')) {
                errorMsg = 'Tidak dapat terhubung ke server. Pastikan API berjalan di http://localhost:5244 dan CORS sudah dikonfigurasi.';
            } else if (error.message.includes('CORS')) {
                errorMsg = 'Error CORS. Pastikan API mengizinkan origin WebClient (port 5188).';
            }
        }
        
        console.error('Full error details:', {
            message: error.message,
            stack: error.stack,
            name: error.name
        });
        
        showMessage('errorMessage', errorMsg);
        registerBtn.disabled = false;
        registerBtn.textContent = 'Daftar';
    }
}

// Password toggle
function togglePassword(fieldId) {
    const input = document.getElementById(fieldId);
    const button = input.parentElement.querySelector('.toggle-password');
    
    if (input.type === 'password') {
        input.type = 'text';
        button.textContent = '🙈';
    } else {
        input.type = 'password';
        button.textContent = '👁️';
    }
}

