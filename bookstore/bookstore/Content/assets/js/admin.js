// ========================================
// ADMIN PANEL JAVASCRIPT
// ========================================

$(document).ready(function() {
    // Sidebar Toggle
    $('#sidebarToggle').on('click', function() {
        $('#adminSidebar').toggleClass('collapsed');
        
        // Save state to localStorage
        const isCollapsed = $('#adminSidebar').hasClass('collapsed');
        localStorage.setItem('adminSidebarCollapsed', isCollapsed);
    });
    
    // Restore sidebar state from localStorage
    const savedState = localStorage.getItem('adminSidebarCollapsed');
    if (savedState === 'true') {
        $('#adminSidebar').addClass('collapsed');
    }
    
    // Mobile Sidebar Toggle
    if ($(window).width() <= 992) {
        $('#sidebarToggle').on('click', function() {
            $('#adminSidebar').toggleClass('active');
        });
        
        // Close sidebar when clicking outside
        $(document).on('click', function(e) {
            if (!$(e.target).closest('#adminSidebar, #sidebarToggle').length) {
                $('#adminSidebar').removeClass('active');
            }
        });
    }
    
    // Set active nav link based on current URL
    const currentPath = window.location.pathname;
    $('.admin-nav-link').each(function() {
        const linkPath = $(this).attr('href');
        if (currentPath.includes(linkPath) && linkPath !== '/') {
            $(this).addClass('active');
        }
    });
    
    // Handle logout
    $('.admin-logout-btn').on('click', function(e) {
        if (!confirm('Bạn có chắc chắn muốn đăng xuất?')) {
            e.preventDefault();
        }
    });
    
    // Format currency
    function formatCurrency(amount) {
        return new Intl.NumberFormat('vi-VN', {
            style: 'currency',
            currency: 'VND'
        }).format(amount);
    }
    
    // Format date
    function formatDate(dateString) {
        const date = new Date(dateString);
        return date.toLocaleDateString('vi-VN', {
            year: 'numeric',
            month: '2-digit',
            day: '2-digit'
        });
    }
    
    // Format datetime
    function formatDateTime(dateString) {
        const date = new Date(dateString);
        return date.toLocaleString('vi-VN', {
            year: 'numeric',
            month: '2-digit',
            day: '2-digit',
            hour: '2-digit',
            minute: '2-digit'
        });
    }
    
    // AJAX helper function
    function ajaxCall(url, method, data, successCallback, errorCallback) {
        $.ajax({
            url: url,
            method: method,
            data: data,
            success: function(response) {
                if (successCallback) successCallback(response);
            },
            error: function(xhr, status, error) {
                console.error('AJAX Error:', error);
                if (errorCallback) errorCallback(xhr, status, error);
            }
        });
    }
    
    // Show toast notification
    function showToast(message, type = 'info', duration = 3000) {
        // Remove any existing toasts first
        $('.admin-toast-notification').remove();
        
        const toastClass = `admin-alert-${type}`;
        const iconClass = type === 'success' ? 'bi-check-circle-fill' : 
                         type === 'danger' ? 'bi-x-circle-fill' : 
                         type === 'warning' ? 'bi-exclamation-triangle-fill' : 
                         type === 'admin' ? 'bi-shield-check' :
                         'bi-info-circle-fill';
        
        const toast = $('<div class="admin-toast-notification admin-alert ' + toastClass + '">')
            .html('<i class="bi ' + iconClass + ' me-2"></i>' + message);
        
        // Position toast at top-center of screen
        toast.css({
            'position': 'fixed',
            'top': '20px',
            'left': '50%',
            'transform': 'translateX(-50%)',
            'z-index': '9999',
            'min-width': '320px',
            'max-width': '500px',
            'text-align': 'center',
            'border-radius': '12px',
            'box-shadow': '0 4px 12px rgba(0,0,0,0.15)',
            'animation': 'slideInDown 0.3s ease-out',
            'display': 'flex',
            'align-items': 'center',
            'justify-content': 'center',
            'gap': '0.5rem',
            'backdrop-filter': 'blur(10px)'
        });
        
        $('body').append(toast);
        
        // Auto-hide after duration
        setTimeout(function() {
            toast.css('animation', 'slideOutUp 0.3s ease-in');
            setTimeout(function() {
                toast.remove();
            }, 300);
        }, duration);
        
        // Add click to close functionality
        toast.on('click', function() {
            toast.css('animation', 'slideOutUp 0.3s ease-in');
            setTimeout(function() {
                toast.remove();
            }, 300);
        });
    }
    
    // Make functions global
    window.adminToast = showToast;
    window.adminFormatCurrency = formatCurrency;
    window.adminFormatDate = formatDate;
    window.adminFormatDateTime = formatDateTime;
    window.adminAjax = ajaxCall;
    
    // Handle responsive behavior
    $(window).on('resize', function() {
        if ($(window).width() > 992) {
            $('#adminSidebar').removeClass('active');
        }
    });
    
    // Auto-hide alerts after 5 seconds
    setTimeout(function() {
        $('.admin-alert').fadeOut(300, function() {
            $(this).remove();
        });
    }, 5000);
    
    // DISABLED: Custom validation is handled in individual admin pages
    // $('form.needs-validation[data-admin-form="true"]').on('submit', function(e) {
    //     // Custom validation is handled in Create.cshtml and Edit.cshtml
    // });
    
    // Remove invalid class on input
    $('input, select, textarea').on('input change', function() {
        $(this).removeClass('is-invalid');
    });
    
    // Handle delete confirmations
    $('.btn-delete, .admin-btn-danger').on('click', function(e) {
        if (!confirm('Bạn có chắc chắn muốn xóa?')) {
            e.preventDefault();
            return false;
        }
    });
    
    // Handle table row clicks
    $('.admin-table tbody tr').on('click', function() {
        const link = $(this).find('a[href]').first();
        if (link.length && link.attr('href') !== '#') {
            window.location.href = link.attr('href');
        }
    });
    
    // DISABLED: Loading state is handled in individual admin pages
    // $('form.needs-validation[data-admin-form="true"]').on('submit', function() {
    //     // Loading state is handled in Create.cshtml and Edit.cshtml
    // });
    
    console.log('✅ Admin Panel initialized successfully!');
});

