/* ========================================
   BOOKSTORE - MAIN JAVASCRIPT
   Consolidated JS for all pages
   ======================================== */

// ========================================
// LAYOUT INTEGRATION (FROM _Layout.cshtml)
// ========================================

// Cart functionality initialization
console.log('Cart system initialized via main.js');

// Handle unhandled promise rejections (like onboarding.js errors)
window.addEventListener('unhandledrejection', function (event) {
    // Suppress Chrome extension errors
    if (event.reason && typeof event.reason === 'string' && event.reason.includes('chrome-extension://')) {
        event.preventDefault();
        return;
    }

    // Suppress undefined errors
    if (event.reason === undefined) {
        event.preventDefault();
        return;
    }

    // Log other errors for debugging
    console.warn('Unhandled promise rejection:', event.reason);
});

// ========================================
// MAIN DOM CONTENT LOADED LISTENER
// ========================================
document.addEventListener('DOMContentLoaded', function() {
    console.log('🚀 DOM Content Loaded - Initializing all functionality...');
    
    // 1. Initialize Bootstrap dropdowns
    try {
        var dropdownElementList = [].slice.call(document.querySelectorAll('.dropdown-toggle'));
        var dropdownList = dropdownElementList.map(function (dropdownToggleEl) {
            return new bootstrap.Dropdown(dropdownToggleEl);
        });
    } catch (error) {
        console.warn('Bootstrap dropdown initialization failed:', error);
    }
    
    // 2. Cart page initialization
    if (window.location.pathname.includes('/Cart') || window.location.pathname.includes('/cart')) {
        document.body.classList.add('cart-page');
        console.log('Cart page styling applied');
        initializeCartPage();
    }
    
    // 3. Home page carousel initialization
    if (window.location.pathname === '/' || window.location.pathname.includes('/Home')) {
        console.log('🏠 Home page detected, initializing carousel...');
        setTimeout(function() {
            initializeCarousel();
            // Also run button color fixes for Home page
            forceFixButtonColors();
            setTimeout(forceFixButtonColors, 100);
            setTimeout(forceFixButtonColors, 500);
            setTimeout(forceFixButtonColors, 1000);
        }, 100);
    }
    
    // 4. Initialize cart badge
    updateCartBadge();
    console.log('🚀 Initial cart badge update completed');
    
    // 5. Initialize order filter tabs
    initializeOrderFilterTabs();
    
    // 6. Setup all event listeners
    setupEventListeners();
    
    // 6. Initialize tooltips
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
    
    // 7. Initialize popovers
    const popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    popoverTriggerList.map(function (popoverTriggerEl) {
        return new bootstrap.Popover(popoverTriggerEl);
    });
    
    console.log('🚀 All initialization completed');
    
    // 8. Fallback: Setup event listeners again after a delay
    setTimeout(() => {
        console.log('🔄 Fallback: Re-checking for add-to-cart buttons...');
        const fallbackButtons = document.querySelectorAll('.add-to-cart');
        console.log('🔄 Fallback found buttons:', fallbackButtons.length);
        
        if (fallbackButtons.length > 0 && !eventListenersSetup) {
            console.log('🔄 Setting up fallback event listeners...');
            setupEventListeners();
        } else if (fallbackButtons.length > 0) {
            console.log('🔄 Manually setting up add-to-cart listeners...');
            fallbackButtons.forEach(button => {
                button.addEventListener('click', function(e) {
                    e.preventDefault();
                    e.stopPropagation();
                    
                    const productId = this.dataset.id;
                    const productName = this.dataset.title;
                    const productPrice = parseFloat(this.dataset.price);
                    const productImage = this.dataset.image || '/Content/assets/img/placeholder.png';
                    
                    console.log('🔄 Manual add to cart triggered:', {productId, productName, productPrice});
                    addToCart(productId, productName, productPrice, productImage);
                });
            });
        } else {
            console.log('🔄 No add-to-cart buttons found, setting up delegation...');
            // Use event delegation for dynamically loaded buttons
            document.addEventListener('click', function(e) {
                if (e.target.classList.contains('add-to-cart') || e.target.closest('.add-to-cart') ||
                    e.target.classList.contains('add-to-cart-btn') || e.target.closest('.add-to-cart-btn')) {
                    e.preventDefault();
                    e.stopPropagation();
                    
                    const button = e.target.classList.contains('add-to-cart') ? e.target : 
                                 e.target.closest('.add-to-cart') ||
                                 e.target.classList.contains('add-to-cart-btn') ? e.target : 
                                 e.target.closest('.add-to-cart-btn');
                    
                    const productId = button.dataset.id || button.getAttribute('data-product-id');
                    const productName = button.dataset.title;
                    const productPrice = parseFloat(button.dataset.price);
                    const productImage = button.dataset.image || '/Content/assets/img/placeholder.png';
                    
                    console.log('🎯 Delegated add to cart triggered:', {productId, productName, productPrice});
                    addToCart(productId, productName, productPrice, productImage);
                }
            });
        }
    }, 1000);
});

// ========================================
// CART PAGE INTEGRATION (FROM Cart/Index.cshtml)
// ========================================

// ========================================
// CART PAGE FUNCTIONALITY (FROM Cart/Index.cshtml)
// ========================================
function initializeCartPage() {
    console.log('🛒 Initializing cart page functionality');
    
    updateCartSummary();
    
    // Quantity change handlers
    document.querySelectorAll('.btn-quantity').forEach(function(btn) {
        btn.addEventListener('click', function() {
            var action = this.getAttribute('data-action');
            var input = this.parentElement.querySelector('.quantity-input');
            var currentValue = parseInt(input.value);
            var newValue = action === 'increase' ? currentValue + 1 : Math.max(0, currentValue - 1);
            
            input.value = newValue;
            
            // If quantity becomes 0, remove the item
            if (newValue === 0) {
                var cartItem = this.closest('.cart-item');
                var cartId = cartItem.getAttribute('data-cart-id');
                
                if (confirm('Bạn có chắc muốn xóa sản phẩm này khỏi giỏ hàng?')) {
                    removeCartItem(cartItem, cartId);
                } else {
                    // Restore quantity to 1 if user cancels
                    input.value = 1;
                    updateCartItem(cartItem);
                }
            } else {
                updateCartItem(this.closest('.cart-item'));
            }
        });
    });
    
    // Quantity input change
    document.querySelectorAll('.quantity-input').forEach(function(input) {
        input.addEventListener('change', function() {
            var value = parseInt(this.value);
            if (value < 0) {
                this.value = 0;
            } else if (value > 99) {
                this.value = 99;
            }
            
            var cartItem = this.closest('.cart-item');
            if (value === 0) {
                var cartId = cartItem.getAttribute('data-cart-id');
                if (confirm('Bạn có chắc muốn xóa sản phẩm này khỏi giỏ hàng?')) {
                    removeCartItem(cartItem, cartId);
                } else {
                    this.value = 1;
                    updateCartItem(cartItem);
                }
            } else {
                updateCartItem(cartItem);
            }
        });
    });
    
    // Remove item
    document.querySelectorAll('.btn-remove').forEach(function(btn) {
        btn.addEventListener('click', function() {
            if (confirm('Bạn có chắc muốn xóa sản phẩm này khỏi giỏ hàng?')) {
                var cartItem = this.closest('.cart-item');
                var cartId = cartItem.getAttribute('data-cart-id');
                removeCartItem(cartItem, cartId);
            }
        });
    });
}

