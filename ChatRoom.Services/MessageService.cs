using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext dbContext;

        public MessageService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<RoomOperationStatus> CreateAsync(int roomId, string userId, string content)
        {
            bool roomExists = await this.dbContext.ChatRooms
                .AnyAsync(room => room.Id == roomId);
            if (!roomExists)
            {
                return RoomOperationStatus.NotFound;
            }

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(membership => membership.ChatRoomId == roomId && membership.ChatUserId == userId);
            if (!isMember)
            {
                return RoomOperationStatus.Forbidden;
            }

            this.dbContext.Messages.Add(new Message
            {
                Content = content,
                ChatRoomId = roomId,
                OwnerId = userId
            });

            await this.dbContext.SaveChangesAsync();
            return RoomOperationStatus.Success;
        }
    }
}
