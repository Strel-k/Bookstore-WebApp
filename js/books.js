// Books page specific functionality

function initBooksPage() {
    loadAllBooks();
    setupEventListeners();
}

function setupEventListeners() {
    // Search input
    document.getElementById('searchInput').addEventListener('input', debounce(applyFilters, 300));
    
    // Filter changes
    document.getElementById('categoryFilter').addEventListener('change', applyFilters);
    document.getElementById('minPrice').addEventListener('input', debounce(applyFilters, 300));
    document.getElementById('maxPrice').addEventListener('input', debounce(applyFilters, 300));
}

function loadAllBooks() {
    const books = BookManager.getAllBooks();
    displayBooks(books);
}

function applyFilters() {
    const searchQuery = document.getElementById('searchInput').value;
    const category = document.getElementById('categoryFilter').value;
    const minPrice = parseFloat(document.getElementById('minPrice').value) || 0;
    const maxPrice = parseFloat(document.getElementById('maxPrice').value) || Infinity;
    
    let filteredBooks = BookManager.getAllBooks();
    
    // Apply search filter
    if (searchQuery) {
        filteredBooks = BookManager.searchBooks(searchQuery);
    }
    
    // Apply category and price filters
    filteredBooks = filteredBooks.filter(book => {
        const categoryMatch = !category || book.category === category;
        const priceMatch = book.price >= minPrice && book.price <= maxPrice;
        return categoryMatch && priceMatch;
    });
    
    displayBooks(filteredBooks);
}

function displayBooks(books) {
    const container = document.getElementById('booksContainer');
    const noResults = document.getElementById('noResults');
    
    if (books.length === 0) {
        container.innerHTML = '';
        noResults.style.display = 'block';
        return;
    }
    
    noResults.style.display = 'none';
    
    container.innerHTML = books.map(book => `
        <div class="col-md-6 col-lg-4">
            <div class="card h-100 book-card" onclick="viewBook(${book.id})">
                <img src="${book.cover}" class="card-img-top book-cover" alt="${book.title}">
                <div class="card-body">
                    <h5 class="card-title">${book.title}</h5>
                    <p class="card-text text-muted">by ${book.author}</p>
                    <p class="card-text">${book.description}</p>
                    <div class="d-flex justify-content-between align-items-center">
                        <span class="h5 text-primary mb-0">$${book.price.toFixed(2)}</span>
                        <div class="btn-group">
                            <button onclick="event.stopPropagation(); WishlistManager.addToWishlist(${book.id})" 
                                    class="btn btn-outline-danger btn-sm" title="Add to Wishlist">
                                <i class="fas fa-heart"></i>
                            </button>
                            <button onclick="event.stopPropagation(); CartManager.addToCart(${book.id})" 
                                    class="btn btn-success btn-sm" title="Add to Cart">
                                <i class="fas fa-cart-plus"></i>
                            </button>
                        </div>
                    </div>
                    <div class="mt-2">
                        <span class="badge bg-secondary">${book.category}</span>
                        <span class="text-warning">
                            ${generateStars(book.rating)}
                        </span>
                        <small class="text-muted">(${book.rating})</small>
                    </div>
                </div>
            </div>
        </div>
    `).join('');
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

// Debounce function to limit API calls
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