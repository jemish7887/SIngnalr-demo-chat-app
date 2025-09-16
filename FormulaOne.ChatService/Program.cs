using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using FormulaOne.ChatService.ChatHub;
using FormulaOne.ChatService.DataService;

var builder = WebApplication.CreateBuilder(args);

// Add SignalR service
builder.Services.AddSignalR();

// Add singleton for shared database/service
builder.Services.AddSingleton<SharedDb>();

// CORS policy: allow any origin, any method, any header, with credentials
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyHeader()
               .AllowAnyMethod()
               .SetIsOriginAllowed(_ => true)
               .AllowCredentials();
    });
});

var app = builder.Build();

// Use the CORS policy
app.UseCors("AllowAll");

// Map the SignalR hub
app.MapHub<ChatHub>("/Chat");

// Run the app on HTTP so it works on localhost, LAN IP, and port forwarding
app.Run("http://0.0.0.0:5246");
