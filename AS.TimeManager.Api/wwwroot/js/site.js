// Site-wide JavaScript for AS Time Manager

// TimeManager JavaScript utilities
window.TimeManager = {
    // User localization settings (will be loaded from server)
    localization: {
        locale: 'en-US',
        currency: 'USD',
        currencySymbol: '$',
        timeZone: 'UTC',
        dateFormat: 'MM/dd/yyyy',
        timeFormat: 'HH:mm'
    },

    // Initialize localization settings
    initLocalization: async function() {
        try {
            const response = await fetch('/api/localization/settings');
            if (response.ok) {
                this.localization = await response.json();
                console.log('Loaded user localization settings:', this.localization);
            }
        } catch (error) {
            console.warn('Failed to load localization settings, using defaults:', error);
        }
    },

    // Duration formatting utilities
    formatDuration: function(durationInMinutes) {
        if (durationInMinutes < 0) return "0h";
        
        const hours = durationInMinutes / 60.0;
        
        if (hours >= 1) {
            return hours.toFixed(1) + "h";
        } else if (durationInMinutes >= 1) {
            return Math.round(durationInMinutes) + "m";
        } else {
            return "0m";
        }
    },

    formatHours: function(durationInMinutes) {
        const hours = Math.max(0, durationInMinutes / 60.0);
        return hours.toFixed(1) + "h";
    },

    formatCurrency: function(amount) {
        try {
            // Use Intl.NumberFormat for proper currency formatting
            const formatter = new Intl.NumberFormat(this.localization.locale, {
                style: 'currency',
                currency: this.localization.currency,
                minimumFractionDigits: 2,
                maximumFractionDigits: 2
            });
            return formatter.format(amount);
        } catch (error) {
            // Fallback to simple formatting
            console.warn('Currency formatting failed, using fallback:', error);
            return this.localization.currencySymbol + amount.toFixed(2);
        }
    },

    formatDate: function(date, includeTime = false) {
        try {
            const d = new Date(date);
            const options = {
                timeZone: this.localization.timeZone
            };

            if (includeTime) {
                // For date-time formatting, use locale-specific format
                return new Intl.DateTimeFormat(this.localization.locale, {
                    ...options,
                    year: 'numeric',
                    month: '2-digit',
                    day: '2-digit',
                    hour: '2-digit',
                    minute: '2-digit'
                }).format(d);
            } else {
                // For date-only formatting
                return new Intl.DateTimeFormat(this.localization.locale, {
                    ...options,
                    year: 'numeric',
                    month: '2-digit',
                    day: '2-digit'
                }).format(d);
            }
        } catch (error) {
            console.warn('Date formatting failed, using fallback:', error);
            return new Date(date).toLocaleDateString();
        }
    },

    calculateDuration: function(startTime, endTime) {
        const start = new Date(startTime);
        const end = endTime ? new Date(endTime) : new Date();
        return Math.max(0, (end - start) / (1000 * 60)); // Convert to minutes
    },

    calculateEarnings: function(durationInMinutes, hourlyRate) {
        if (!hourlyRate || hourlyRate <= 0) return 0;
        return (durationInMinutes / 60.0) * hourlyRate;
    },

    // Live timer update functionality
    startLiveTimers: function() {
        const timerElements = document.querySelectorAll('.active-timer-duration');
        
        timerElements.forEach(element => {
            const startTime = element.dataset.startTime;
            if (startTime) {
                // Update immediately
                this.updateTimerElement(element, startTime);
                
                // Update every second
                setInterval(() => {
                    this.updateTimerElement(element, startTime);
                }, 1000);
            }
        });
    },

    updateTimerElement: function(element, startTime) {
        const duration = this.calculateDuration(startTime);
        element.textContent = this.formatHours(duration);
        
        // Update earnings if hourly rate is available
        const earningsElement = element.parentElement.querySelector('[data-earnings-rate]');
        if (earningsElement) {
            const hourlyRate = parseFloat(earningsElement.dataset.earningsRate);
            const earnings = this.calculateEarnings(duration, hourlyRate);
            earningsElement.textContent = this.formatCurrency(earnings) + ' so far';
        }
    },

    // Toast notifications
    showToast: function(message, type = 'info') {
        // Remove existing toasts
        const existingToasts = document.querySelectorAll('.toast-notification');
        existingToasts.forEach(toast => toast.remove());

        // Create toast element
        const toast = document.createElement('div');
        toast.className = `toast-notification alert alert-${type} alert-dismissible fade show position-fixed`;
        toast.style.cssText = 'top: 20px; right: 20px; z-index: 9999; min-width: 300px;';
        toast.innerHTML = `
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        `;

        document.body.appendChild(toast);

        // Auto-remove after 5 seconds
        setTimeout(() => {
            if (toast.parentNode) {
                toast.remove();
            }
        }, 5000);
    },

    // Loading states
    showLoading: function(button) {
        if (!button) return;
        
        button.disabled = true;
        const originalText = button.innerHTML;
        button.dataset.originalText = originalText;
        button.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Loading...';
    },

    hideLoading: function(button) {
        if (!button) return;
        
        button.disabled = false;
        const originalText = button.dataset.originalText;
        if (originalText) {
            button.innerHTML = originalText;
        }
    },

    // Confirmation dialogs
    confirm: function(message, callback) {
        if (window.confirm(message)) {
            callback();
        }
    },

    // Initialize all functionality
    init: async function() {
        console.log('TimeManager initialized');
        
        // Load user localization settings first
        await this.initLocalization();
        
        // Initialize localized date pickers
        this.initDatePickers();
        
        this.startLiveTimers();
        
        // Auto-format duration displays on page load
        document.querySelectorAll('[data-duration]').forEach(element => {
            const duration = parseFloat(element.dataset.duration);
            if (!isNaN(duration)) {
                element.textContent = this.formatDuration(duration);
            }
        });

        // Auto-format hour displays on page load
        document.querySelectorAll('[data-hours]').forEach(element => {
            const duration = parseFloat(element.dataset.hours);
            if (!isNaN(duration)) {
                element.textContent = this.formatHours(duration);
            }
        });

        // Auto-format currency displays on page load
        document.querySelectorAll('[data-currency]').forEach(element => {
            const amount = parseFloat(element.dataset.currency);
            if (!isNaN(amount)) {
                element.textContent = this.formatCurrency(amount);
            }
        });

        // Auto-format date displays on page load
        document.querySelectorAll('[data-date]').forEach(element => {
            const date = element.dataset.date;
            const includeTime = element.dataset.includeTime === 'true';
            if (date) {
                element.textContent = this.formatDate(date, includeTime);
            }
        });
    },

    // Initialize date pickers with user localization
    initDatePickers: function() {
        // Configure all date inputs to respect user's locale
        const dateInputs = document.querySelectorAll('input[type="date"], input[type="datetime-local"]');
        
        dateInputs.forEach(input => {
            // Add data attributes for reference
            input.setAttribute('data-user-locale', this.localization.locale);
            input.setAttribute('data-user-format', this.localization.dateFormat);
            
            // Create a helper span to show formatted date
            if (!input.nextElementSibling || !input.nextElementSibling.classList.contains('date-format-helper')) {
                const helper = document.createElement('small');
                helper.className = 'date-format-helper text-muted form-text';
                helper.textContent = `Format: ${this.localization.dateFormat}`;
                input.parentNode.insertBefore(helper, input.nextSibling);
            }
            
            // Add change event listener
            input.addEventListener('change', (e) => {
                this.onDateInputChange(e.target);
            });
            
            // Initialize with current value
            if (input.value) {
                this.onDateInputChange(input);
            }
        });
        
        // Handle datetime-local inputs specifically
        const datetimeInputs = document.querySelectorAll('input[type="datetime-local"]');
        datetimeInputs.forEach(input => {
            const helper = input.nextElementSibling;
            if (helper && helper.classList.contains('date-format-helper')) {
                helper.textContent = `Format: ${this.localization.dateFormat} ${this.localization.timeFormat}`;
            }
        });
    },

    // Handle date input changes
    onDateInputChange: function(input) {
        if (!input.value) return;
        
        try {
            const date = new Date(input.value);
            if (isNaN(date.getTime())) return;
            
            // Show formatted preview in console for debugging
            const isDateTime = input.type === 'datetime-local';
            const formattedDate = this.formatDate(date, isDateTime);
            console.log(`Date selected: ${formattedDate}`);
            
            // You could add visual feedback here if needed
            // For example, temporarily highlight the input or show a tooltip
            
        } catch (error) {
            console.warn('Error formatting date:', error);
        }
    },

    // Convert date format from user preference to browser format
    convertDateFormat: function(userFormat) {
        // This is a simplified conversion - in a real app you might want more comprehensive mapping
        const formatMap = {
            'MM/dd/yyyy': 'MM/DD/YYYY',
            'dd/MM/yyyy': 'DD/MM/YYYY',
            'yyyy-MM-dd': 'YYYY-MM-DD',
            'dd.MM.yyyy': 'DD.MM.YYYY',
            'MMM dd, yyyy': 'MMM DD, YYYY'
        };
        
        return formatMap[userFormat] || userFormat;
    },

    // Set date picker default values using user's timezone
    setDatePickerDefaults: function() {
        // This function can be called to set intelligent defaults for date pickers
        // based on user's timezone and current date
        const now = new Date();
        
        // Convert to user's timezone
        try {
            const userTimezone = this.localization.timeZone;
            const formatter = new Intl.DateTimeFormat('en-CA', { // ISO format
                timeZone: userTimezone,
                year: 'numeric',
                month: '2-digit',
                day: '2-digit'
            });
            
            const parts = formatter.formatToParts(now);
            const year = parts.find(p => p.type === 'year').value;
            const month = parts.find(p => p.type === 'month').value;
            const day = parts.find(p => p.type === 'day').value;
            
            const todayInUserTZ = `${year}-${month}-${day}`;
            
            // Set default values for date inputs that don't have values
            document.querySelectorAll('input[type="date"]:not([value])').forEach(input => {
                if (!input.value && input.dataset.defaultToToday !== 'false') {
                    input.value = todayInUserTZ;
                }
            });
            
        } catch (error) {
            console.warn('Error setting date picker defaults:', error);
        }
    }
};

// Initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    TimeManager.init();
});

// Update live timers when page becomes visible (useful for browser tab switching)
document.addEventListener('visibilitychange', function() {
    if (!document.hidden) {
        TimeManager.startLiveTimers();
    }
});

// Auto-refresh active timers every minute
document.addEventListener('DOMContentLoaded', function() {
    const activeTimerDisplays = document.querySelectorAll('.active-timer-duration');
    
    if (activeTimerDisplays.length > 0) {
        setInterval(function() {
            activeTimerDisplays.forEach(function(display) {
                const startTime = new Date(display.dataset.startTime);
                const now = new Date();
                const diffMinutes = Math.floor((now - startTime) / (1000 * 60));
                display.textContent = TimeManager.formatDuration(diffMinutes);
            });
        }, 60000); // Update every minute
    }
});

// Handle form submissions with loading states
document.addEventListener('submit', function(e) {
    const form = e.target;
    const submitBtn = form.querySelector('button[type="submit"]');
    
    if (submitBtn) {
        TimeManager.showLoading(submitBtn);
        
        // Hide loading state after 5 seconds as fallback
        setTimeout(function() {
            TimeManager.hideLoading(submitBtn);
        }, 5000);
    }
});

// Global error handler for fetch requests
window.addEventListener('unhandledrejection', function(e) {
    console.error('Unhandled promise rejection:', e.reason);
    TimeManager.showToast('An error occurred. Please try again.', 'danger');
});

// Keyboard shortcuts
document.addEventListener('keydown', function(e) {
    // Ctrl/Cmd + Alt + T = Start/Stop timer
    if ((e.ctrlKey || e.metaKey) && e.altKey && e.key === 't') {
        e.preventDefault();
        const startBtn = document.querySelector('[data-action="start-timer"]');
        const stopBtn = document.querySelector('[data-action="stop-timer"]');
        
        if (startBtn && !startBtn.disabled) {
            startBtn.click();
        } else if (stopBtn && !stopBtn.disabled) {
            stopBtn.click();
        }
    }
});

// Refresh localization settings when they are updated
window.addEventListener('localizationUpdated', function() {
    TimeManager.initLocalization().then(() => {
        // Re-format all currency and date elements
        document.querySelectorAll('[data-currency]').forEach(element => {
            const amount = parseFloat(element.dataset.currency);
            if (!isNaN(amount)) {
                element.textContent = TimeManager.formatCurrency(amount);
            }
        });

        document.querySelectorAll('[data-date]').forEach(element => {
            const date = element.dataset.date;
            const includeTime = element.dataset.includeTime === 'true';
            if (date) {
                element.textContent = TimeManager.formatDate(date, includeTime);
            }
        });
    });
});