namespace cv.assisfery.AzureServerlessSignalRChat;

using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Azure.SignalR.Management;
using System.Security.Claims;

public class SignalRService: IAsyncDisposable
{
    private readonly ServiceManager _serviceManager;
    private ServiceHubContext? _hubContext;
    private const string HubName = "notifications"; // or "chat";

    public SignalRService(IConfiguration config)
    {
        _serviceManager = new ServiceManagerBuilder()
            .WithOptions(o =>
            {
                o.ConnectionString = "";
                o.ServiceTransportType = ServiceTransportType.Transient;
            })
            .BuildServiceManager();
    }

    private async Task<ServiceHubContext> GetHubContextAsync()
    {
        _hubContext ??= await _serviceManager.CreateHubContextAsync(HubName, default);
        return _hubContext;
    }

    // Gera token para o cliente conectar
    public async Task<NegotiationResponse> NegotiateAsync(string userId, string? groupId)
    {
        var hub = await GetHubContextAsync();
        var response = await hub.NegotiateAsync(new NegotiationOptions
        {
            UserId = userId,
            Claims = new[] { new System.Security.Claims.Claim(ClaimTypes.Country, "CV") },
        });

        if (!string.IsNullOrEmpty(groupId)) {
            await this.AddUserToGroupAsync(userId, groupId);
        }

        return response;
    }

    #region Messaging Methods

    // Send message to everyone
    public async Task SendToAllAsync(string target, object payload)
    {
        var hub = await GetHubContextAsync();
        await hub.Clients.All.SendAsync(target, payload);
    }

    // Send message to specific user
    public async Task SendToUserAsync(string userId, string target, object payload)
    {
        var hub = await GetHubContextAsync();
        await hub.Clients.User(userId).SendAsync(target, payload);
    }

    // Send message to specific group
    public async Task SendToGroupAsync(string group, string target, object payload)
    {
        var hub = await GetHubContextAsync();
        await hub.Clients.Group(group).SendAsync(target, payload);
    }

    #endregion

    #region Group Management

    // Add user to a group
    public async Task AddUserToGroupAsync(string userId, string groupName)
    {
        var hub = await GetHubContextAsync();
        await hub.UserGroups.AddToGroupAsync(userId, groupName);
    }

    // Add connection to a group
    public async Task AddConnectionToGroupAsync(string connectionId, string groupName)
    {
        var hub = await GetHubContextAsync();
        await hub.Groups.AddToGroupAsync(connectionId, groupName);
    }

    // Remove user from a group
    public async Task RemoveUserFromGroupAsync(string userId, string groupName)
    {
        var hub = await GetHubContextAsync();
        await hub.UserGroups.RemoveFromGroupAsync(userId, groupName);
    }

    // Remove connection from a group
    public async Task RemoveConnectionFromGroupAsync(string connectionId, string groupName)
    {
        var hub = await GetHubContextAsync();
        await hub.Groups.RemoveFromGroupAsync(connectionId, groupName);
    }

    #endregion

    // Connection dispose
    public async ValueTask DisposeAsync()
    {
        if (_hubContext != null)
            await _hubContext.DisposeAsync();
    }
}
