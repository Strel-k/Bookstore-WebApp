// Cart page specific functionality

function initCartPage() {
    loadCartItems();
}

function loadCartItems() {
    const cartItems = CartManager.getCartItems();
    const cartContainer = document.getElementById('cartItems');
    const emptyCart = document.getElementById('emptyCart');
    const orderSummary = document.getElementById('orderSummary');
    
    if (cartItems.length === 0) {
        cartContainer.innerHTML = '';
        emptyCart.style.display = 'block';
        orderSummary.style.display = 'none';
        return;
    }
    
    emptyCart.style.display = 'none';
    orderSummary.style.display = 'block';
    
    cartContainer.innerHTML = cartItems.map(item => `
        <div class="card mb-3 cart-item">
            <div class="card-body">
                <div class="row align-items-center">
                    <div class="col-md-2">
                        <img src="${item.book.cover}" class="img-fluid rounded" alt="${item.book.title}">
                    </div>
                    <div class="col-md-4">
                        <h5 class="card-title">${item.book.title}</h5>
                        <p class="card-text text-muted">by ${item.book.author}</p>
                        <span class="badge bg-secondary">${item.book.category}</span>
                    </div>
                    <div class="col-md-2">
                        <label class="form-label">Quantity</label>
                        <div class="input-group">
                            <button onclick="updateQuantity(${item.bookId}, ${item.quantity - 1})" 
                                    class="btn btn-outline-secondary btn-sm" ${item.quantity <= 1 ? 'disabled' : ''}>
                                <i class="fas fa-minus"></i>
                            </button>
                            <input type="number" class="form-control text-center" value="${item.quantity}" 
                                   onchange="updateQuantity(${item.bookId}, this.value)" min="1" max="10">
                            <button onclick="updateQuantity(${item.bookId}, ${item.quantity + 1})" 
                                    class="btn btn-outline-secondary btn-sm">
                                <i class="fas fa-plus"></i>
                            </button>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <p class="mb-0">$${item.book.price.toFixed(2)} each</p>
                        <strong>$${(item.book.price * item.quantity).toFixed(2)}</strong>
                    </div>
                    <div class="col-md-2">
                        <button onclick="removeFromCart(${item.bookId})" class="btn btn-danger btn-sm">
                            <i class="fas fa-trash"></i> Remove
                        </button>
                        <button onclick="moveToWishlist(${item.bookId})" class="btn btn-outline-primary btn-sm mt-1">
                            <i class="fas fa-heart"></i> Move to Wishlist
                        </button>
                    </div>
                </div>
            </div>
        </div>
    `).join('');
    
    updateOrderSummary();
}

function updateQuantity(bookId, newQuantity) {
    const quantity = parseInt(newQuantity);
    if (quantity < 1) {
        removeFromCart(bookId);
        return;
    }
    
    if (quantity > 10) {
        CartManager.showNotification('Maximum quantity is 10', 'warning');
        return;
    }
    
    CartManager.updateQuantity(bookId, quantity);
    loadCartItems();
    CartManager.updateCartBadge();
}

function removeFromCart(bookId) {
    if (confirm('Are you sure you want to remove this item from your cart?')) {
        CartManager.removeFromCart(bookId);
        loadCartItems();
        CartManager.updateCartBadge();
        CartManager.showNotification('Item removed from cart', 'info');
    }
}

function moveToWishlist(bookId) {
    WishlistManager.addToWishlist(bookId);
    CartManager.removeFromCart(bookId);
    loadCartItems();
    CartManager.updateCartBadge();
    CartManager.showNotification('Item moved to wishlist', 'success');
}

function updateOrderSummary() {
    const subtotal = CartManager.getCartTotal();
    const shipping = subtotal > 50 ? 0 : 5.99;
    const tax = subtotal * 0.08; // 8% tax
    const total = subtotal + shipping + tax;
    
    document.getElementById('subtotal').textContent = `$${subtotal.toFixed(2)}`;
    document.getElementById('shipping').textContent = shipping === 0 ? 'FREE' : `$${shipping.toFixed(2)}`;
    document.getElementById('tax').textContent = `$${tax.toFixed(2)}`;
    document.getElementById('total').textContent = `$${total.toFixed(2)}`;
}

function applyCoupon() {
    const couponCode = document.getElementById('couponCode').value.toUpperCase();
    const validCoupons = {
        'WELCOME10': 0.10,
        'SAVE5': 5.00,
        'BOOKWORM': 0.15
    };
    
    if (validCoupons[couponCode]) {
        const discount = validCoupons[couponCode];
        if (discount < 1) {
            CartManager.showNotification(`Coupon applied! ${(discount * 100)}% discount`, 'success');
        } else {
            CartManager.showNotification(`Coupon applied! $${discount} discount`, 'success');
        }
        // In a real app, you'd apply the discount to the total
        updateOrderSummary();
    } else {
        CartManager.showNotification('Invalid coupon code', 'error');
    }
}

function proceedToCheckout() {
    const cartItems = CartManager.getCartItems();
    if (cartItems.length === 0) {
        CartManager.showNotification('Your cart is empty!', 'warning');
        return;
    }
    
    // Simulate checkout process
    CartManager.showNotification('Redirecting to checkout...', 'info');
    
    setTimeout(() => {
        // Clear cart after successful "checkout"
        StorageManager.saveCart([]);
        CartManager.updateCartBadge();
        CartManager.showNotification('Order placed successfully! Thank you for your purchase.', 'success');
        
        // Redirect to a success page or reload
        setTimeout(() => {
            window.location.href = 'index.html';
        }, 2000);
    }, 1500);
}