// Function to remove cart item
function removeCartItem(cartItem, cartId) {
    fetch('/Cart/Remove', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded',
        },
        body: 'cartId=' + cartId
    })
    .then(response => response.text())
    .then(responseText => {
        try {
            const response = JSON.parse(responseText);
            if (response.success) {
                cartItem.style.opacity = '0';
                setTimeout(function() {
                    cartItem.remove();
                    updateCartSummary();
                    
                    // Check if cart is empty
                    if (document.querySelectorAll('.cart-item').length === 0) {
                        location.reload();
                    }
                }, 300);
            } else {
                alert('Có lỗi xảy ra: ' + (response.message || 'Không xác định'));
            }
        } catch (error) {
            console.error('Error parsing response:', error);
            alert('Có lỗi xảy ra khi xử lý phản hồi');
        }
    })
    .catch(error => {
        console.error('Error removing item:', error);
        alert('Có lỗi xảy ra khi kết nối server');
    });
}

function updateCartItem(cartItem) {
    var cartId = cartItem.getAttribute('data-cart-id');
    var quantity = parseInt(cartItem.querySelector('.quantity-input').value);
    var unitPriceText = cartItem.querySelector('.unit-price').textContent;
    var unitPrice = parseFloat(unitPriceText.replace(/[^\d]/g, ''));
    
    // Update total price for this item
    var totalPriceElement = cartItem.querySelector('.total-price');
    totalPriceElement.textContent = (unitPrice * quantity).toLocaleString() + '₫';
    
    // Update in database
    fetch('/Cart/Update', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded',
        },
        body: 'cartId=' + cartId + '&quantity=' + quantity
    })
    .then(response => response.text())
    .then(responseText => {
        try {
            const response = JSON.parse(responseText);
            if (response.success) {
                updateCartSummary();
            } else {
                alert('Có lỗi xảy ra: ' + (response.message || 'Không xác định'));
            }
        } catch (error) {
            console.error('Error parsing response:', error);
            alert('Có lỗi xảy ra khi xử lý phản hồi');
        }
    })
    .catch(error => {
        console.error('Error updating item:', error);
        alert('Có lỗi xảy ra khi kết nối server');
    });
}

function updateCartSummary() {
    var subtotal = 0;
    document.querySelectorAll('.cart-item').forEach(function(item) {
        var totalPriceText = item.querySelector('.total-price').textContent;
        var totalPrice = parseFloat(totalPriceText.replace(/[^\d]/g, ''));
        subtotal += totalPrice;
    });
    
    const subtotalElement = document.getElementById('subtotal');
    const totalElement = document.getElementById('total');
    
    if (subtotalElement) {
        subtotalElement.textContent = subtotal.toLocaleString() + '₫';
    }
    if (totalElement) {
        totalElement.textContent = subtotal.toLocaleString() + '₫';
    }
}

// ========================================
// HOME PAGE INTEGRATION (FROM Home/Index.cshtml)
// ========================================

// ========================================
// CAROUSEL FUNCTIONALITY
// ========================================

// Carousel variables
let currentIndex = 0;
const itemsPerPage = 4;

function scrollCarousel(direction) {
    console.log('🔄 scrollCarousel called with direction:', direction);
    
    const carousel = document.getElementById('productsCarousel');
    if (!carousel) {
        console.error('❌ Carousel element not found');
        return;
    }
    
    const totalItems = carousel.children.length;
    console.log('🔄 Carousel scroll - Total items:', totalItems);
    console.log('🔄 Carousel scroll - Items per page:', itemsPerPage);
    
    // Calculate how many pages we have
    const totalPages = Math.ceil(totalItems / itemsPerPage);
    const maxIndex = totalPages - 1;
    
    console.log('🔄 Carousel scroll - Total pages:', totalPages);
    console.log('🔄 Carousel scroll - Max index:', maxIndex);
    console.log('🔄 Carousel scroll - Current index:', currentIndex);
    
    if (direction === 'next') {
        currentIndex = Math.min(currentIndex + 1, maxIndex);
    } else {
        currentIndex = Math.max(currentIndex - 1, 0);
    }
    
    console.log('🔄 Carousel scroll - New index:', currentIndex);
    
    // Calculate scroll position - scroll by the width of itemsPerPage items
    const itemWidth = carousel.children[0].offsetWidth;
    const gap = 16; // 16px gap between items
    const scrollAmount = currentIndex * itemsPerPage * (itemWidth + gap);
    
    console.log('🔄 Carousel scroll - Item width:', itemWidth);
    console.log('🔄 Carousel scroll - Scroll amount:', scrollAmount);
    
    carousel.scrollTo({
        left: scrollAmount,
        behavior: 'smooth'
    });
    
    // Update button states
    updateButtonStates();
}

// Initialize carousel on Home page
function initializeCarousel() {
    console.log('🏠 Initializing carousel on Home page');
    
    const prevBtn = document.querySelector('.prev-btn');
    const nextBtn = document.querySelector('.next-btn');
    
    if (prevBtn) {
        prevBtn.onclick = function() {
            console.log('🔄 Prev button clicked');
            scrollCarousel('prev');
        };
    }
    
    if (nextBtn) {
        nextBtn.onclick = function() {
            console.log('🔄 Next button clicked');
            scrollCarousel('next');
        };
    }
    
    // Update button states on load
    updateButtonStates();
    
    console.log('✅ Carousel initialized successfully!');
}

function updateButtonStates() {
    console.log('🔘 updateButtonStates called');
    
    const carousel = document.getElementById('productsCarousel');
    if (!carousel) {
        console.log('🔘 No carousel found, skipping button state update');
        return;
    }
    
    const totalItems = carousel.children.length;
    const totalPages = Math.ceil(totalItems / itemsPerPage);
    const maxIndex = totalPages - 1;
    
    console.log('🔘 Button states - Total items:', totalItems);
    console.log('🔘 Button states - Total pages:', totalPages);
    console.log('🔘 Button states - Max index:', maxIndex);
    console.log('🔘 Button states - Current index:', currentIndex);
    
    const prevBtn = document.querySelector('.prev-btn');
    const nextBtn = document.querySelector('.next-btn');
    
    console.log('🔘 Found prev button:', !!prevBtn);
    console.log('🔘 Found next button:', !!nextBtn);
    
    if (prevBtn) {
        const isDisabled = currentIndex === 0;
        prevBtn.style.opacity = isDisabled ? '0.5' : '1';
        prevBtn.disabled = isDisabled;
        console.log('🔘 Prev button - Disabled:', isDisabled);
    }
    
    if (nextBtn) {
        const isDisabled = currentIndex === maxIndex;
        nextBtn.style.opacity = isDisabled ? '0.5' : '1';
        nextBtn.disabled = isDisabled;
        console.log('🔘 Next button - Disabled:', isDisabled);
    }
}

// Force fix button colors with JavaScript
function forceFixButtonColors() {
    const detailButtons = document.querySelectorAll('.btn-detail-carousel');
    const cartButtons = document.querySelectorAll('.add-to-cart-carousel');
    
    console.log('🔧 Force fixing button colors...');
    console.log('🔧 Found detail buttons:', detailButtons.length);
    console.log('🔧 Found cart buttons:', cartButtons.length);
    
    detailButtons.forEach((btn, index) => {
        console.log(`🔧 Fixing detail button ${index + 1}:`, btn);
        btn.style.setProperty('color', '#d4af37', 'important');
        btn.style.setProperty('background-color', '#2c2c54', 'important');
        btn.style.setProperty('border', '2px solid #d4af37', 'important');
        btn.style.setProperty('font-weight', '900', 'important');
        btn.style.setProperty('text-shadow', '0 1px 3px rgba(0,0,0,0.5)', 'important');
        btn.style.setProperty('text-decoration', 'none', 'important');
        btn.style.setProperty('display', 'flex', 'important');
        btn.style.setProperty('align-items', 'center', 'important');
        btn.style.setProperty('justify-content', 'center', 'important');
        
        // Force remove any conflicting styles
        btn.style.removeProperty('background');
        btn.style.removeProperty('background-image');
        btn.style.removeProperty('background-gradient');
    });
    
    cartButtons.forEach((btn, index) => {
        console.log(`🔧 Fixing cart button ${index + 1}:`, btn);
        btn.style.setProperty('color', '#1a1a2e', 'important');
        btn.style.setProperty('background-color', '#d4af37', 'important');
        btn.style.setProperty('border', '2px solid #d4af37', 'important');
        btn.style.setProperty('font-weight', '900', 'important');
        btn.style.setProperty('text-shadow', '0 1px 3px rgba(0,0,0,0.3)', 'important');
        btn.style.setProperty('display', 'flex', 'important');
        btn.style.setProperty('align-items', 'center', 'important');
        btn.style.setProperty('justify-content', 'center', 'important');
        
        // Force remove any conflicting styles
        btn.style.removeProperty('background');
        btn.style.removeProperty('background-image');
        btn.style.removeProperty('background-gradient');
    });
    
    console.log('🔧 Button color fix completed');
}

