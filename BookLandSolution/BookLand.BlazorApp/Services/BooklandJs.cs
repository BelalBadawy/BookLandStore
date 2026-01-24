using Microsoft.JSInterop;

namespace BookLand.BlazorApp.Services
{
    public class BooklandJs : IBooklandJs
    {
        private readonly IJSRuntime _jsRuntime;

        public BooklandJs(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async ValueTask InitAsync()
        {
            await _jsRuntime.InvokeVoidAsync("booklandInterop.init");
        }

        public async ValueTask LoadAsync()
        {
            // Use InvokeVoidAsync as the JS function doesn't return a value
            await _jsRuntime.InvokeVoidAsync("booklandInterop.load");
        }

        public async ValueTask ResizeAsync()
        {
            await _jsRuntime.InvokeVoidAsync("booklandInterop.resize");
        }
    }
}
