using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PostService.Data;
using PostService.Entities;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

public class RabbitMQConsumer : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public RabbitMQConsumer(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory() { HostName = "localhost" };
        var connection = factory.CreateConnection();
        var channel = connection.CreateModel();

        // Lắng nghe đúng cái hộp thư mình đã tạo trên Web UI
        var queueName = "user.postservice";

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            // Tách vỏ JSON để xem sự kiện gì
            var data = JObject.Parse(message);
            var type = data["Event"]?.ToString();

            if (type == "UserCreated")
            {
                var userStr = data["Data"]?.ToString();
                if (userStr != null)
                {
                    var user = JsonConvert.DeserializeObject<User>(userStr);

                    // Lưu bản sao vào DB của PostService
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var db = scope.ServiceProvider.GetRequiredService<PostServiceContext>();
                        if (!db.User.Any(u => u.ID == user!.ID))
                        {
                            db.User.Add(user!);
                            db.SaveChanges();
                            Console.WriteLine($"[RABBITMQ] Đã đồng bộ User mới: {user!.Name}");
                        }
                    }
                }
            }
        };

        channel.BasicConsume(queue: queueName, autoAck: true, consumer: consumer);
        return Task.CompletedTask;
    }
}