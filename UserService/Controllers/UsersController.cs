using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RabbitMQ.Client;
using UserService.Data;
using UserService.Entities;

namespace UserService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserServiceContext _context;

        public UsersController(UserServiceContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUser()
        {
            return await _context.User.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            // 1. Lưu vào CSDL của UserService
            _context.User.Add(user);
            await _context.SaveChangesAsync();

            // 2. Chuyển đổi dữ liệu để phát sóng
            var eventData = JsonConvert.SerializeObject(user);
            PublishToMessageQueue("UserCreated", eventData);

            return CreatedAtAction("GetUser", new { id = user.ID }, user);
        }

        private void PublishToMessageQueue(string integrationEvent, string eventData)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            // Bọc dữ liệu và tên sự kiện lại
            var message = JsonConvert.SerializeObject(new { Event = integrationEvent, Data = eventData });
            var body = Encoding.UTF8.GetBytes(message);

            // Bắn vào Exchange "user"
            channel.BasicPublish(exchange: "user", routingKey: integrationEvent, basicProperties: null, body: body);
        }
    }
}