// Home page functionality moved to main DOMContentLoaded listener

// Make functions globally available
window.scrollCarousel = scrollCarousel;
window.updateButtonStates = updateButtonStates;
window.initializeCarousel = initializeCarousel;
window.forceFixButtonColors = forceFixButtonColors;

// ========================================
// GLOBAL VARIABLES
// ========================================
let cart = JSON.parse(localStorage.getItem('cart')) || [];
console.log('🛒 Cart initialized:', cart);
console.log('🛒 Cart length:', cart.length);
let cartModal = null;
let isLoading = false;
let eventListenersSetup = false;

// ========================================
// UTILITY FUNCTIONS
// ========================================
function showLoading() {
    if (!isLoading) {
        isLoading = true;
        const overlay = document.createElement('div');
        overlay.className = 'loading-overlay';
        overlay.innerHTML = '<div class="spinner-border" role="status"><span class="visually-hidden">Loading...</span></div>';
        document.body.appendChild(overlay);
    }
}

function hideLoading() {
    if (isLoading) {
        isLoading = false;
        const overlay = document.querySelector('.loading-overlay');
        if (overlay) {
            overlay.remove();
        }
    }
}

function showAlert(message, type = 'info') {
    const alertDiv = document.createElement('div');
    alertDiv.className = `alert alert-${type} alert-dismissible fade show`;
    alertDiv.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    
    const container = document.querySelector('.container') || document.body;
    container.insertBefore(alertDiv, container.firstChild);
    
    // Auto remove after 5 seconds
    setTimeout(() => {
        if (alertDiv.parentNode) {
            alertDiv.remove();
        }
    }, 5000);
}

function showCartNotification(message, productName) {
    console.log('showCartNotification called with:', message, productName);
    
    // Remove any existing cart notifications
    const existingNotifications = document.querySelectorAll('.cart-notification');
    existingNotifications.forEach(notification => notification.remove());
    console.log('Removed existing notifications:', existingNotifications.length);
    
    // Find cart icon position
    const cartIcon = document.querySelector('.cart-icon') || document.getElementById('cartIconBtn');
    console.log('Cart icon found for notification:', cartIcon);
    
    if (!cartIcon) {
        console.error('Cart icon not found for notification!');
        // Fallback to regular alert
        showAlert(message, 'success');
        return;
    }
    
    const cartRect = cartIcon.getBoundingClientRect();
    console.log('Cart icon position:', cartRect);
    
    // Check if cart icon is visible and has valid position
    if (cartRect.width === 0 || cartRect.height === 0 || cartRect.top < 0) {
        console.warn('Cart icon not visible or invalid position, using fallback');
        // Fallback to top-right corner
        const notification = document.createElement('div');
        notification.className = 'cart-notification';
        notification.innerHTML = `
            <div class="cart-notification-content">
                <i class="bi bi-check-circle-fill me-2"></i>
                <div class="cart-notification-text">
                    <div class="cart-notification-title">Thành công!</div>
                    <div class="cart-notification-message">${message}</div>
                </div>
                <i class="bi bi-cart-fill cart-notification-icon"></i>
            </div>
        `;
        
        // Position at top-right
        notification.style.position = 'fixed';
        notification.style.top = '20px';
        notification.style.right = '20px';
        notification.style.zIndex = '99999';
        notification.style.background = 'linear-gradient(135deg, #28a745, #20c997)';
        notification.style.color = 'white';
        notification.style.padding = '12px 16px';
        notification.style.borderRadius = '12px';
        notification.style.boxShadow = '0 8px 25px rgba(40, 167, 69, 0.3)';
        notification.style.transform = 'translateY(-10px) scale(0.9)';
        notification.style.opacity = '0';
        notification.style.transition = 'all 0.3s cubic-bezier(0.68, -0.55, 0.265, 1.55)';
        notification.style.maxWidth = '300px';
        notification.style.minWidth = '250px';
        notification.style.fontFamily = "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif";
        
        document.body.appendChild(notification);
        
        // Animate in
        setTimeout(() => {
            notification.style.transform = 'translateY(0) scale(1)';
            notification.style.opacity = '1';
        }, 50);
        
        // Animate out and remove
        setTimeout(() => {
            notification.style.transform = 'translateY(-10px) scale(0.9)';
            notification.style.opacity = '0';
            setTimeout(() => {
                if (notification.parentNode) {
                    notification.remove();
                }
            }, 300);
        }, 3000);
        
        return;
    }
    
    // Create notification element
    const notification = document.createElement('div');
    notification.className = 'cart-notification';
    notification.innerHTML = `
        <div class="cart-notification-content">
            <i class="bi bi-check-circle-fill me-2"></i>
            <div class="cart-notification-text">
                <div class="cart-notification-title">Thành công!</div>
                <div class="cart-notification-message">${message}</div>
            </div>
            <i class="bi bi-cart-fill cart-notification-icon"></i>
        </div>
    `;
    
    // Calculate position - ensure it's always visible
    const topPos = Math.max(10, (cartRect?.bottom || 0) + 10); // At least 10px from top
    const leftPos = Math.min(window.innerWidth - 320, Math.max(10, (cartRect?.right || 0) - 300)); // 320px = notification width + margin
    
    console.log('Cart rect:', cartRect);
    console.log('Calculated position - top:', topPos, 'left:', leftPos);
    console.log('Window dimensions:', window.innerWidth, window.innerHeight);
    
    // Position notification with safe bounds
    notification.style.position = 'fixed';
    notification.style.top = topPos + 'px';
    notification.style.left = leftPos + 'px';
    notification.style.zIndex = '99999';
    notification.style.background = 'linear-gradient(135deg, #28a745, #20c997)';
    notification.style.color = 'white';
    notification.style.padding = '12px 16px';
    notification.style.borderRadius = '12px';
    notification.style.boxShadow = '0 8px 25px rgba(40, 167, 69, 0.3)';
    notification.style.transform = 'translateY(-10px) scale(0.9)';
    notification.style.opacity = '0';
    notification.style.transition = 'all 0.3s cubic-bezier(0.68, -0.55, 0.265, 1.55)';
    notification.style.maxWidth = '300px';
    notification.style.minWidth = '250px';
    notification.style.backdropFilter = 'blur(10px)';
    notification.style.border = '1px solid rgba(255, 255, 255, 0.2)';
    notification.style.fontFamily = "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif";
    notification.style.pointerEvents = 'none';
    
    console.log('Notification element created:', notification);
    
    document.body.appendChild(notification);
    console.log('Notification appended to body');
    
    // Debug: Check if element is in DOM
    const inDOM = document.body.contains(notification);
    console.log('Notification in DOM:', inDOM);
    
    // Animate in
    setTimeout(() => {
        console.log('Animating notification in...');
        notification.style.transform = 'translateY(0) scale(1)';
        notification.style.opacity = '1';
    }, 50);
    
    // Animate out and remove
    setTimeout(() => {
        console.log('Animating notification out...');
        notification.style.transform = 'translateY(-10px) scale(0.9)';
        notification.style.opacity = '0';
        setTimeout(() => {
            if (notification.parentNode) {
                notification.remove();
                console.log('Notification removed');
            }
        }, 300);
    }, 3000);
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', {
        style: 'currency',
        currency: 'VND'
    }).format(amount);
}

