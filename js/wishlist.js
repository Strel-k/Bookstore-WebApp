// Wishlist page functionality

function initWishlistPage() {
    loadWishlistItems();
}

function loadWishlistItems() {
    const wishlistItems = WishlistManager.getWishlistItems();
    const container = document.getElementById('wishlistItems');
    const emptyWishlist = document.getElementById('emptyWishlist');
    
    if (wishlistItems.length === 0) {
        container.innerHTML = '';
        emptyWishlist.style.display = 'block';
        return;
    }
    
    emptyWishlist.style.display = 'none';
    
    container.innerHTML = wishlistItems.map(book => `
        <div class="card mb-3">
            <div class="card-body">
                <div class="row align-items-center">
                    <div class="col-md-2">
                        <img src="${book.cover}" class="img-fluid rounded book-card" alt="${book.title}" onclick="viewBook(${book.id})">
                    </div>
                    <div class="col-md-6">
                        <h5 class="card-title">${book.title}</h5>
                        <p class="card-text text-muted">by ${book.author}</p>
                        <p class="card-text">${book.description}</p>
                        <div class="mt-2">
                            <span class="badge bg-secondary">${book.category}</span>
                            <span class="text-warning">
                                ${generateStars(book.rating)}
                            </span>
                            <small class="text-muted">(${book.rating})</small>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <h5 class="text-primary">$${book.price.toFixed(2)}</h5>
                    </div>
                    <div class="col-md-2">
                        <div class="d-grid gap-2">
                            <button onclick="addToCartFromWishlist(${book.id})" class="btn btn-success">
                                <i class="fas fa-cart-plus"></i> Add to Cart
                            </button>
                            <button onclick="removeFromWishlist(${book.id})" class="btn btn-outline-danger">
                                <i class="fas fa-trash"></i> Remove
                            </button>
                            <button onclick="viewBook(${book.id})" class="btn btn-outline-primary">
                                <i class="fas fa-eye"></i> View Details
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    `).join('');
}

function addToCartFromWishlist(bookId) {
    CartManager.addToCart(bookId);
    // Optionally remove from wishlist after adding to cart
    // WishlistManager.removeFromWishlist(bookId);
    // loadWishlistItems();
}

function removeFromWishlist(bookId) {
    if (confirm('Are you sure you want to remove this book from your wishlist?')) {
        WishlistManager.removeFromWishlist(bookId);
        loadWishlistItems();
        CartManager.showNotification('Book removed from wishlist', 'info');
    }
}

function generateStars(rating) {
    const fullStars = Math.floor(rating);
    const hasHalfStar = rating % 1 !== 0;
    let stars = '';
    
    for (let i = 0; i < fullStars; i++) {
        stars += '<i class="fas fa-star"></i>';
    }
    
    if (hasHalfStar) {
        stars += '<i class="fas fa-star-half-alt"></i>';
    }
    
    const emptyStars = 5 - Math.ceil(rating);
    for (let i = 0; i < emptyStars; i++) {
        stars += '<i class="far fa-star"></i>';
    }
    
    return stars;
}