// ═══════════════════════════════════════════════════════════
//  EPISTEMIC – app.js  |  White · Violet · Lavender Theme
//  Blazor Server JS Interop + UI Helpers
// ═══════════════════════════════════════════════════════════

/* ── Scroll Progress Bar ──────────────────────────────────── */
(function initScrollProgress() {
    const bar = document.createElement('div');
    bar.id = 'scroll-progress';
    document.body.appendChild(bar);
    window.addEventListener('scroll', () => {
        const scrolled  = window.scrollY;
        const maxScroll = document.documentElement.scrollHeight - window.innerHeight;
        bar.style.width = (maxScroll > 0 ? scrolled / maxScroll * 100 : 0) + '%';
    }, { passive: true });
})();

/* ── Navbar shrink on scroll ──────────────────────────────── */
(function initNavbar() {
    const nav = document.querySelector('.ep-navbar');
    if (!nav) return;
    window.addEventListener('scroll', () => {
        if (window.scrollY > 60) {
            nav.style.padding = '6px 0';
            nav.style.boxShadow = '0 4px 24px rgba(124,58,237,0.10)';
        } else {
            nav.style.padding = '10px 0';
            nav.style.boxShadow = '0 2px 20px rgba(124,58,237,0.07)';
        }
    }, { passive: true });
})();

/* ── Copy Code to Clipboard ───────────────────────────────── */
window.copyCode = function (btn) {
    const block = btn.closest('.ep-code-block');
    if (!block) return;
    const pre = block.querySelector('.ep-code-pre, pre');
    if (!pre) return;
    navigator.clipboard.writeText(pre.innerText).then(() => {
        const orig = btn.innerHTML;
        btn.innerHTML = '<i class="fa fa-check"></i> Copied!';
        btn.style.color = '#10b981';
        btn.style.borderColor = '#10b981';
        showToast('Code copied to clipboard!', 'success', 2000);
        setTimeout(() => {
            btn.innerHTML = orig;
            btn.style.color = '';
            btn.style.borderColor = '';
        }, 2200);
    }).catch(() => showToast('Copy failed – try manually', 'error'));
};

/* ── Toast Notification ───────────────────────────────────── */
window.showToast = function (message, type = 'info', duration = 3000) {
    document.querySelectorAll('.ep-toast').forEach(t => t.remove());
    const icons = { info: 'fa-info-circle', success: 'fa-check-circle', error: 'fa-times-circle' };
    const colors = { info: '#7c3aed', success: '#10b981', error: '#ef4444' };
    const toast = document.createElement('div');
    toast.className = `ep-toast ${type}`;
    toast.innerHTML = `<i class="fa ${icons[type]}" style="color:${colors[type]}"></i> ${message}`;
    document.body.appendChild(toast);
    setTimeout(() => {
        toast.style.transition = 'all 0.3s ease';
        toast.style.opacity = '0';
        toast.style.transform = 'translateX(60px)';
        setTimeout(() => toast.remove(), 320);
    }, duration);
};

/* ── Counter Animation ────────────────────────────────────── */
window.animateCounters = function () {
    const counters = document.querySelectorAll('.counter[data-target]');
    if (!counters.length) return;
    const obs = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (!entry.isIntersecting) return;
            const el     = entry.target;
            const target = parseInt(el.dataset.target) || 0;
            const dur    = 1400;
            const step   = Math.ceil(target / (dur / 16));
            let curr = 0;
            const timer = setInterval(() => {
                curr = Math.min(curr + step, target);
                el.textContent = curr.toLocaleString();
                if (curr >= target) clearInterval(timer);
            }, 16);
            obs.unobserve(el);
        });
    }, { threshold: 0.5 });
    counters.forEach(el => obs.observe(el));
};

/* ── Card Scroll Reveal ───────────────────────────────────── */
window.initScrollReveal = function () {
    if (!('IntersectionObserver' in window)) return;
    const selector = [
        '.ep-lang-card', '.ep-dsa-card', '.ep-path-card',
        '.ep-review-card', '.ep-tutorial-card', '.ep-sheet-card',
        '.ep-quiz-card', '.ep-roadmap-card', '.ep-article',
        '.topic-overview-item', '.auth-step', '.sp-step'
    ].join(', ');

    const obs = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (!entry.isIntersecting) return;
            entry.target.style.opacity = '1';
            entry.target.style.transform = 'translateY(0)';
            obs.unobserve(entry.target);
        });
    }, { threshold: 0.07, rootMargin: '0px 0px -30px 0px' });

    document.querySelectorAll(selector).forEach((card, i) => {
        if (card.style.opacity === '1') return; // already visible
        card.style.opacity    = '0';
        card.style.transform  = 'translateY(22px)';
        card.style.transition = `opacity 0.55s ${Math.min(i * 55, 400)}ms cubic-bezier(0.22,1,0.36,1), transform 0.55s ${Math.min(i * 55, 400)}ms cubic-bezier(0.22,1,0.36,1)`;
        obs.observe(card);
    });
};