function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

function cleanupModalBackdrop() {
    // Remove any stuck modal backdrops
    const backdrops = document.querySelectorAll('.modal-backdrop');
    backdrops.forEach(backdrop => backdrop.remove());
    
    // Remove modal-open class from body
    document.body.classList.remove('modal-open');
    
    // Reset body styles
    document.body.style.overflow = '';
    document.body.style.paddingRight = '';
    document.body.removeAttribute('style');
}

// ========================================
// CART FUNCTIONS
// ========================================
let addToCartTimeout = null;

function addToCart(productId, productName, productPrice, productImage = '/Content/assets/img/placeholder.png') {
    console.log('🛒 addToCart called with:', {productId, productName, productPrice, productImage});
    
    // Clear any existing timeout to prevent duplicate calls
    if (addToCartTimeout) {
        clearTimeout(addToCartTimeout);
    }
    
    addToCartTimeout = setTimeout(() => {
        console.log('🛒 Processing addToCart after timeout');
        // Ensure productId is string for consistency
        const productIdStr = String(productId);
        console.log('🛒 Looking for existing item with ID:', productIdStr);
        const existingItem = cart.find(item => item.id === productIdStr);
        
        if (existingItem) {
            console.log('🛒 Found existing item, updating quantity');
            existingItem.quantity += 1;
        } else {
            console.log('🛒 Adding new item to cart');
            cart.push({
                id: productIdStr,
                name: productName,
                price: productPrice,
                image: productImage,
                quantity: 1
            });
        }
        
        saveCart();
        updateCartBadge();
        
        // Debug: Log after adding to cart
        console.log('Added to cart. New cart contents:', cart);
        console.log('LocalStorage cart:', localStorage.getItem('cart'));
        
        // Show cart notification instead of regular alert
        showCartNotification(`Đã thêm "${productName}" vào giỏ hàng!`, productName);
        
        addToCartTimeout = null;
    }, 100);
}

function removeFromCart(productId) {
    console.log('removeFromCart called:', productId, typeof productId);
    console.log('Cart before removal:', cart);
    // Convert productId to string to match cart item ids
    const productIdStr = String(productId);
    cart = cart.filter(item => item.id !== productIdStr);
    console.log('Cart after removal:', cart);
    saveCart();
    updateCartBadge();
    if (cartModal) {
        renderCartModal();
    }
}

function updateCartQuantity(productId, quantity) {
    console.log('updateCartQuantity called:', productId, quantity, typeof productId);
    // Convert productId to string to match cart item ids
    const productIdStr = String(productId);
    const item = cart.find(item => item.id === productIdStr);
    console.log('Looking for item with id:', productIdStr);
    console.log('Cart items ids:', cart.map(item => item.id));
    
    if (item) {
        console.log('Found item:', item);
        if (quantity <= 0) {
            console.log('Quantity <= 0, removing item');
            removeFromCart(productId);
        } else {
            console.log('Updating quantity from', item.quantity, 'to', quantity);
            item.quantity = quantity;
            saveCart();
            updateCartBadge();
            if (cartModal) {
                renderCartModal();
            }
        }
    } else {
        console.log('Item not found in cart:', productIdStr);
        console.log('Available cart items:', cart);
    }
}

function saveCart() {
    console.log('💾 Saving cart to localStorage:', cart);
    localStorage.setItem('cart', JSON.stringify(cart));
    console.log('💾 Cart saved. LocalStorage value:', localStorage.getItem('cart'));
}

function getCartTotal() {
    return cart.reduce((total, item) => total + (item.price * item.quantity), 0);
}

function getCartCount() {
    return cart.reduce((count, item) => count + item.quantity, 0);
}

function clearCart() {
    console.log('🧹 Clearing cart completely');
    cart = [];
    localStorage.removeItem('cart');
    updateCartBadge(0);
    console.log('🧹 Cart cleared');
}

// Force clear cart badge on page load if on order details page
if (window.location.pathname.includes('/Order/Details')) {
    console.log('🧹 On order details page - force clearing cart');
    setTimeout(function() {
        clearCart();
    }, 200);
}

function updateCartBadge(forceCount = null) {
    console.log('🏷️ Updating cart badge');
    const badge = document.querySelector('.cart-badge');
    console.log('🏷️ Badge element found:', badge);
    if (badge) {
        const count = forceCount !== null ? forceCount : getCartCount();
        console.log('🏷️ Cart count:', count);
        badge.textContent = count;
        if (count > 0) {
            badge.style.display = 'inline';
            badge.style.visibility = 'visible';
            badge.style.opacity = '1';
        } else {
            badge.style.display = 'none';
            badge.style.visibility = 'hidden';
            badge.style.opacity = '0';
        }
        console.log('🏷️ Badge updated. Text:', badge.textContent, 'Display:', badge.style.display, 'Visibility:', badge.style.visibility, 'Opacity:', badge.style.opacity);
    } else {
        console.error('🏷️ Cart badge element not found!');
        // Try alternative selectors
        const altBadge = document.getElementById('cartBadge') || document.querySelector('[class*="badge"]');
        console.log('🏷️ Alternative badge found:', altBadge);
        
        // Retry after delay
        setTimeout(() => {
            const retryBadge = document.querySelector('.cart-badge');
            if (retryBadge) {
                console.log('🏷️ Retry successful, updating badge');
                const count = getCartCount();
                retryBadge.textContent = count;
                retryBadge.style.display = count > 0 ? 'inline' : 'none';
            }
        }, 500);
    }
}

// ========================================
// CART MODAL FUNCTIONS
// ========================================
function openCartModal() {
    console.log('🛒 openCartModal called');
    
    if (!cartModal) {
        console.log('🛒 Creating cart modal...');
        createCartModal();
    }
    
    // Reload cart from localStorage before showing
    console.log('🛒 Reloading cart from localStorage...');
    cart = JSON.parse(localStorage.getItem('cart')) || [];
    console.log('🛒 Cart reloaded:', cart);
    console.log('🛒 Cart length after reload:', cart.length);
    
    // Debug: Log cart contents
    console.log('🛒 Opening cart modal. Cart contents:', cart);
    console.log('🛒 Cart length:', cart.length);
    
    cartModal.show();
    renderCartModal();
}

function closeCartModal() {
    if (cartModal) {
        cartModal.hide();
        
        // Force cleanup after a short delay
        setTimeout(() => {
            // Remove any remaining backdrop
            const backdrops = document.querySelectorAll('.modal-backdrop');
            backdrops.forEach(backdrop => backdrop.remove());
            
            // Remove modal-open class from body
            document.body.classList.remove('modal-open');
            document.body.style.overflow = '';
            document.body.style.paddingRight = '';
            
            // Reset body styles
            document.body.removeAttribute('style');
        }, 150);
    }
}

