using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<MembershipUsersResult> GetUsersAsync(int roomId, string userId, bool members)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(chatRoom => chatRoom.Id == roomId);

            RoomOperationStatus status = this.CheckOwner(room, userId);
            if (status != RoomOperationStatus.Success)
            {
                return new MembershipUsersResult { Status = status };
            }

            var users = this.dbContext.Users.AsQueryable();
            if (members)
            {
                users = users.Where(user => user.IsMemberOf.Any(membership =>
                    membership.ChatRoomId == roomId && user.Id != room.OwnerId));
            }
            else
            {
                users = users.Where(user => !user.IsMemberOf.Any(membership =>
                    membership.ChatRoomId == roomId));
            }

            return new MembershipUsersResult
            {
                Status = RoomOperationStatus.Success,
                RoomName = room.Name,
                Users = await users.OrderBy(user => user.UserName).ToListAsync()
            };
        }

        public async Task<RoomOperationStatus> AddUserToRoomAsync(int roomId, string ownerId, string userId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .Include(chatRoom => chatRoom.Members)
                .FirstOrDefaultAsync(chatRoom => chatRoom.Id == roomId);

            RoomOperationStatus status = this.CheckOwner(room, ownerId);
            if (status != RoomOperationStatus.Success)
            {
                return status;
            }

            if (!await this.dbContext.Users.AnyAsync(user => user.Id == userId))
            {
                return RoomOperationStatus.InvalidUser;
            }

            if (room.Members.Any(member => member.ChatUserId == userId))
            {
                return RoomOperationStatus.AlreadyMember;
            }

            room.Members.Add(new ChatRoomUser { ChatUserId = userId });
            await this.dbContext.SaveChangesAsync();
            return RoomOperationStatus.Success;
        }

        public async Task<RoomOperationStatus> RemoveUserFromRoomAsync(int roomId, string ownerId, string userId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .Include(chatRoom => chatRoom.Members)
                .FirstOrDefaultAsync(chatRoom => chatRoom.Id == roomId);

            RoomOperationStatus status = this.CheckOwner(room, ownerId);
            if (status != RoomOperationStatus.Success)
            {
                return status;
            }

            ChatRoomUser membership = room.Members.FirstOrDefault(member => member.ChatUserId == userId);
            if (membership == null || userId == room.OwnerId)
            {
                return RoomOperationStatus.NotMember;
            }

            this.dbContext.ChatRoomsUsers.Remove(membership);
            await this.dbContext.SaveChangesAsync();
            return RoomOperationStatus.Success;
        }

        private RoomOperationStatus CheckOwner(Data.ChatRoom room, string userId)
        {
            if (room == null)
            {
                return RoomOperationStatus.NotFound;
            }

            return room.OwnerId == userId ? RoomOperationStatus.Success : RoomOperationStatus.Forbidden;
        }
    }
}
