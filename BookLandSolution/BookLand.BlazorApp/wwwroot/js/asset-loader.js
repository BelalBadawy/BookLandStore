// wwwroot/js/asset-loader.js

window.assetLoader = {
    loadedStyles: new Set(),
    loadedScripts: new Set(),

    loadStyle: function (url, containerId = null) {
        return new Promise((resolve, reject) => {
            const id = this.getIdFromUrl(url);

            if (document.getElementById(id)) {
                console.log(`Style already loaded: ${id}`);
                resolve();
                return;
            }

            const link = document.createElement('link');
            link.id = id;
            link.rel = 'stylesheet';
            link.href = url;

            link.onload = () => {
                this.loadedStyles.add(id);
                console.log(`Style loaded: ${id}`);
                resolve();
            };
            link.onerror = () => {
                console.error(`Failed to load style: ${url}`);
                reject(new Error(`Failed to load style: ${url}`));
            };

            if (containerId) {
                const container = document.getElementById(containerId);
                if (container) {
                    container.appendChild(link);
                } else {
                    console.warn(`Container ${containerId} not found, appending to head`);
                    document.head.appendChild(link);
                }
            } else {
                document.head.appendChild(link);
            }
        });
    },

    loadScript: function (url, containerId = null) {
        return new Promise((resolve, reject) => {
            const id = this.getIdFromUrl(url);

            if (document.getElementById(id)) {
                console.log(`Script already loaded: ${id}`);
                resolve();
                return;
            }

            const script = document.createElement('script');
            script.id = id;
            script.src = url;
            script.defer = true;

            script.onload = () => {
                this.loadedScripts.add(id);
                console.log(`Script loaded: ${id}`);
                resolve();
            };
            script.onerror = () => {
                console.error(`Failed to load script: ${url}`);
                reject(new Error(`Failed to load script: ${url}`));
            };

            if (containerId) {
                const container = document.getElementById(containerId);
                if (container) {
                    container.appendChild(script);
                } else {
                    console.warn(`Container ${containerId} not found, appending to body`);
                    document.body.appendChild(script);
                }
            } else {
                document.body.appendChild(script);
            }
        });
    },

    clearContainer: function (containerId) {
        const container = document.getElementById(containerId);
        if (container) {
            const links = container.querySelectorAll('link[rel="stylesheet"]');
            const scripts = container.querySelectorAll('script');

            links.forEach(link => {
                if (link.id) {
                    this.loadedStyles.delete(link.id);
                }
                link.remove();
            });

            scripts.forEach(script => {
                if (script.id) {
                    this.loadedScripts.delete(script.id);
                }
                script.remove();
            });

            console.log(`Cleared all assets from container: ${containerId}`);
        }
    },

    getIdFromUrl: function (url) {
        const filename = url.split('/').pop().replace(/\./g, '-');
        return filename;
    },

    // Show loading screen during layout transition
    showLoadingScreen: function () {
        let loader = document.getElementById('layout-transition-loader');

        if (!loader) {
            loader = document.createElement('div');
            loader.id = 'layout-transition-loader';
            loader.innerHTML = `
                <div style="
                    position: fixed;
                    top: 0;
                    left: 0;
                    width: 100%;
                    height: 100%;
                    background: rgba(255, 255, 255, 0.95);
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    z-index: 99999;
                    transition: opacity 0.3s ease;
                ">
                    <div style="text-align: center;">
                        <div style="
                            width: 50px;
                            height: 50px;
                            border: 5px solid #f3f3f3;
                            border-top: 5px solid #3498db;
                            border-radius: 50%;
                            animation: spin 1s linear infinite;
                            margin: 0 auto 20px;
                        "></div>
                        <p style="color: #333; font-size: 16px; font-family: Arial, sans-serif;">Loading...</p>
                    </div>
                </div>
                <style>
                    @keyframes spin {
                        0% { transform: rotate(0deg); }
                        100% { transform: rotate(360deg); }
                    }
                </style>
            `;
            document.body.appendChild(loader);
        }

        loader.style.display = 'block';
        loader.style.opacity = '1';
    },

    // Hide loading screen
    hideLoadingScreen: function () {
        const loader = document.getElementById('layout-transition-loader');
        if (loader) {
            loader.style.opacity = '0';
            setTimeout(() => {
                loader.style.display = 'none';
            }, 300);
        }
    },

    // Update page title dynamically
    updatePageTitle: function (title) {
        document.title = title;
        console.log(`Page title updated to: ${title}`);
    },

    // Update favicon dynamically
    updateFavicon: function (iconPath) {
        let link = document.querySelector("link[rel*='icon']");

        if (!link) {
            link = document.createElement('link');
            link.rel = 'icon';
            document.head.appendChild(link);
        }

        link.href = iconPath;
        console.log(`Favicon updated to: ${iconPath}`);
    },

    cleanupBootstrap: function () {
        try {
            const modals = document.querySelectorAll('.modal.show');
            modals.forEach(modal => {
                if (typeof bootstrap !== 'undefined' && bootstrap.Modal) {
                    const bsModal = bootstrap.Modal.getInstance(modal);
                    if (bsModal) {
                        bsModal.hide();
                    }
                }
            });

            const dropdowns = document.querySelectorAll('.dropdown-menu.show');
            dropdowns.forEach(dropdown => {
                dropdown.classList.remove('show');
            });

            const tooltips = document.querySelectorAll('[data-bs-toggle="tooltip"]');
            tooltips.forEach(tooltip => {
                if (typeof bootstrap !== 'undefined' && bootstrap.Tooltip) {
                    const bsTooltip = bootstrap.Tooltip.getInstance(tooltip);
                    if (bsTooltip) {
                        bsTooltip.dispose();
                    }
                }
            });

            const popovers = document.querySelectorAll('[data-bs-toggle="popover"]');
            popovers.forEach(popover => {
                if (typeof bootstrap !== 'undefined' && bootstrap.Popover) {
                    const bsPopover = bootstrap.Popover.getInstance(popover);
                    if (bsPopover) {
                        bsPopover.dispose();
                    }
                }
            });

            const backdrops = document.querySelectorAll('.modal-backdrop');
            backdrops.forEach(backdrop => backdrop.remove());

            document.body.classList.remove('modal-open');
            document.body.style.overflow = '';
            document.body.style.paddingRight = '';

            console.log('Bootstrap cleanup completed');
        } catch (error) {
            console.error('Error during Bootstrap cleanup:', error);
        }
    }
};