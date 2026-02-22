using Microsoft.JSInterop;
using System.Threading.Tasks;
using System.Linq;
using BookLand.BlazorApp.Services;

namespace BookLand.BlazorApp.Services
{

    /// <summary>
    /// Service for dynamically loading CSS and JavaScript assets based on the current layout.
    /// Manages asset lifecycle to prevent conflicts between different layout styles.
    /// </summary>
    /// <remarks>
    /// This service uses JavaScript interop to:
    /// - Dynamically inject link and script tags into the DOM
    /// - Group assets by container for easy cleanup
    /// - Switch between layout-specific asset sets without page reload
    /// - Clean up Bootstrap instances to prevent conflicts
    /// 
    /// Performance Note: Assets are currently loaded sequentially. For better performance,
    /// consider using Task.WhenAll to load multiple assets in parallel.
    /// </remarks>
    public class AssetLoaderService
    {
        private readonly IJSRuntime _jsRuntime;
        private readonly ILoggingService _logger;
        private string _currentLayout = "";

        private const string CustomAssetsContainer = "MyCustomDiv";

        /// <summary>
        /// Initializes a new instance of the AssetLoaderService.
        /// </summary>
        public AssetLoaderService(IJSRuntime jsRuntime, ILoggingService logger)
        {
            _jsRuntime = jsRuntime;
            _logger = logger;
        }

        /// <inheritdoc/>
        public async Task LoadStylesAsync(params string[] urls)
        {
            var tasks = urls.Select(async url =>
            {
                try
                {
                    await _jsRuntime.InvokeVoidAsync("assetLoader.loadStyle", url, CustomAssetsContainer);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error loading style: {Url}", url);
                }
            });

            await Task.WhenAll(tasks);
        }

        /// <inheritdoc/>
        public async Task LoadScriptsAsync(params string[] urls)
        {
            var tasks = urls.Select(async url =>
            {
                try
                {
                    await _jsRuntime.InvokeVoidAsync("assetLoader.loadScript", url, CustomAssetsContainer);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error loading script: {Url}", url);
                }
            });

            await Task.WhenAll(tasks);
        }

        /// <inheritdoc/>
        public async Task ClearContainerAsync(string containerId)
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync("assetLoader.clearContainer", containerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing asset container: {ContainerId}", containerId);
            }
        }

        /// <inheritdoc/>
        public async Task SwitchLayoutAssetsAsync(string layoutType)
        {
            if (_currentLayout == layoutType) return;

            _logger.LogInformation("Switching layout assets to: {LayoutType}", layoutType);

            try
            {
                await _jsRuntime.InvokeVoidAsync("assetLoader.cleanupBootstrap");
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Bootstrap cleanup failed during layout switch: {Message}", ex.Message);
            }

            await ClearContainerAsync(CustomAssetsContainer);

            if (layoutType == "Admin" || layoutType == "Empty")
            {
                await LoadCommonAdminAssetsAsync();
            }
            else if (layoutType == "Main")
            {
                await LoadMainLayoutAssetsAsync();
            }

            _currentLayout = layoutType;
        }

        /// <summary>
        /// Loads the common assets used by both Admin and Empty layouts.
        /// </summary>
        private async Task LoadCommonAdminAssetsAsync()
        {
            await LoadStylesAsync(
                "lib/bootstrap/dist/css/bootstrap.min.css",
                "css/app.css",
                "lib/toastr/toastr.min.css",
                "lib/sweetalert2/SweetAlert2-bootstrap5.css"
            );

            await LoadScriptsAsync(
                "lib/jquery-3.6.0.min.js",
                "lib/bootstrap/dist/js/bootstrap.js",
                "lib/toastr/toastr.min.js",
                "lib/toastr/toastr-interop.js",
                "lib/sweetalert2/sweetalert2.js",
                "js/sweetalert2-interop.js"
            );
        }

        /// <summary>
        /// Loads the assets specific to the Main (frontend) layout.
        /// </summary>
        private async Task LoadMainLayoutAssetsAsync()
        {
            await LoadStylesAsync(
                "assets/css/vendor/bootstrap.min.css",
                "assets/css/slick.css",
                "assets/css/simple-line-icons.css",
                "assets/css/ionicons.min.css",
                "assets/css/font.awesome.css",
                "assets/css/animate.css",
                "assets/css/nice-select.css",
                "assets/css/jquery-ui.min.css",
                "assets/css/magnific-popup.css",
                "assets/css/style.css"
            );

            await LoadScriptsAsync(
                "assets/js/vendor/jquery-3.4.1.min.js",
                "assets/js/vendor/modernizr-3.7.1.min.js",
                "assets/js/vendor/popper.js",
                "assets/js/vendor/bootstrap.min.js",
                "assets/js/slick.min.js",
                "assets/js/wow.min.js",
                "assets/js/jquery.scrollup.min.js",
                "assets/js/images-loaded.min.js",
                "assets/js/isotope.pkgd.min.js",
                "assets/js/jquery.nice-select.js",
                "assets/js/tippy-bundle.umd.js",
                "assets/js/jquery-ui.min.js",
                "assets/js/jquery.magnific-popup.min.js",
                "assets/js/main.js"
            );
        }

