document.addEventListener('DOMContentLoaded', () => {
    // Sidebar toggle (desktop)
    const toggleBtn = document.querySelector('.toggle-btn');
    const sidebar = document.querySelector('.sidebar');
    const mainWrapper = document.querySelector('.main-wrapper');
    
    if (toggleBtn) {
        toggleBtn.addEventListener('click', () => {
            sidebar?.classList.toggle('collapsed');
            mainWrapper?.classList.toggle('expanded');
        });
    }

    // Mobile toggle
    const mobileToggles = document.querySelectorAll('.mobile-toggle');
    
    // Create overlay
    const overlay = document.createElement('div');
    overlay.className = 'sidebar-overlay';
    document.body.appendChild(overlay);

    // Create close button
    const sidebarHeader = document.querySelector('.sidebar-header');
    if (sidebarHeader && !document.querySelector('.sidebar-close-btn')) {
        const closeBtn = document.createElement('i');
        closeBtn.className = 'fa-solid fa-xmark sidebar-close-btn';
        sidebarHeader.appendChild(closeBtn);
        closeBtn.addEventListener('click', () => {
            sidebar?.classList.remove('mobile-open');
            overlay.classList.remove('active');
        });
    }

    mobileToggles.forEach(btn => {
        btn.addEventListener('click', () => {
            sidebar?.classList.toggle('mobile-open');
            overlay.classList.toggle('active');
        });
    });

    overlay.addEventListener('click', () => {
        sidebar?.classList.remove('mobile-open');
        overlay.classList.remove('active');
    });

    // Simple toast
    window.showToast = function(message, type = 'success') {
        let container = document.querySelector('.toast-container');
        if (!container) {
            container = document.createElement('div');
            container.className = 'toast-container';
            document.body.appendChild(container);
        }

        const toast = document.createElement('div');
        toast.className = `toast ${type}`;
        
        let iconClass = 'fa-check-circle';
        if(type === 'error') iconClass = 'fa-exclamation-circle';
        if(type === 'warning') iconClass = 'fa-triangle-exclamation';

        toast.innerHTML = `<i class="fa-solid ${iconClass}"></i> <span>${message}</span>`;
        container.appendChild(toast);

        setTimeout(() => {
            toast.style.opacity = '0';
            toast.style.transform = 'translateX(60px)';
            setTimeout(() => toast.remove(), 300);
        }, 3000);
    }
});
