using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PostService.Data;
using PostService.Entities;

namespace PostService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly PostServiceContext _context;

        public UsersController(PostServiceContext context)
        {
            _context = context;
        }

        // Đây chính là cái "cửa sổ" để mình soi vào database của PostService
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            // Trả về danh sách User mà RabbitMQ đã đồng bộ sang
            return await _context.User.ToListAsync();
        }
    }
}