function createCartModal() {
    const modalHTML = `
        <div class="modal fade" id="cartModal" tabindex="-1" data-bs-backdrop="true" data-bs-keyboard="true">
            <div class="modal-dialog modal-lg modal-dialog-scrollable">
                <div class="modal-content cart-content">
                    <div class="modal-header">
                        <h5 class="modal-title">
                            <i class="bi bi-cart3 me-2"></i>Giỏ hàng của bạn
                        </h5>
                        <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" onclick="closeCartModal()"></button>
                    </div>
                    <div class="modal-body" id="cartModalBody">
                        <!-- Cart items will be rendered here -->
                    </div>
                    <div class="modal-footer">
                        <div class="w-100">
                            <div class="d-flex justify-content-between align-items-center mb-3">
                                <h5 class="mb-0">Tổng cộng:</h5>
                                <span class="cart-total-amount" id="cartTotalAmount">0₫</span>
                            </div>
                            <button class="btn btn-warning w-100" onclick="proceedToCheckout()">
                                <i class="bi bi-credit-card me-2"></i>Thanh toán
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    `;
    
    document.body.insertAdjacentHTML('beforeend', modalHTML);
    const modalElement = document.getElementById('cartModal');
    cartModal = new bootstrap.Modal(modalElement, {
        backdrop: true,
        keyboard: true,
        focus: true
    });
    
    // Add event listeners to handle modal close properly
    modalElement.addEventListener('hidden.bs.modal', function () {
        cleanupModalBackdrop();
    });
    
    modalElement.addEventListener('hide.bs.modal', function () {
        // Ensure proper cleanup when hiding
        setTimeout(() => {
            cleanupModalBackdrop();
        }, 300);
    });
    
    // Handle backdrop click
    modalElement.addEventListener('click', function (e) {
        if (e.target === modalElement) {
            closeCartModal();
        }
    });
    
    // Handle escape key
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape' && cartModal && modalElement.classList.contains('show')) {
            closeCartModal();
        }
    });
}

function renderCartModal() {
    console.log('🎨 renderCartModal called');
    
    // Check for multiple modals
    const allModals = document.querySelectorAll('[id*="cart"], [class*="cart"]');
    console.log('🎨 All cart-related elements:', allModals);
    
    const cartModalBody = document.getElementById('cartModalBody');
    console.log('🎨 cartModalBody element:', cartModalBody);
    
    // Check if there are multiple cartModalBody elements
    const allCartModalBodies = document.querySelectorAll('#cartModalBody, [id*="cartModalBody"]');
    console.log('🎨 All cartModalBody elements:', allCartModalBodies);
    if (!cartModalBody) {
        console.error('🎨 cartModalBody not found!');
        return;
    }
    
    // Reload cart from localStorage to ensure fresh data
    cart = JSON.parse(localStorage.getItem('cart')) || [];
    console.log('🎨 Cart reloaded in render:', cart);
    
    // Debug: Log render info
    console.log('🎨 Rendering cart modal. Cart length:', cart.length);
    console.log('🎨 Cart items:', cart);
    console.log('🎨 LocalStorage cart:', localStorage.getItem('cart'));
    
    if (cart.length === 0) {
        console.log('🎨 Cart is empty, showing empty message');
        cartModalBody.innerHTML = `
            <div class="text-center py-5">
                <i class="bi bi-cart-x" style="font-size: 4rem; color: #666;"></i>
                <h5 class="mt-3 text-muted">Giỏ hàng trống</h5>
                <p class="text-muted">Hãy thêm sản phẩm vào giỏ hàng!</p>
            </div>
        `;
        const totalElement = document.getElementById('cartTotalAmount');
        if (totalElement) {
            totalElement.textContent = '0₫';
        }
        return;
    }
    
    console.log('🎨 Cart has items, rendering...');
    
    let cartHTML = '';
    console.log('🎨 Starting to build HTML for', cart.length, 'items');
    cart.forEach((item, index) => {
        console.log(`🎨 Processing item ${index + 1}:`, item);
        
        try {
            const itemPrice = formatCurrency(item.price);
            const totalPrice = formatCurrency(item.price * item.quantity);
            
            console.log(`🎨 Item ${index + 1} prices:`, {itemPrice, totalPrice});
            
            const itemHTML = `
                <div class="cart-item">
                    <div class="row align-items-center">
                        <div class="col-2">
                            <img src="${item.image || '/Content/assets/img/placeholder.png'}" alt="${item.name}" class="cart-item-image" 
                                 onerror="this.src='/Content/assets/img/placeholder.png'">
                        </div>
                        <div class="col-3">
                            <h6 class="cart-item-title">${item.name}</h6>
                            <small class="cart-item-price">Giá: ${itemPrice}</small>
                        </div>
                        <div class="col-3">
                            <div class="d-flex align-items-center justify-content-center gap-2">
                                <button class="quantity-btn" onclick="updateCartQuantity('${item.id}', ${item.quantity - 1})">−</button>
                                <input type="number" class="cart-quantity" value="${item.quantity}" min="1" 
                                       onchange="updateCartQuantity('${item.id}', parseInt(this.value))">
                                <button class="quantity-btn" onclick="updateCartQuantity('${item.id}', ${item.quantity + 1})">+</button>
                            </div>
                        </div>
                        <div class="col-3">
                            <div class="d-flex justify-content-end align-items-center gap-3">
                                <span class="fw-bold text-warning" style="font-size: 1.1rem;">${totalPrice}</span>
                                <button class="remove-btn" onclick="removeFromCart('${item.id}')" title="Xóa sản phẩm">
                                    <i class="bi bi-trash"></i>
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            `;
            
            cartHTML += itemHTML;
            console.log(`🎨 Item ${index + 1} HTML added successfully`);
            
        } catch (error) {
            console.error(`🎨 Error processing item ${index + 1}:`, error);
            console.error(`🎨 Item data:`, item);
        }
    });
    
    console.log('🎨 Generated HTML length:', cartHTML.length);
    console.log('🎨 Generated HTML preview:', cartHTML.substring(0, 200) + '...');
    console.log('🎨 Setting innerHTML to cartModalBody');
    
    // Wrap cart items in a scrollable container
    const wrappedHTML = `
        <div class="cart-items-container">
            ${cartHTML}
        </div>
    `;
    cartModalBody.innerHTML = wrappedHTML;
    
    console.log('🎨 innerHTML set successfully');
    console.log('🎨 cartModalBody children count:', cartModalBody.children.length);
    console.log('🎨 cartModalBody innerHTML preview:', cartModalBody.innerHTML.substring(0, 300));
    console.log('🎨 cartModalBody display style:', window.getComputedStyle(cartModalBody).display);
    console.log('🎨 cartModalBody visibility:', window.getComputedStyle(cartModalBody).visibility);
    
    const totalElement = document.getElementById('cartTotalAmount');
    const total = formatCurrency(getCartTotal());
    console.log('🎨 Setting total to:', total);
    if (totalElement) {
        totalElement.textContent = total;
    }
}

function proceedToCheckout() {
    console.log('💳 proceedToCheckout called');
    console.log('💳 Current cart:', cart);
    
    if (cart.length === 0) {
        showAlert('Giỏ hàng trống!', 'warning');
        return;
    }
    
    // Show loading
    showLoading();
    
    // Sync localStorage cart to database before checkout
    syncCartToDatabase()
        .then(() => {
            console.log('💳 Cart synced successfully, redirecting to checkout...');
            hideLoading();
            // Redirect to checkout page
            window.location.href = '/Order/Checkout';
        })
        .catch(error => {
            console.error('💳 Error syncing cart:', error);
            hideLoading();
            showAlert('Có lỗi xảy ra khi đồng bộ giỏ hàng. Vui lòng thử lại!', 'danger');
        });
}

// Function to sync localStorage cart to database
async function syncCartToDatabase() {
    console.log('🔄 Syncing cart to database...');
    console.log('🔄 Cart items to sync:', cart);
    
    // Clear existing cart in database first
    try {
        await fetch('/Cart/Clear', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-Requested-With': 'XMLHttpRequest'
            }
        });
        console.log('🔄 Existing cart cleared from database');
    } catch (error) {
        console.warn('🔄 Could not clear existing cart (may not exist):', error);
    }
    
    // Add each item from localStorage to database
    const syncPromises = cart.map(async (item) => {
        console.log(`🔄 Syncing item: ${item.name} (ID: ${item.id}, Qty: ${item.quantity})`);
        
        const response = await fetch('/Cart/Add', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'X-Requested-With': 'XMLHttpRequest'
            },
            body: `productId=${item.id}&quantity=${item.quantity}`
        });
        
        if (!response.ok) {
            throw new Error(`Failed to add item ${item.id} to cart`);
        }
        
        const result = await response.json();
        console.log(`🔄 Item ${item.id} sync result:`, result);
        
        if (!result.success) {
            throw new Error(result.message || `Failed to add item ${item.id}`);
        }
        
        return result;
    });
    
    // Wait for all items to be synced
    const results = await Promise.all(syncPromises);
    console.log('🔄 All items synced successfully:', results);
    
    return results;
}