        /// <inheritdoc/>
        public async Task ShowToastrAsync(string type, string message, string? title = null, object? options = null)
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync("toastrInterop.show", type, message, title ?? string.Empty, options ?? new { });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to show toastr notification.");
            }
        }

        /// <inheritdoc/>
        public Task ShowSuccessAsync(string message)
        {
            return ShowToastrAsync("success", message, "Success");
        }

        /// <inheritdoc/>
        public Task ShowErrorAsync(string message)
        {
            return ShowToastrAsync("error", message, "Error");
        }

        /// <inheritdoc/>
        public Task ShowInfoAsync(string message)
        {
            return ShowToastrAsync("info", message, "Info");
        }

        /// <inheritdoc/>
        public async Task<bool> ShowConfirmAsync(string title, string message, string confirmText = "Yes", string cancelText = "No")
        {
            try
            {
                return await _jsRuntime.InvokeAsync<bool>("swalInterop.confirm", title, message, "warning", confirmText, cancelText);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to show confirmation dialog.");
                return false;
            }
        }


        // Initialize ALL main.js functions at once
        public async Task InitializeAll()
        {
            await _jsRuntime.InvokeVoidAsync("initializeAllMainJs");
        }

        // Individual function initializers (if you want to use them separately)
        public async Task InitializeMainJs()
        {
            await _jsRuntime.InvokeVoidAsync("initializeMainJs");
        }

        // Background Image
        public async Task InitializeBackgroundImages()
        {
            await _jsRuntime.InvokeVoidAsync("dataBackgroundImage");
        }

        // Slick Slider
        public async Task InitializeSlickSlider(string selector)
        {
            await _jsRuntime.InvokeVoidAsync("initializeSlickSlider", selector);
        }

        // Canvas Menu
        public async Task InitializeCanvasMenu()
        {
            await _jsRuntime.InvokeVoidAsync("initializeCanvasMenu");
        }

        // Shopping Cart
        public async Task InitializeShoppingCart()
        {
            await _jsRuntime.InvokeVoidAsync("initializeShoppingCart");
        }

        // Search Box
        public async Task InitializeSearchBox()
        {
            await _jsRuntime.InvokeVoidAsync("initializeSearchBox");
        }

        // Magnific Popup
        public async Task InitializeMagnificPopup()
        {
            await _jsRuntime.InvokeVoidAsync("initializeMagnificPopup");
        }

        // Nice Select
        public async Task InitializeNiceSelect()
        {
            await _jsRuntime.InvokeVoidAsync("initializeNiceSelect");
        }

        // ScrollUp
        public async Task InitializeScrollUp()
        {
            await _jsRuntime.InvokeVoidAsync("initializeScrollUp");
        }

        // Off Canvas Menu
        public async Task InitializeOffCanvasMenu()
        {
            await _jsRuntime.InvokeVoidAsync("initializeOffCanvasMenu");
        }

        // Shop Grid
        public async Task InitializeShopGrid()
        {
            await _jsRuntime.InvokeVoidAsync("initializeShopGrid");
        }

        // Blog Isotope
        public async Task InitializeBlogIsotope()
        {
            await _jsRuntime.InvokeVoidAsync("initializeBlogIsotope");
        }

        // Accordion
        public async Task InitializeAccordion()
        {
            await _jsRuntime.InvokeVoidAsync("initializeAccordion");
        }

        // Tooltip
        public async Task InitializeTooltip()
        {
            await _jsRuntime.InvokeVoidAsync("initializeTooltip");
        }

        // Price Range Slider
        public async Task InitializePriceRangeSlider()
        {
            await _jsRuntime.InvokeVoidAsync("initializePriceRangeSlider");
        }

        // Quantity Counter
        public async Task InitializeQuantityCounter()
        {
            await _jsRuntime.InvokeVoidAsync("initializeQuantityCounter");
        }

        // Sticky Header
        public async Task InitializeStickyHeader()
        {
            await _jsRuntime.InvokeVoidAsync("initializeStickyHeader");
        }

        // WOW.js Animation
        public async Task InitializeWow()
        {
            await _jsRuntime.InvokeVoidAsync("initializeWow");
        }

        // Cleanup function
        public async Task CleanupEvents()
        {
            await _jsRuntime.InvokeVoidAsync("cleanupMainJsEvents");
        }
    }
}
