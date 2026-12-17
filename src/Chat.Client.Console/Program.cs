using Microsoft.AspNetCore.SignalR.Client;

const string url = "http://localhost:5000/chat";
await using var connection = new HubConnectionBuilder()
    .WithUrl(url)
    .Build();

connection.On<string, string>("Receive", (user, msg) =>
    Console.WriteLine($"[{user}]: {msg}"));

connection.On<string>("ReceiveSystem", msg =>
    Console.WriteLine($"[система] {msg}"));

await connection.StartAsync();
Console.WriteLine("Подключено. Ввод: <имя>:<сообщение>. Выход — 'exit'.");

while (true)
{
    var line = Console.ReadLine();
    if (line?.Trim().ToLower() == "exit") break;

    var parts = line!.Split(':', 2);
    await connection.InvokeAsync("Send", parts[0], parts.Length > 1 ? parts[1] : "");
}