// ========================================
// FORM VALIDATION
// ========================================
function validateForm(formId) {
    const form = document.getElementById(formId);
    if (!form) return false;
    
    const inputs = form.querySelectorAll('input[required], select[required], textarea[required]');
    let isValid = true;
    
    inputs.forEach(input => {
        if (!input.value.trim()) {
            input.classList.add('is-invalid');
            isValid = false;
        } else {
            input.classList.remove('is-invalid');
        }
    });
    
    return isValid;
}

function setupFormValidation() {
    // Only setup validation for forms that are NOT in admin pages
    const forms = document.querySelectorAll('.needs-validation:not([data-admin-form="true"])');
    forms.forEach(form => {
        form.addEventListener('submit', function(event) {
            if (!form.checkValidity()) {
                event.preventDefault();
                event.stopPropagation();
            }
            form.classList.add('was-validated');
        });
    });
}

// ========================================
// SEARCH AND FILTER FUNCTIONS
// ========================================
function setupSearch() {
    const searchInputs = document.querySelectorAll('.search-input');
    searchInputs.forEach(input => {
        const debouncedSearch = debounce(function() {
            performSearch(input.value, input.dataset.target);
        }, 300);
        
        input.addEventListener('input', debouncedSearch);
    });
}

function performSearch(query, target) {
    if (!query.trim()) {
        // Show all items if search is empty
        const items = document.querySelectorAll(`[data-search-target="${target}"]`);
        items.forEach(item => item.style.display = '');
        return;
    }
    
    const items = document.querySelectorAll(`[data-search-target="${target}"]`);
    items.forEach(item => {
        const text = item.textContent.toLowerCase();
        const matches = text.includes(query.toLowerCase());
        item.style.display = matches ? '' : 'none';
    });
}

function setupFilters() {
    const filterSelects = document.querySelectorAll('.filter-select');
    filterSelects.forEach(select => {
        select.addEventListener('change', function() {
            applyFilters();
        });
    });
}

function applyFilters() {
    const filters = {};
    const filterSelects = document.querySelectorAll('.filter-select');
    
    filterSelects.forEach(select => {
        if (select.value) {
            filters[select.dataset.filter] = select.value;
        }
    });
    
    // Apply filters to items
    const items = document.querySelectorAll('[data-filter-item]');
    items.forEach(item => {
        let showItem = true;
        
        Object.keys(filters).forEach(filterKey => {
            const itemValue = item.dataset[filterKey];
            if (itemValue && itemValue !== filters[filterKey]) {
                showItem = false;
            }
        });
        
        item.style.display = showItem ? '' : 'none';
    });
}

// ========================================
// PAGINATION FUNCTIONS
// ========================================
function setupPagination() {
    const paginationLinks = document.querySelectorAll('.pagination .page-link');
    paginationLinks.forEach(link => {
        link.addEventListener('click', function(e) {
            e.preventDefault();
            const page = this.dataset.page;
            if (page) {
                loadPage(page);
            }
        });
    });
}

function loadPage(page) {
    showLoading();
    
    const url = new URL(window.location);
    url.searchParams.set('page', page);
    
    fetch(url.toString())
        .then(response => response.text())
        .then(html => {
            const parser = new DOMParser();
            const doc = parser.parseFromString(html, 'text/html');
            const newContent = doc.querySelector('.content-area');
            
            if (newContent) {
                document.querySelector('.content-area').innerHTML = newContent.innerHTML;
                setupEventListeners();
            }
        })
        .catch(error => {
            console.error('Error loading page:', error);
            showAlert('Có lỗi xảy ra khi tải trang!', 'danger');
        })
        .finally(() => {
            hideLoading();
        });
}

// ========================================
// AJAX FUNCTIONS
// ========================================
function makeAjaxRequest(url, options = {}) {
    const defaultOptions = {
        method: 'GET',
        headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest'
        }
    };
    
    const finalOptions = { ...defaultOptions, ...options };
    
    return fetch(url, finalOptions)
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            return response.json();
        })
        .catch(error => {
            console.error('AJAX Error:', error);
            showAlert('Có lỗi xảy ra!', 'danger');
            throw error;
        });
}

function deleteItem(url, itemName) {
    if (!confirm(`Bạn có chắc chắn muốn xóa "${itemName}"?`)) {
        return;
    }
    
    showLoading();
    
    makeAjaxRequest(url, { method: 'DELETE' })
        .then(data => {
            showAlert(data.message || 'Xóa thành công!', 'success');
            // Reload page or remove item from DOM
            setTimeout(() => {
                window.location.reload();
            }, 1000);
        })
        .catch(error => {
            showAlert('Có lỗi xảy ra khi xóa!', 'danger');
        })
        .finally(() => {
            hideLoading();
        });
}

// ========================================
// CHART FUNCTIONS (for Statistics page)
// ========================================
function initializeCharts() {
    console.log('📊 Initializing charts...');
    
    // Revenue Chart
    const revenueCtx = document.getElementById('revenueChart');
    if (revenueCtx) {
        console.log('📊 Found revenue chart canvas');
        const revenueDataRaw = revenueCtx.dataset.chartData;
        console.log('📊 Raw revenue data:', revenueDataRaw);
        
        let revenueData = [];
        try {
            revenueData = JSON.parse(revenueDataRaw || '[]');
        } catch (e) {
            console.error('📊 Error parsing revenue data:', e);
            revenueData = [];
        }
        
        console.log('📊 Parsed revenue data:', revenueData);
        
        // Extract labels and values from the data
        const labels = revenueData.map(item => item.label || '');
        const values = revenueData.map(item => item.value || 0);
        
        console.log('📊 Chart labels:', labels);
        console.log('📊 Chart values:', values);
        
        new Chart(revenueCtx, {
            type: 'bar', // Changed to bar chart as requested
            data: {
                labels: labels,
                datasets: [{
                    label: 'Doanh thu (VNĐ)',
                    data: values,
                    backgroundColor: 'rgba(212, 175, 55, 0.8)',
                    borderColor: '#d4af37',
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        labels: {
                            color: '#b8b8b8',
                            font: {
                                size: 14
                            }
                        }
                    },
                    tooltip: {
                        backgroundColor: 'rgba(0,0,0,0.8)',
                        titleColor: '#fff',
                        bodyColor: '#fff',
                        callbacks: {
                            label: function(context) {
                                return 'Doanh thu: ' + new Intl.NumberFormat('vi-VN').format(context.parsed.y) + '₫';
                            }
                        }
                    }
                },
                scales: {
                    x: {
                        ticks: {
                            color: '#b8b8b8'
                        },
                        grid: {
                            color: '#333'
                        }
                    },
                    y: {
                        ticks: {
                            color: '#b8b8b8',
                            callback: function(value) {
                                return formatCurrency(value);
                            }
                        },
                        grid: {
                            color: '#333'
                        }
                    }
                }
            }
        });
    }
    
    // Status Chart
    const statusCtx = document.getElementById('statusChart');
    if (statusCtx) {
        console.log('📊 Found status chart canvas');
        const statusDataRaw = statusCtx.dataset.chartData;
        console.log('📊 Raw status data:', statusDataRaw);
        
        let statusData = [];
        try {
            statusData = JSON.parse(statusDataRaw || '[]');
        } catch (e) {
            console.error('📊 Error parsing status data:', e);
            statusData = [];
        }
        
        console.log('📊 Parsed status data:', statusData);
        
        // Extract labels and values from the data
        const statusLabels = statusData.map(item => item.label || '');
        const statusValues = statusData.map(item => item.value || 0);
        
        console.log('📊 Status labels:', statusLabels);
        console.log('📊 Status values:', statusValues);
        
        new Chart(statusCtx, {
            type: 'doughnut',
            data: {
                labels: statusLabels,
                datasets: [{
                    data: statusValues,
                    backgroundColor: [
                        '#ffc107', // Warning - Chờ xử lý
                        '#17a2b8', // Info - Đang xử lý  
                        '#007bff', // Primary - Đang giao
                        '#28a745', // Success - Đã giao
                        '#dc3545'  // Danger - Đã hủy
                    ],
                    borderWidth: 2,
                    borderColor: '#2d2d2d'
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: {
                            color: '#b8b8b8',
                            font: {
                                size: 12
                            }
                        }
                    },
                    tooltip: {
                        backgroundColor: 'rgba(0,0,0,0.8)',
                        titleColor: '#fff',
                        bodyColor: '#fff',
                        callbacks: {
                            label: function(context) {
                                return context.label + ': ' + context.parsed + ' đơn hàng';
                            }
                        }
                    }
                }
            }
        });
    }
}

