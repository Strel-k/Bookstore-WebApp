// Admin page functionality

function initAdminPage() {
    loadRecentOrders();
    loadPopularBooksAdmin();
    updateStats();
}

function updateStats() {
    // Simulate real-time stats
    const stats = {
        totalBooks: BookManager.getAllBooks().length,
        totalUsers: 150 + Math.floor(Math.random() * 50),
        monthlyRevenue: 2450 + Math.floor(Math.random() * 1000),
        pendingOrders: 12 + Math.floor(Math.random() * 20)
    };
    
    document.getElementById('totalBooks').textContent = stats.totalBooks;
    document.getElementById('totalUsers').textContent = stats.totalUsers;
    document.getElementById('monthlyRevenue').textContent = `$${stats.monthlyRevenue.toLocaleString()}`;
    document.getElementById('pendingOrders').textContent = stats.pendingOrders;
}

function loadRecentOrders() {
    const orders = [
        { id: 1001, customer: 'John Doe', total: 45.99, status: 'Pending' },
        { id: 1002, customer: 'Jane Smith', total: 32.50, status: 'Shipped' },
        { id: 1003, customer: 'Bob Johnson', total: 78.25, status: 'Delivered' },
        { id: 1004, customer: 'Alice Brown', total: 23.99, status: 'Pending' },
        { id: 1005, customer: 'Charlie Wilson', total: 56.75, status: 'Processing' }
    ];
    
    const container = document.getElementById('recentOrders');
    container.innerHTML = orders.map(order => `
        <div class="d-flex justify-content-between align-items-center mb-2 p-2 border rounded">
            <div>
                <strong>#${order.id}</strong> - ${order.customer}
                <br><small class="text-muted">$${order.total}</small>
            </div>
            <span class="badge ${getStatusBadge(order.status)}">${order.status}</span>
        </div>
    `).join('');
}

function loadPopularBooksAdmin() {
    const books = BookManager.getAllBooks().slice(0, 5);
    const container = document.getElementById('popularBooksAdmin');
    
    container.innerHTML = books.map(book => `
        <div class="d-flex align-items-center mb-2 p-2 border rounded">
            <img src="${book.cover}" class="me-2" style="width: 40px; height: 50px; object-fit: cover;">
            <div class="flex-grow-1">
                <strong>${book.title}</strong>
                <br><small class="text-muted">${book.author}</small>
            </div>
            <div class="text-end">
                <small>$${book.price}</small>
                <br><span class="text-warning">${book.rating}★</span>
            </div>
        </div>
    `).join('');
}

function getStatusBadge(status) {
    const badges = {
        'Pending': 'bg-warning',
        'Processing': 'bg-info',
        'Shipped': 'bg-primary',
        'Delivered': 'bg-success',
        'Cancelled': 'bg-danger'
    };
    return badges[status] || 'bg-secondary';
}

// Admin Tool Functions
function showUserManagement() {
    const modal = new bootstrap.Modal(document.getElementById('adminModal'));
    document.getElementById('modalTitle').textContent = 'User Management';
    document.getElementById('modalBody').innerHTML = `
        <div class="table-responsive">
            <table class="table table-striped">
                <thead>
                    <tr>
                        <th>User</th>
                        <th>Email</th>
                        <th>Role</th>
                        <th>Status</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>John Doe</td>
                        <td>john@example.com</td>
                        <td><span class="badge bg-primary">Customer</span></td>
                        <td><span class="badge bg-success">Active</span></td>
                        <td>
                            <button class="btn btn-sm btn-warning">Suspend</button>
                            <button class="btn btn-sm btn-info">Edit</button>
                        </td>
                    </tr>
                    <tr>
                        <td>Jane Smith</td>
                        <td>jane@example.com</td>
                        <td><span class="badge bg-success">Manager</span></td>
                        <td><span class="badge bg-success">Active</span></td>
                        <td>
                            <button class="btn btn-sm btn-warning">Suspend</button>
                            <button class="btn btn-sm btn-info">Edit</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    `;
    modal.show();
}

