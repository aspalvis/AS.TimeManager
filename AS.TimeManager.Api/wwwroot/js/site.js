// Site-wide JavaScript for AS Time Manager

// TimeManager JavaScript utilities
window.TimeManager = {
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
        return "$" + amount.toFixed(2);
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
    init: function() {
        console.log('TimeManager initialized');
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