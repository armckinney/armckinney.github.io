window.scrollToSection = (id) => {
    const element = document.getElementById(id);
    if (element) {
        element.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
};

window.getTheme = () => {
    try {
        const saved = localStorage.getItem('portfolio-theme');
        return saved === 'light' ? 'light' : 'dark';
    } catch {
        return 'dark';
    }
};

window.setTheme = (theme) => {
    const normalized = theme === 'light' ? 'light' : 'dark';
    document.documentElement.setAttribute('data-theme', normalized);
    document.documentElement.style.colorScheme = normalized;
    try {
        localStorage.setItem('portfolio-theme', normalized);
    } catch {
        // Ignore storage restrictions
    }
};

window.lockBodyScroll = (locked) => {
    document.body.classList.toggle('scroll-locked', Boolean(locked));
};

window.focusElementById = (id) => {
    requestAnimationFrame(() => {
        const el = document.getElementById(id);
        if (el) {
            el.focus();
        }
    });
};

window.isDesktopViewport = () => window.innerWidth >= 1024;

let _viewportHandler = null;
let _lastDesktopState = null;

window.registerViewportListener = (dotNetHelper) => {
    window.unregisterViewportListener();
    _lastDesktopState = window.innerWidth >= 1024;
    _viewportHandler = () => {
        const isDesktop = window.innerWidth >= 1024;
        if (isDesktop !== _lastDesktopState) {
            _lastDesktopState = isDesktop;
            dotNetHelper.invokeMethodAsync('OnViewportChanged', isDesktop);
        }
    };
    window.addEventListener('resize', _viewportHandler, { passive: true });
};

window.unregisterViewportListener = () => {
    if (_viewportHandler) {
        window.removeEventListener('resize', _viewportHandler);
        _viewportHandler = null;
    }
};

let _shortcutHandler = null;

window.registerGlobalShortcuts = (dotNetHelper) => {
    window.unregisterGlobalShortcuts();
    _shortcutHandler = (e) => {
        if ((e.metaKey || e.ctrlKey) && e.key.toLowerCase() === 'k') {
            e.preventDefault();
            dotNetHelper.invokeMethodAsync('OnCommandPaletteShortcut');
            return;
        }
        if (e.key === 'Escape') {
            dotNetHelper.invokeMethodAsync('OnEscapeShortcut');
            return;
        }
    };
    window.addEventListener('keydown', _shortcutHandler);
};

window.unregisterGlobalShortcuts = () => {
    if (_shortcutHandler) {
        window.removeEventListener('keydown', _shortcutHandler);
        _shortcutHandler = null;
    }
};

let _exploreKeyHandler = null;

window.registerExploreKeyNav = (dotNetHelper) => {
    window.unregisterExploreKeyNav();
    _exploreKeyHandler = (e) => {
        const tag = document.activeElement?.tagName;
        if (tag === 'INPUT' || tag === 'TEXTAREA' || tag === 'SELECT') {
            return;
        }
        if (e.key === 'ArrowDown' || e.key === 'ArrowUp') {
            if (window.innerWidth >= 1024) {
                e.preventDefault();
                dotNetHelper.invokeMethodAsync('OnArrowNavigate', e.key === 'ArrowDown' ? 1 : -1);
            }
        }
    };
    window.addEventListener('keydown', _exploreKeyHandler);
};

window.unregisterExploreKeyNav = () => {
    if (_exploreKeyHandler) {
        window.removeEventListener('keydown', _exploreKeyHandler);
        _exploreKeyHandler = null;
    }
};
