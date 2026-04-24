using Microsoft.JSInterop;

namespace FinancialPlatform.Admin.Services
{
    //public interface IClipboardService
    //{
    //    Task CopyToClipboard(string text);
    //}

    //public class ClipboardService : IClipboardService
    //{
    //    private readonly IJSRuntime _jsInterop;
    //    public ClipboardService(IJSRuntime jsInterop)
    //    {
    //        _jsInterop = jsInterop;
    //    }
    //    public async Task CopyToClipboard(string text)
    //    {
    //        await _jsInterop.InvokeVoidAsync("navigator.clipboard.writeText", text);
    //    }
    //}

    public sealed class ClipboardService
    {
        private readonly IJSRuntime _jsRuntime;

        public ClipboardService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public ValueTask<string> PasteTextAsync()
        {
            return _jsRuntime.InvokeAsync<string>("navigator.clipboard.readText");
        }

        public ValueTask CopyTextAsync(string text)
        {
            return _jsRuntime.InvokeVoidAsync("navigator.clipboard.writeText", text);
        }
    }
}
