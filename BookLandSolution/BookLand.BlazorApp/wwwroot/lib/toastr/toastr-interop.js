
window.toastrInterop = {
    // Generic show: type = 'success'|'error'|'info'|'warning'
    show: function (type, message, title, options) {
        try {
            if (typeof toastr === 'undefined') {
                console.error('toastr is not loaded');
                return;
            }

            if (options && typeof options === 'object') {
                for (const key in options) {
                    if (options.hasOwnProperty(key)) {
                        toastr.options[key] = options[key];
                    }
                }
            }

            title = title || '';

            switch (type) {
                case 'success':
                    toastr.success(message, title);
                    break;
                case 'error':
                    toastr.error(message, title);
                    break;
                case 'info':
                    toastr.info(message, title);
                    break;
                case 'warning':
                    toastr.warning(message, title);
                    break;
                default:
                    toastr.info(message, title);
                    break;
            }
        } catch (e) {
            console.error('toastrInterop.show error', e);
        }
    },

    // Clear all toastr messages
    clear: function () {
        if (typeof toastr !== 'undefined' && toastr.clear) {
            toastr.clear();
        }
    }
};
