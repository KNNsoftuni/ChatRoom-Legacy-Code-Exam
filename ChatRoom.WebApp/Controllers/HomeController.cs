using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.ChatRoom;
using ChatRoom.WebApp.Models.Home;

using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRoomService roomService;

        public HomeController(IRoomService roomService)
        {
            this.roomService = roomService;
        }

        public async Task<IActionResult> Index()
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                return this.View();
            }

            var rooms = await this.roomService.GetUserRoomsAsync(this.User.Id());
            var homeModel = new HomeViewModel
            {
                ChatRooms = rooms.Select(room => new ChatRoomModel
                {
                    Id = room.Id,
                    Name = room.Name,
                    Owner = room.Owner
                }).ToList()
            };

            return this.View(homeModel);
        }

        public IActionResult Error401()
            => this.View();

        public IActionResult Error404()
            => this.View();
    }
}
