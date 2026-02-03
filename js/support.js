// Support page functionality

function initSupportPage() {
    loadMyTickets();
    setupSupportForm();
}

function setupSupportForm() {
    document.getElementById('supportForm').addEventListener('submit', function(e) {
        e.preventDefault();
        createSupportTicket();
    });
}

function createSupportTicket() {
    const subject = document.getElementById('ticketSubject').value;
    const message = document.getElementById('ticketMessage').value;
    const priority = document.getElementById('ticketPriority').value;
    
    if (!subject || !message) {
        CartManager.showNotification('Please fill in all required fields', 'warning');
        return;
    }
    
    const ticket = SupportManager.createTicket(subject, message, priority);
    
    CartManager.showNotification('Support ticket created successfully! We\'ll get back to you soon.', 'success');
    
    // Clear form
    document.getElementById('supportForm').reset();
    
    // Reload tickets
    loadMyTickets();
}

function loadMyTickets() {
    const tickets = SupportManager.getTickets();
    const container = document.getElementById('ticketsList');
    
    if (tickets.length === 0) {
        container.innerHTML = `
            <div class="alert alert-info">
                <i class="fas fa-info-circle"></i> You haven't created any support tickets yet.
            </div>
        `;
        return;
    }
    
    container.innerHTML = tickets.map(ticket => `
        <div class="card mb-3 support-ticket ${ticket.priority.toLowerCase()}">
            <div class="card-body">
                <div class="d-flex justify-content-between align-items-start">
                    <div class="flex-grow-1">
                        <h6 class="card-title">
                            <strong>Ticket #${ticket.id}: ${ticket.subject}</strong>
                            <span class="badge ${getPriorityBadge(ticket.priority)} ms-2">${ticket.priority}</span>
                        </h6>
                        <p class="card-text">${ticket.message}</p>
                        ${ticket.response ? `
                            <div class="alert alert-info mt-2">
                                <strong><i class="fas fa-reply"></i> Admin Response:</strong><br>
                                ${ticket.response}
                            </div>
                        ` : ''}
                    </div>
                    <div class="text-end">
                        <span class="badge ${getStatusBadge(ticket.status)} mb-2">${ticket.status}</span>
                        <br><small class="text-muted">${new Date(ticket.createdAt).toLocaleDateString()}</small>
                    </div>
                </div>
            </div>
        </div>
    `).join('');
}

function getPriorityBadge(priority) {
    const badges = {
        'Critical': 'bg-danger',
        'High': 'bg-warning',
        'Medium': 'bg-info',
        'Low': 'bg-secondary'
    };
    return badges[priority] || 'bg-secondary';
}

function getStatusBadge(status) {
    const badges = {
        'Open': 'bg-primary',
        'InProgress': 'bg-warning',
        'Resolved': 'bg-success',
        'Closed': 'bg-secondary'
    };
    return badges[status] || 'bg-secondary';
}