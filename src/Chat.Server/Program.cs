var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

var app = builder.Build();

app.MapGet("/", () => "Server is running");

app.MapHub<ChatHub>("/chat");

app.Run();
