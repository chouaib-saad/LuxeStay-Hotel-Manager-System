// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// ============================================
// HOTELAPP - ENHANCED INTERACTIVE FEATURES
// ============================================

document.addEventListener('DOMContentLoaded', function() {
    
    // Smooth scroll for anchor links
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
    e.preventDefault();
            const target = document.querySelector(this.getAttribute('href'));
     if (target) {
             target.scrollIntoView({
       behavior: 'smooth',
      block: 'start'
    });
      }
    });
    });

    // Navbar scroll effect
    const navbar = document.querySelector('.navbar');
    if (navbar) {
   window.addEventListener('scroll', () => {
            if (window.scrollY > 50) {
  navbar.style.boxShadow = '0 8px 40px rgba(0, 0, 0, 0.5)';
      navbar.style.background = 'rgba(10, 14, 39, 0.95)';
            } else {
    navbar.style.boxShadow = '0 4px 30px rgba(0, 0, 0, 0.3)';
                navbar.style.background = 'rgba(10, 14, 39, 0.8)';
     }
        });
    }

    // Card hover parallax effect
    const cards = document.querySelectorAll('.card-custom');
    cards.forEach(card => {
    card.addEventListener('mousemove', handleMouseMove);
card.addEventListener('mouseleave', handleMouseLeave);
    });

    function handleMouseMove(e) {
        const card = e.currentTarget;
        const rect = card.getBoundingClientRect();
  const x = e.clientX - rect.left;
        const y = e.clientY - rect.top;
    
   const centerX = rect.width / 2;
        const centerY = rect.height / 2;
      
        const rotateX = (y - centerY) / 20;
        const rotateY = (centerX - x) / 20;
        
        card.style.transform = `perspective(1000px) rotateX(${rotateX}deg) rotateY(${rotateY}deg) translateY(-10px)`;
    }

    function handleMouseLeave(e) {
        const card = e.currentTarget;
        card.style.transform = 'perspective(1000px) rotateX(0) rotateY(0) translateY(0)';
    }

    // Button ripple effect
    const buttons = document.querySelectorAll('.btn');
    buttons.forEach(button => {
        button.addEventListener('click', function(e) {
            const ripple = document.createElement('span');
       const rect = this.getBoundingClientRect();
    const size = Math.max(rect.width, rect.height);
        const x = e.clientX - rect.left - size / 2;
            const y = e.clientY - rect.top - size / 2;
         
          ripple.style.width = ripple.style.height = size + 'px';
     ripple.style.left = x + 'px';
            ripple.style.top = y + 'px';
            ripple.className = 'ripple';
    
 this.appendChild(ripple);
            
     setTimeout(() => ripple.remove(), 600);
        });
    });

    // Form input animations
  const inputs = document.querySelectorAll('.form-control, .form-select');
    inputs.forEach(input => {
        input.addEventListener('focus', function() {
            this.parentElement.style.transform = 'scale(1.02)';
        });
      
      input.addEventListener('blur', function() {
  this.parentElement.style.transform = 'scale(1)';
        });
    });

    // Intersection Observer for scroll animations
    const observerOptions = {
        threshold: 0.1,
    rootMargin: '0px 0px -50px 0px'
    };

    const observer = new IntersectionObserver((entries) => {
  entries.forEach(entry => {
            if (entry.isIntersecting) {
       entry.target.style.opacity = '1';
                entry.target.style.transform = 'translateY(0)';
            }
 });
    }, observerOptions);

    // Observe all cards
    cards.forEach(card => {
        card.style.opacity = '0';
      card.style.transform = 'translateY(20px)';
        card.style.transition = 'opacity 0.6s ease, transform 0.6s ease';
        observer.observe(card);
    });

    console.log('✨ HotelApp Enhanced Features Loaded!');
});

// Add ripple effect styles
const style = document.createElement('style');
style.textContent = `
    .ripple {
        position: absolute;
        border-radius: 50%;
        background: rgba(255, 255, 255, 0.5);
transform: scale(0);
        animation: ripple-animation 0.6s ease-out;
        pointer-events: none;
    }

    @keyframes ripple-animation {
        to {
       transform: scale(4);
            opacity: 0;
        }
  }
`;
document.head.appendChild(style);
