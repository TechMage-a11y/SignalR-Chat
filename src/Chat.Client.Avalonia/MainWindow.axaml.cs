using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Microsoft.AspNetCore.SignalR.Client;

namespace Chat.Client.Avalonia;

public partial class MainWindow : Window
{
    private HubConnection? _conn;

    public MainWindow()
    {
        InitializeComponent();
        SendBtn.Click += SendBtn_Click;
    }

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        _conn = new HubConnectionBuilder()
            .WithUrl("http://localhost:5000/chat")
            .WithAutomaticReconnect()
            .Build();

        _conn.On<string, string>("Receive", (user, msg) =>
            Dispatcher.UIThread.Post(() =>
                MessagesList.Items.Add($"{user}: {msg}")));

        _conn.On<string>("ReceiveSystem", msg =>
            Dispatcher.UIThread.Post(() =>
                MessagesList.Items.Add($"[система] {msg}")));

        _conn.Closed += _ =>
        {
            Dispatcher.UIThread.Post(() => StatusText.Text = "Статус: Отключено");
            return System.Threading.Tasks.Task.CompletedTask;
        };

        _conn.Reconnecting += _ =>
        {
            Dispatcher.UIThread.Post(() => StatusText.Text = "Статус: Переподключение...");
            return System.Threading.Tasks.Task.CompletedTask;
        };

        _conn.Reconnected += _ =>
        {
            Dispatcher.UIThread.Post(() => StatusText.Text = "Статус: Подключено");
            return System.Threading.Tasks.Task.CompletedTask;
        };

        try
        {
            StatusText.Text = "Статус: Подключение...";
            await _conn.StartAsync();
            StatusText.Text = "Статус: Подключено";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Статус: Ошибка ({ex.Message})";
        }
    }

    private async void SendBtn_Click(object? sender, RoutedEventArgs e)
    {
        if (_conn is null || string.IsNullOrWhiteSpace(MessageBox.Text)) return;

        await _conn.InvokeAsync("Send", Environment.UserName, MessageBox.Text);
        MessageBox.Text = "";
    }
}
