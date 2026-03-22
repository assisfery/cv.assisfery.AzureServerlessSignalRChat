using cv.assisfery.AzureServerlessSignalRChat;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddSingleton<SignalRService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

// Connect to Azure SignalR and get connection info for the client to connect
app.MapPost("/api/negotiate", async (SignalRService signalR, HttpContext http) =>
{
    var userId = http.Request.Query["userId"].ToString();
    var groupId = http.Request.Query["groupId"].ToString();

    var negotiateResponse = await signalR.NegotiateAsync(userId, groupId);
    return Results.Ok(negotiateResponse);
});

// Receive message from frontend client and broadcast to all clients
app.MapPost("/api/send", async (SendMessageRequestDto request, SignalRService signalR) =>
{
    await signalR.SendToAllAsync("newMessage", request);
    return Results.Ok();
});

app.Run();