// Function to load chart data dynamically
function loadChartData(period) {
    console.log('📊 Loading chart data for period:', period);
    
    // Update button states
    document.querySelectorAll('.time-selector .btn').forEach(btn => {
        btn.classList.remove('active');
    });
    // Note: event parameter should be passed to this function
    // For now, we'll use the existing data
    
    // For now, we'll use the existing data
    // In a real implementation, you would make an AJAX call here
    console.log('📊 Chart data loading for period:', period);
}

// ========================================
// EVENT LISTENERS SETUP
// ========================================
function setupEventListeners() {
    console.log('🎯 Setting up event listeners...');
    // Prevent multiple setups
    if (eventListenersSetup) {
        console.log('🎯 Event listeners already setup, skipping');
        return;
    }
    
    // Add to cart buttons
    const addToCartButtons = document.querySelectorAll('.add-to-cart');
    console.log('🎯 Found add-to-cart buttons:', addToCartButtons.length);
    console.log('🎯 All buttons with add-to-cart class:', addToCartButtons);
    
    // Debug: Check if buttons exist with different selectors
    const allButtons = document.querySelectorAll('button');
    console.log('🎯 Total buttons on page:', allButtons.length);
    const buttonsWithDataId = document.querySelectorAll('button[data-id]');
    console.log('🎯 Buttons with data-id:', buttonsWithDataId.length);
    
    // Also check for old class names
    const oldAddToCartButtons = document.querySelectorAll('.add-to-cart-btn');
    console.log('🎯 Found old add-to-cart-btn buttons:', oldAddToCartButtons.length);
    
    addToCartButtons.forEach(button => {
        button.addEventListener('click', function(e) {
            e.preventDefault();
            e.stopPropagation();
            
            const productId = this.dataset.id;
            const productName = this.dataset.title;
            const productPrice = parseFloat(this.dataset.price);
            const productImage = this.dataset.image || '/Content/assets/img/placeholder.png';
            
            console.log('Adding product with image:', productImage);
            
            addToCart(productId, productName, productPrice, productImage);
        });
    });
    
    // Cart icon click
    const cartIcon = document.querySelector('.cart-icon');
    const cartIconBtn = document.getElementById('cartIconBtn');
    
    console.log('Cart icon found:', cartIcon);
    console.log('Cart icon button found:', cartIconBtn);
    
    if (cartIcon) {
        cartIcon.addEventListener('click', function(e) {
            e.preventDefault();
            console.log('🖱️ Cart icon clicked!');
            console.log('🖱️ Cart before opening modal:', cart);
            console.log('🖱️ LocalStorage before opening:', localStorage.getItem('cart'));
            openCartModal();
        });
    }
    
    if (cartIconBtn) {
        cartIconBtn.addEventListener('click', function(e) {
            e.preventDefault();
            console.log('🖱️ Cart icon button clicked!');
            console.log('🖱️ Cart before opening modal:', cart);
            console.log('🖱️ LocalStorage before opening:', localStorage.getItem('cart'));
            openCartModal();
        });
    }
    
    // Delete buttons
    document.querySelectorAll('.delete-btn').forEach(button => {
        button.addEventListener('click', function() {
            const url = this.dataset.url;
            const itemName = this.dataset.name;
            deleteItem(url, itemName);
        });
    });
    
    // Form submissions
    setupFormValidation();
    
    // Search and filters
    setupSearch();
    setupFilters();
    
    // Pagination
    setupPagination();
    
    // Charts
    initializeCharts();
    
    // Mark as setup complete
    eventListenersSetup = true;
    console.log('🎯 Event listeners setup completed!');
}

// ========================================
// EXPORT FUNCTIONS FOR GLOBAL USE
// ========================================
window.Bookstore = {
    addToCart,
    removeFromCart,
    updateCartQuantity,
    openCartModal,
    closeCartModal,
    showAlert,
    showCartNotification,
    formatCurrency,
    deleteItem,
    makeAjaxRequest,
    scrollCarousel,
    updateButtonStates
};

// Global functions for backward compatibility
window.openCartModal = openCartModal;
window.closeCartModal = closeCartModal;
window.addToCart = addToCart;
window.removeFromCart = removeFromCart;
window.updateCartQuantity = updateCartQuantity;
window.showCartNotification = showCartNotification;

// Debug functions
window.debugCart = function() {
    console.log('=== CART DEBUG INFO ===');
    console.log('Cart array:', cart);
    console.log('Cart length:', cart.length);
    console.log('LocalStorage cart:', localStorage.getItem('cart'));
    console.log('Parsed localStorage:', JSON.parse(localStorage.getItem('cart') || '[]'));
    console.log('Cart count:', getCartCount());
    console.log('Cart total:', getCartTotal());
    console.log('======================');
};

window.testAddToCart = function() {
    console.log('🧪 Testing add to cart...');
    addToCart('test-1', 'Test Product', 100000, '/Content/assets/img/placeholder.png');
    setTimeout(() => {
        console.log('🧪 Opening cart modal after test add...');
        openCartModal();
    }, 1000);
};

window.forceRefreshModal = function() {
    console.log('🔄 Force refreshing cart modal...');
    const cartModalBody = document.getElementById('cartModalBody');
    if (cartModalBody) {
        console.log('🔄 Current innerHTML:', cartModalBody.innerHTML);
        renderCartModal();
        console.log('🔄 After refresh innerHTML:', cartModalBody.innerHTML);
    } else {
        console.error('🔄 cartModalBody not found!');
        // Try to create modal first
        createCartModal();
        setTimeout(() => {
            const newCartModalBody = document.getElementById('cartModalBody');
            if (newCartModalBody) {
                console.log('🔄 Modal created, now rendering...');
                renderCartModal();
            }
        }, 100);
    }
};

window.setupAddToCartListeners = function() {
    console.log('🔧 Manually setting up add-to-cart listeners...');
    const buttons = document.querySelectorAll('.add-to-cart');
    console.log('🔧 Found buttons:', buttons.length);
    
    buttons.forEach((button, index) => {
        console.log(`🔧 Setting up button ${index + 1}:`, button);
        button.addEventListener('click', function(e) {
            e.preventDefault();
            e.stopPropagation();
            
            const productId = this.dataset.id;
            const productName = this.dataset.title;
            const productPrice = parseFloat(this.dataset.price);
            const productImage = this.dataset.image || '/Content/assets/img/placeholder.png';
            
            console.log('🔧 Manual button clicked:', {productId, productName, productPrice});
            addToCart(productId, productName, productPrice, productImage);
        });
    });
};

