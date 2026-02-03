// BookStore Static App - Main JavaScript File

// Sample data for the static version
const sampleBooks = [
    {
        id: 1,
        title: "The Great Gatsby",
        author: "F. Scott Fitzgerald",
        price: 12.99,
        cover: "https://covers.openlibrary.org/b/id/8225261-M.jpg",
        category: "Fiction",
        rating: 4.5,
        description: "A classic American novel set in the Jazz Age."
    },
    {
        id: 2,
        title: "To Kill a Mockingbird",
        author: "Harper Lee",
        price: 14.99,
        cover: "https://covers.openlibrary.org/b/id/8231674-M.jpg",
        category: "Fiction",
        rating: 4.8,
        description: "A gripping tale of racial injustice and childhood innocence."
    },
    {
        id: 3,
        title: "1984",
        author: "George Orwell",
        price: 13.99,
        cover: "https://covers.openlibrary.org/b/id/7222246-M.jpg",
        category: "Science Fiction",
        rating: 4.7,
        description: "A dystopian social science fiction novel."
    },
    {
        id: 4,
        title: "Pride and Prejudice",
        author: "Jane Austen",
        price: 11.99,
        cover: "https://covers.openlibrary.org/b/id/8225261-M.jpg",
        category: "Romance",
        rating: 4.6,
        description: "A romantic novel of manners."
    },
    {
        id: 5,
        title: "The Catcher in the Rye",
        author: "J.D. Salinger",
        price: 15.99,
        cover: "https://covers.openlibrary.org/b/id/8225261-M.jpg",
        category: "Fiction",
        rating: 4.3,
        description: "A controversial novel about teenage rebellion."
    },
    {
        id: 6,
        title: "Harry Potter and the Sorcerer's Stone",
        author: "J.K. Rowling",
        price: 16.99,
        cover: "https://covers.openlibrary.org/b/id/8225261-M.jpg",
        category: "Fantasy",
        rating: 4.9,
        description: "The first book in the magical Harry Potter series."
    }
];

// Local Storage Management
class StorageManager {
    static getCart() {
        return JSON.parse(localStorage.getItem('bookstore_cart') || '[]');
    }

    static saveCart(cart) {
        localStorage.setItem('bookstore_cart', JSON.stringify(cart));
    }

    static getWishlist() {
        return JSON.parse(localStorage.getItem('bookstore_wishlist') || '[]');
    }

    static saveWishlist(wishlist) {
        localStorage.setItem('bookstore_wishlist', JSON.stringify(wishlist));
    }

    static getSupportTickets() {
        return JSON.parse(localStorage.getItem('bookstore_tickets') || '[]');
    }

    static saveSupportTickets(tickets) {
        localStorage.setItem('bookstore_tickets', JSON.stringify(tickets));
    }

    static getCurrentUser() {
        return JSON.parse(localStorage.getItem('bookstore_user') || 'null');
    }

    static saveCurrentUser(user) {
        localStorage.setItem('bookstore_user', JSON.stringify(user));
    }
}

// Book Management
class BookManager {
    static getAllBooks() {
        return sampleBooks;
    }

    static getBookById(id) {
        return sampleBooks.find(book => book.id === parseInt(id));
    }

    static searchBooks(query) {
        return sampleBooks.filter(book => 
            book.title.toLowerCase().includes(query.toLowerCase()) ||
            book.author.toLowerCase().includes(query.toLowerCase())
        );
    }

    static filterBooks(category, minPrice, maxPrice) {
        return sampleBooks.filter(book => {
            const categoryMatch = !category || book.category === category;
            const priceMatch = (!minPrice || book.price >= minPrice) && 
                             (!maxPrice || book.price <= maxPrice);
            return categoryMatch && priceMatch;
        });
    }
}

// Cart Management
class CartManager {
    static addToCart(bookId) {
        const cart = StorageManager.getCart();
        const existingItem = cart.find(item => item.bookId === bookId);
        
        if (existingItem) {
            existingItem.quantity += 1;
        } else {
            cart.push({ bookId: bookId, quantity: 1 });
        }
        
        StorageManager.saveCart(cart);
        this.updateCartBadge();
        this.showNotification('Book added to cart!', 'success');
    }

    static removeFromCart(bookId) {
        let cart = StorageManager.getCart();
        cart = cart.filter(item => item.bookId !== bookId);
        StorageManager.saveCart(cart);
        this.updateCartBadge();
    }

    static updateQuantity(bookId, quantity) {
        const cart = StorageManager.getCart();
        const item = cart.find(item => item.bookId === bookId);
        if (item) {
            item.quantity = quantity;
            StorageManager.saveCart(cart);
        }
    }

    static getCartItems() {
        const cart = StorageManager.getCart();
        return cart.map(item => ({
            ...item,
            book: BookManager.getBookById(item.bookId)
        }));
    }

