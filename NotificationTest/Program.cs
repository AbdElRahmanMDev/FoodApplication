using Microsoft.AspNetCore.SignalR.Client;

class Program
{
    static async Task Main(string[] args)
    {
        var connection = new HubConnectionBuilder()
            .WithUrl("https://localhost:7044/notificationHub?userId=ae90f30a-6c36-484a-81b4-5298730639dc")
            .Build();

        connection.On<string, string, string>("ReceiveNotification", (title, message, type) =>
        {
            Console.WriteLine($"📢 [{type}] {title} - {message}");
        });

        await connection.StartAsync();
        Console.WriteLine("✅ Connected to SignalR Hub.");

        Console.WriteLine("Listening for notifications... Press any key to exit.");
        Console.ReadKey();

        await connection.StopAsync();
    }
}
