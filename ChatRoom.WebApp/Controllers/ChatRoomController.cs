using System.Threading.Tasks;

using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.ChatRoom;
using ChatRoom.WebApp.Models.Message;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class ChatRoomController : Controller
    {
        private readonly IRoomService roomService;
        private readonly IUserService userService;

        public ChatRoomController(IRoomService roomService, IUserService userService)
        {
            this.roomService = roomService;
            this.userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            RoomDetailsResult result = await this.roomService.GetDetailsAsync(id, this.User.Id());
            if (result.Status == RoomOperationStatus.NotFound)
            {
                return this.NotFound();
            }

            if (result.Status == RoomOperationStatus.Forbidden)
            {
                return this.Forbid();
            }

            var model = new ChatRoomViewModel
            {
                Id = result.Details.Id,
                CurrentUser = result.Details.CurrentUser,
                OwnerId = result.Details.OwnerId,
                Messages = result.Details.Messages.ConvertAll(message => new MessageViewModel
                {
                    Content = message.Content,
                    Owner = message.Owner
                }),
                Members = result.Details.Members
            };

            return this.View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return this.View(new ChatRoomFormModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.roomService.CreateAsync(model.Name, this.User.Id());
            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            RoomResult result = await this.roomService.GetOwnedRoomAsync(id, this.User.Id());
            IActionResult error = this.ResultFor(result.Status);
            if (error != null)
            {
                return error;
            }

            return this.View(new ChatRoomModel
            {
                Id = result.Id,
                Name = result.Name,
                Owner = result.OwnerId
            });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ChatRoomModel model)
        {
            RoomOperationStatus status = await this.roomService.DeleteAsync(model.Id, this.User.Id());
            IActionResult error = this.ResultFor(status);
            if (error != null)
            {
                return error;
            }

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            RoomResult result = await this.roomService.GetOwnedRoomAsync(id, this.User.Id());
            IActionResult error = this.ResultFor(result.Status);
            if (error != null)
            {
                return error;
            }

            return this.View(new ChatRoomFormModel { Name = result.Name });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ChatRoomFormModel model)
        {
            RoomResult room = await this.roomService.GetOwnedRoomAsync(id, this.User.Id());
            IActionResult error = this.ResultFor(room.Status);
            if (error != null)
            {
                return error;
            }

            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            RoomOperationStatus status = await this.roomService.UpdateAsync(id, this.User.Id(), model.Name);
            error = this.ResultFor(status);
            if (error != null)
            {
                return error;
            }

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> AddUser(int chatRoomId)
        {
            MembershipUsersResult result = await this.userService.GetUsersAsync(chatRoomId, this.User.Id(), members: false);
            IActionResult error = this.ResultFor(result.Status);
            if (error != null)
            {
                return error;
            }

            this.ViewData["Title"] = "Add User to Chat";
            this.ViewData["Type"] = "add";
            return this.View("AddUser", new UserFormModel
            {
                Id = chatRoomId,
                RoomName = result.RoomName,
                Users = result.Users
            });
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(string userId, UserFormModel model)
        {
            RoomOperationStatus status = await this.userService.AddUserToRoomAsync(model.Id, this.User.Id(), userId);
            IActionResult error = this.ResultFor(status);
            if (error != null)
            {
                return error;
            }

            return this.RedirectToAction(nameof(this.Details), new { id = model.Id });
        }

        [HttpGet]
        public async Task<IActionResult> RemoveUser(int chatRoomId)
        {
            MembershipUsersResult result = await this.userService.GetUsersAsync(chatRoomId, this.User.Id(), members: true);
            IActionResult error = this.ResultFor(result.Status);
            if (error != null)
            {
                return error;
            }

            this.ViewData["Title"] = "Remove User from Chat";
            this.ViewData["Type"] = "remove";
            return this.View("AddUser", new UserFormModel
            {
                Id = chatRoomId,
                RoomName = result.RoomName,
                Users = result.Users
            });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUser(string userId, UserFormModel model)
        {
            RoomOperationStatus status = await this.userService.RemoveUserFromRoomAsync(model.Id, this.User.Id(), userId);
            IActionResult error = this.ResultFor(status);
            if (error != null)
            {
                return error;
            }

            return this.RedirectToAction(nameof(this.Details), new { id = model.Id });
        }

        private IActionResult ResultFor(RoomOperationStatus status)
        {
            switch (status)
            {
                case RoomOperationStatus.Success:
                    return null;
                case RoomOperationStatus.NotFound:
                case RoomOperationStatus.InvalidUser:
                    return this.NotFound();
                case RoomOperationStatus.Forbidden:
                    return this.Forbid();
                case RoomOperationStatus.AlreadyMember:
                case RoomOperationStatus.NotMember:
                    return this.BadRequest();
                default:
                    return this.StatusCode(500);
            }
        }
    }
}
