using Microsoft.JSInterop;
namespace BookLand.BlazorApp.Services
{
    public interface IBooklandJs
    {
        ValueTask InitAsync();
        ValueTask LoadAsync();
        ValueTask ResizeAsync();
    }

}
