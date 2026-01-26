using MedSecure.BlazorUI.Services;
using Microsoft.JSInterop;

namespace MedSecure.BlazorUI.Services
{
    public class TokenService
    {
        private readonly IJSRuntime js;
        private const string TokenKey = "authToken";

        public TokenService(IJSRuntime js)
        {
            this.js = js;
        }

        // Token ko LocalStorage mein save karne ke liye
        public async Task SetTokenAsync(string token)
        {
            await js.InvokeVoidAsync("localStorage.setItem", TokenKey, token);
        }

        // Token ko nikalne ke liye
        public async Task<string> GetTokenAsync()
        {
            return await js.InvokeAsync<string>("localStorage.getItem", TokenKey);
        }

        // Logout ke waqt token delete karne ke liye    
        public async Task RemoveTokenAsync()
        {
            await js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        }
    }
}

//TokenService ka kaam backend se token lena nahi, balkay jo token mil chuka hai usay Browser Storage (LocalStorage) mein save karna aur nikalna hota hai.
//Yahan aapko ek service ki zaroorat hai jo login ke waqt token save kare aur har API call ke waqt usay wapis nikaalay.