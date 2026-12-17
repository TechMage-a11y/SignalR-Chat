using Microsoft.AspNetCore.SignalR;

public class ChatHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        await Clients.All.SendAsync("ReceiveSystem", $"{Context.ConnectionId} подключился");
    }

    public override async Task OnDisconnectedAsync(Exception? ex)
    {
        await Clients.All.SendAsync("ReceiveSystem", $"{Context.ConnectionId} отключился");
        await base.OnDisconnectedAsync(ex);
    }

    public async Task Send(string user, string message)
    {
        await Clients.All.SendAsync("Receive", user, message);
    }

    public async Task JoinRoom(string room)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, room);
        await Clients.Group(room).SendAsync("ReceiveSystem", $"{Context.ConnectionId} вошёл в комнату {room}");
    }

    public async Task SendToRoom(string room, string user, string message)
    {
        await Clients.Group(room).SendAsync("Receive", user, message);
    }
}
