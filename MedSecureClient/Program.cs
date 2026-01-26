using Blazored.Toast;
using Domain.Interfaces;
using MedSecure.BlazorUI.Services;
using MedSecure.Client.Services;
using MedSecureClient;
using MedSecureClient.Security;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");



builder.Services.AddScoped<TokenService>();

builder.Services.AddAuthorizationCore();

builder.Services.AddBlazoredToast();

builder.Services.AddScoped<AuditLogService>();


// Register CustomAuthStateProvider as both the interface AND concrete type
// This allows injection via either AuthenticationStateProvider or CustomAuthStateProvider
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<CustomAuthStateProvider>());

builder.Services.AddScoped<IPatientService, PatientService>();

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://fpcb06k3-7271.asse.devtunnels.ms/")
});
//"https://localhost:7271/"
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

await builder.Build().RunAsync();