/* ── Active Nav Link Highlight ────────────────────────────── */
window.initActiveNav = function () {
    const currentPath = window.location.pathname;
    document.querySelectorAll('.ep-nav-link').forEach(link => {
        const href = link.getAttribute('href');
        if (href && href !== '/' && currentPath.startsWith(href)) {
            link.classList.add('active');
        } else if (href === '/' && currentPath === '/') {
            link.classList.add('active');
        }
    });
};

/* ── Smooth Anchor Scroll ─────────────────────────────────── */
document.addEventListener('click', (e) => {
    const anchor = e.target.closest('a[href^="#"]');
    if (!anchor) return;
    const href   = anchor.getAttribute('href');
    if (href === '#') return;
    const target = document.querySelector(href);
    if (target) {
        e.preventDefault();
        target.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
}, { passive: false });

/* ── Password Strength Visual ─────────────────────────────── */
window.updatePasswordStrength = function (strength) {
    const bars  = document.querySelectorAll('.pwd-bar');
    const label = document.querySelector('.pwd-label');
    const colors = ['', 'weak-color', 'fair-color', 'good-color', 'strong-color'];
    const labels = ['', 'Weak', 'Fair', 'Good', 'Strong'];
    bars.forEach((bar, i) => {
        bar.className = 'pwd-bar';
        if (i < strength) bar.classList.add('active', colors[strength]);
    });
    if (label) {
        label.textContent  = labels[strength] || '';
        label.className    = 'pwd-label ' + (colors[strength] ? colors[strength] + '-text' : '');
    }
};

/* ── Blazor JS Interop Helpers ────────────────────────────── */
window.epistemicJS = {
    scrollToTop: () => window.scrollTo({ top: 0, behavior: 'smooth' }),

    scrollTo: (id) => {
        const el = document.getElementById(id);
        if (el) el.scrollIntoView({ behavior: 'smooth', block: 'start' });
    },

    focus: (selector) => {
        const el = document.querySelector(selector);
        if (el) { el.focus(); el.select?.(); }
    },

    copy: async (text) => {
        try { await navigator.clipboard.writeText(text); return true; }
        catch { return false; }
    },

    toast: (msg, type) => window.showToast(msg, type),

    initAnimations: () => {
        window.animateCounters();
        window.initScrollReveal();
        window.initActiveNav();
    }
};

/* ── Auth form eye toggle helper ──────────────────────────── */
window.togglePasswordVisibility = function (inputId, btnId) {
    const input = document.getElementById(inputId);
    const btn   = document.getElementById(btnId);
    if (!input) return;
    if (input.type === 'password') {
        input.type = 'text';
        if (btn) btn.innerHTML = '<i class="fa fa-eye-slash"></i>';
    } else {
        input.type = 'password';
        if (btn) btn.innerHTML = '<i class="fa fa-eye"></i>';
    }
};

/* ── Animate hero background gradient ─────────────────────── */
(function animateHeroGradient() {
    const hero = document.querySelector('.ep-hero');
    if (!hero) return;
    let angle = 150;
    const tick = () => {
        angle = (angle + 0.08) % 360;
        hero.style.background =
            `linear-gradient(${angle}deg, #fdfcff 0%, #f0e8ff 40%, #e8d5ff 100%)`;
        requestAnimationFrame(tick);
    };
    requestAnimationFrame(tick);
})();

/* ── Initialize all on DOM ready ──────────────────────────── */
document.addEventListener('DOMContentLoaded', () => {
    animateCounters();
    initScrollReveal();
    initActiveNav();
});

/* ── Re-init after Blazor enhanced navigation ─────────────── */
if (typeof Blazor !== 'undefined') {
    Blazor.addEventListener('enhancedload', () => {
        setTimeout(() => {
            animateCounters();
            initScrollReveal();
            initActiveNav();
        }, 80);
    });
}