    static getCartTotal() {
        const items = this.getCartItems();
        return items.reduce((total, item) => total + (item.book.price * item.quantity), 0);
    }

    static updateCartBadge() {
        const cart = StorageManager.getCart();
        const totalItems = cart.reduce((sum, item) => sum + item.quantity, 0);
        const badge = document.querySelector('.cart-badge');
        if (badge) {
            badge.textContent = totalItems;
            badge.style.display = totalItems > 0 ? 'inline' : 'none';
        }
    }

    static showNotification(message, type = 'info') {
        // Create notification element
        const notification = document.createElement('div');
        notification.className = `alert alert-${type} alert-dismissible fade show position-fixed`;
        notification.style.cssText = 'top: 20px; right: 20px; z-index: 9999; min-width: 300px;';
        notification.innerHTML = `
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        `;
        
        document.body.appendChild(notification);
        
        // Auto remove after 3 seconds
        setTimeout(() => {
            if (notification.parentNode) {
                notification.remove();
            }
        }, 3000);
    }
}

// Wishlist Management
class WishlistManager {
    static addToWishlist(bookId) {
        const wishlist = StorageManager.getWishlist();
        if (!wishlist.includes(bookId)) {
            wishlist.push(bookId);
            StorageManager.saveWishlist(wishlist);
            CartManager.showNotification('Book added to wishlist!', 'success');
        } else {
            CartManager.showNotification('Book is already in your wishlist!', 'info');
        }
    }

    static removeFromWishlist(bookId) {
        let wishlist = StorageManager.getWishlist();
        wishlist = wishlist.filter(id => id !== bookId);
        StorageManager.saveWishlist(wishlist);
    }

    static getWishlistItems() {
        const wishlist = StorageManager.getWishlist();
        return wishlist.map(id => BookManager.getBookById(id));
    }

    static isInWishlist(bookId) {
        const wishlist = StorageManager.getWishlist();
        return wishlist.includes(bookId);
    }
}

// Support Ticket Management
class SupportManager {
    static createTicket(subject, message, priority = 'Medium') {
        const tickets = StorageManager.getSupportTickets();
        const newTicket = {
            id: Date.now(),
            subject: subject,
            message: message,
            priority: priority,
            status: 'Open',
            createdAt: new Date().toISOString(),
            response: null
        };
        
        tickets.push(newTicket);
        StorageManager.saveSupportTickets(tickets);
        return newTicket;
    }

    static getTickets() {
        return StorageManager.getSupportTickets();
    }
}

// Page-specific initialization
document.addEventListener('DOMContentLoaded', function() {
    // Update cart badge on all pages
    CartManager.updateCartBadge();
    
    // Page-specific initialization
    const currentPage = window.location.pathname.split('/').pop() || 'index.html';
    
    switch(currentPage) {
        case 'index.html':
        case '':
            initHomePage();
            break;
        case 'books.html':
            initBooksPage();
            break;
        case 'cart.html':
            initCartPage();
            break;
        case 'wishlist.html':
            initWishlistPage();
            break;
        case 'support.html':
            initSupportPage();
            break;
        case 'admin.html':
            initAdminPage();
            break;
    }
});

// Home page initialization
function initHomePage() {
    loadPopularBooks();
}

function loadPopularBooks() {
    const container = document.getElementById('popularBooks');
    if (!container) return;
    
    const popularBooks = sampleBooks.slice(0, 6);
    container.innerHTML = popularBooks.map(book => `
        <div class="col-md-4 col-lg-2">
            <div class="card h-100 border-0 shadow-sm book-card" onclick="viewBook(${book.id})">
                <img src="${book.cover}" class="card-img-top book-cover" alt="${book.title}">
                <div class="card-body p-2">
                    <h6 class="card-title small mb-1">${book.title}</h6>
                    <p class="card-text small text-muted mb-1">${book.author}</p>
                    <p class="text-primary small mb-2">$${book.price.toFixed(2)}</p>
                    <div class="d-flex gap-1">
                        <button onclick="event.stopPropagation(); WishlistManager.addToWishlist(${book.id})" class="btn btn-outline-danger btn-sm flex-fill">
                            <i class="fas fa-heart"></i>
                        </button>
                        <button onclick="event.stopPropagation(); CartManager.addToCart(${book.id})" class="btn btn-success btn-sm flex-fill">
                            <i class="fas fa-cart-plus"></i>
                        </button>
                    </div>
                </div>
            </div>
        </div>
    `).join('');
}

function viewBook(bookId) {
    window.location.href = `book-details.html?id=${bookId}`;
}

// Global functions for button clicks
window.CartManager = CartManager;
window.WishlistManager = WishlistManager;
window.viewBook = viewBook;