function showAnalytics() {
    const modal = new bootstrap.Modal(document.getElementById('adminModal'));
    document.getElementById('modalTitle').textContent = 'Analytics & Reports';
    document.getElementById('modalBody').innerHTML = `
        <div class="row mb-3">
            <div class="col-md-6">
                <div class="card bg-primary text-white">
                    <div class="card-body text-center">
                        <h3>$12,450</h3>
                        <p>Total Revenue</p>
                    </div>
                </div>
            </div>
            <div class="col-md-6">
                <div class="card bg-success text-white">
                    <div class="card-body text-center">
                        <h3>245</h3>
                        <p>Total Orders</p>
                    </div>
                </div>
            </div>
        </div>
        <div class="mb-3">
            <h6>Top Categories by Revenue</h6>
            <div class="progress mb-2">
                <div class="progress-bar" style="width: 45%">Fiction (45%)</div>
            </div>
            <div class="progress mb-2">
                <div class="progress-bar bg-success" style="width: 30%">Science Fiction (30%)</div>
            </div>
            <div class="progress mb-2">
                <div class="progress-bar bg-info" style="width: 25%">Romance (25%)</div>
            </div>
        </div>
        <button class="btn btn-success">
            <i class="fas fa-download"></i> Export Report
        </button>
    `;
    modal.show();
}

function showContentManagement() {
    const modal = new bootstrap.Modal(document.getElementById('adminModal'));
    document.getElementById('modalTitle').textContent = 'Content Management';
    document.getElementById('modalBody').innerHTML = `
        <div class="row">
            <div class="col-md-6">
                <h6>Book Management</h6>
                <div class="list-group">
                    ${BookManager.getAllBooks().slice(0, 3).map(book => `
                        <div class="list-group-item d-flex justify-content-between align-items-center">
                            <div>
                                <strong>${book.title}</strong>
                                <br><small>${book.author}</small>
                            </div>
                            <div>
                                <button class="btn btn-sm btn-primary">Edit</button>
                                <button class="btn btn-sm btn-danger">Delete</button>
                            </div>
                        </div>
                    `).join('')}
                </div>
                <button class="btn btn-success mt-2">
                    <i class="fas fa-plus"></i> Add New Book
                </button>
            </div>
            <div class="col-md-6">
                <h6>Categories</h6>
                <div class="list-group">
                    <div class="list-group-item">Fiction <span class="badge bg-primary">3 books</span></div>
                    <div class="list-group-item">Science Fiction <span class="badge bg-primary">2 books</span></div>
                    <div class="list-group-item">Romance <span class="badge bg-primary">1 book</span></div>
                </div>
                <button class="btn btn-success mt-2">
                    <i class="fas fa-plus"></i> Add Category
                </button>
            </div>
        </div>
    `;
    modal.show();
}

function showSupportTickets() {
    const tickets = SupportManager.getTickets();
    const modal = new bootstrap.Modal(document.getElementById('adminModal'));
    document.getElementById('modalTitle').textContent = 'Support Tickets';
    document.getElementById('modalBody').innerHTML = `
        <div class="mb-3">
            <span class="badge bg-primary">${tickets.length} Total Tickets</span>
            <span class="badge bg-warning">${tickets.filter(t => t.status === 'Open').length} Open</span>
            <span class="badge bg-success">${tickets.filter(t => t.status === 'Resolved').length} Resolved</span>
        </div>
        ${tickets.length > 0 ? `
            <div class="table-responsive">
                <table class="table table-sm">
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Subject</th>
                            <th>Priority</th>
                            <th>Status</th>
                            <th>Created</th>
                            <th>Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${tickets.map(ticket => `
                            <tr>
                                <td>#${ticket.id}</td>
                                <td>${ticket.subject}</td>
                                <td><span class="badge ${getPriorityBadge(ticket.priority)}">${ticket.priority}</span></td>
                                <td><span class="badge ${getStatusBadge(ticket.status)}">${ticket.status}</span></td>
                                <td>${new Date(ticket.createdAt).toLocaleDateString()}</td>
                                <td>
                                    <button class="btn btn-sm btn-primary" onclick="resolveTicket(${ticket.id})">Resolve</button>
                                </td>
                            </tr>
                        `).join('')}
                    </tbody>
                </table>
            </div>
        ` : '<p class="text-muted">No support tickets found.</p>'}
    `;
    modal.show();
}

function getPriorityBadge(priority) {
    const badges = {
        'Low': 'bg-secondary',
        'Medium': 'bg-info',
        'High': 'bg-warning',
        'Critical': 'bg-danger'
    };
    return badges[priority] || 'bg-secondary';
}

function resolveTicket(ticketId) {
    const tickets = SupportManager.getTickets();
    const ticket = tickets.find(t => t.id === ticketId);
    if (ticket) {
        ticket.status = 'Resolved';
        ticket.response = 'Thank you for contacting us. Your issue has been resolved.';
        StorageManager.saveSupportTickets(tickets);
        CartManager.showNotification('Ticket resolved successfully!', 'success');
        showSupportTickets(); // Refresh the modal
    }
}