window.forceOpenCartModal = function() {
    console.log('🚀 Force opening cart modal with current data...');
    
    // Ensure modal exists
    if (!cartModal) {
        console.log('🚀 Creating cart modal...');
        createCartModal();
    }
    
    // Force reload cart from localStorage
    cart = JSON.parse(localStorage.getItem('cart')) || [];
    
    // Force recreate modal to ensure proper structure
    const existingModal = document.getElementById('cartModal');
    if (existingModal) {
        existingModal.remove();
        cartModal = null;
        createCartModal();
    }
    console.log('🚀 Loaded cart:', cart);
    
    // Show modal
    if (cartModal) {
        cartModal.show();
        renderCartModal();
    } else {
        console.error('🚀 Failed to create cart modal');
    }
};

// Debug functions
window.testNotification = function() {
    showCartNotification('Test notification!', 'Test Product');
};

window.testCartFunctions = function() {
    console.log('Testing cart functions...');
    console.log('Current cart:', cart);
    console.log('updateCartQuantity function:', typeof updateCartQuantity);
    console.log('removeFromCart function:', typeof removeFromCart);
    console.log('window.updateCartQuantity:', typeof window.updateCartQuantity);
    console.log('window.removeFromCart:', typeof window.removeFromCart);
};

window.testSyncCart = function() {
    console.log('🧪 Testing cart sync to database...');
    if (cart.length === 0) {
        console.log('🧪 Cart is empty, adding test item first...');
        addToCart('1', 'Test Product', 100000, '/Content/assets/img/placeholder.png');
        setTimeout(() => {
            console.log('🧪 Now testing sync...');
            syncCartToDatabase()
                .then(() => console.log('🧪 Sync test successful!'))
                .catch(error => console.error('🧪 Sync test failed:', error));
        }, 1000);
    } else {
        syncCartToDatabase()
            .then(() => console.log('🧪 Sync test successful!'))
            .catch(error => console.error('🧪 Sync test failed:', error));
    }
};

window.testCheckout = function() {
    console.log('🧪 Testing full checkout process...');
    if (cart.length === 0) {
        console.log('🧪 Cart is empty, adding test items...');
        addToCart('1', 'Test Product 1', 100000, '/Content/assets/img/placeholder.png');
        addToCart('2', 'Test Product 2', 200000, '/Content/assets/img/placeholder.png');
        setTimeout(() => {
            console.log('🧪 Now testing checkout...');
            proceedToCheckout();
        }, 1000);
    } else {
        proceedToCheckout();
    }
};

// ========================================
// ORDER FILTER TABS FUNCTIONALITY
// ========================================
function initializeOrderFilterTabs() {
    console.log('📋 Initializing order filter tabs...');
    
    const filterTabs = document.querySelectorAll('.filter-tab');
    const orderCards = document.querySelectorAll('.order-card-modern');
    
    if (filterTabs.length === 0) {
        console.log('📋 No filter tabs found, skipping initialization');
        return;
    }
    
    console.log('📋 Found filter tabs:', filterTabs.length);
    console.log('📋 Found order cards:', orderCards.length);
    
    // Add click event listeners to filter tabs
    filterTabs.forEach(tab => {
        tab.addEventListener('click', function() {
            const status = this.getAttribute('data-status');
            console.log('📋 Filter tab clicked:', status);
            
            // Update active tab
            filterTabs.forEach(t => t.classList.remove('active'));
            this.classList.add('active');
            
            // Filter order cards
            filterOrderCards(status);
            
            // Update statistics
            updateOrderStatistics(status);
        });
    });
    
    console.log('📋 Order filter tabs initialized successfully');
}

function filterOrderCards(status) {
    console.log('📋 Filtering order cards by status:', status);
    
    const orderCards = document.querySelectorAll('.order-card-modern');
    let visibleCount = 0;
    
    orderCards.forEach(card => {
        const statusBadge = card.querySelector('.status-badge-modern');
        if (!statusBadge) {
            console.warn('📋 No status badge found in order card');
            return;
        }
        
        const cardStatus = statusBadge.classList.contains('status-pending') ? 'pending' :
                          statusBadge.classList.contains('status-processing') ? 'processing' :
                          statusBadge.classList.contains('status-shipping') ? 'shipping' :
                          statusBadge.classList.contains('status-completed') ? 'completed' :
                          statusBadge.classList.contains('status-cancelled') ? 'cancelled' : 'unknown';
        
        console.log('📋 Card status:', cardStatus);
        
        if (status === 'all' || cardStatus === status) {
            card.style.display = 'block';
            card.style.opacity = '1';
            visibleCount++;
        } else {
            card.style.display = 'none';
            card.style.opacity = '0';
        }
    });
    
    console.log('📋 Visible order cards:', visibleCount);
    
    // Show empty state if no cards are visible
    const emptyState = document.querySelector('.empty-orders-section');
    if (emptyState) {
        if (visibleCount === 0 && status !== 'all') {
            emptyState.style.display = 'flex';
            emptyState.innerHTML = `
                <div class="empty-orders-content">
                    <div class="empty-icon-container">
                        <i class="bi bi-search empty-orders-icon"></i>
                        <div class="empty-icon-glow"></div>
                    </div>
                    <h3 class="empty-orders-title">Không có đơn hàng ${getStatusText(status)}</h3>
                    <p class="empty-orders-subtitle">Bạn chưa có đơn hàng nào với trạng thái này.</p>
                    <div class="empty-orders-actions">
                        <button class="btn-shop-now" onclick="document.querySelector('.filter-tab[data-status=\"all\"]').click()">
                            <i class="bi bi-arrow-left me-2"></i>
                            <span>Xem tất cả đơn hàng</span>
                        </button>
                    </div>
                </div>
            `;
        } else {
            emptyState.style.display = 'none';
        }
    }
}

function updateOrderStatistics(status) {
    console.log('📋 Updating order statistics for status:', status);
    
    const orderCards = document.querySelectorAll('.order-card-modern');
    let totalCount = 0;
    let completedCount = 0;
    
    orderCards.forEach(card => {
        const statusBadge = card.querySelector('.status-badge-modern');
        if (!statusBadge) return;
        
        const cardStatus = statusBadge.classList.contains('status-pending') ? 'pending' :
                          statusBadge.classList.contains('status-processing') ? 'processing' :
                          statusBadge.classList.contains('status-shipping') ? 'shipping' :
                          statusBadge.classList.contains('status-completed') ? 'completed' :
                          statusBadge.classList.contains('status-cancelled') ? 'cancelled' : 'unknown';
        
        if (status === 'all' || cardStatus === status) {
            totalCount++;
            if (cardStatus === 'completed') {
                completedCount++;
            }
        }
    });
    
    // Update statistics display
    const statNumbers = document.querySelectorAll('.stat-number');
    if (statNumbers.length >= 2) {
        statNumbers[0].textContent = totalCount;
        statNumbers[1].textContent = completedCount;
    }
    
    console.log('📋 Updated statistics - Total:', totalCount, 'Completed:', completedCount);
}

function getStatusText(status) {
    const statusMap = {
        'all': 'tất cả',
        'pending': 'chờ xác nhận',
        'processing': 'đang vận chuyển',
        'shipping': 'chờ giao hàng',
        'completed': 'hoàn thành',
        'cancelled': 'đã hủy'
    };
    return statusMap[status] || status;
}

// Make functions globally available
window.Bookstore = window.Bookstore || {};
window.Bookstore.initializeOrderFilterTabs = initializeOrderFilterTabs;
window.Bookstore.filterOrderCards = filterOrderCards;
window.Bookstore.updateOrderStatistics = updateOrderStatistics;
