using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class RoomService : IRoomService
    {
        private readonly ApplicationDbContext dbContext;

        public RoomService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public Task<List<RoomSummary>> GetUserRoomsAsync(string userId)
        {
            return this.dbContext.ChatRooms
                .Where(room => room.Members.Any(member => member.ChatUserId == userId))
                .Select(room => new RoomSummary
                {
                    Id = room.Id,
                    Name = room.Name,
                    Owner = room.Owner.UserName
                })
                .ToListAsync();
        }

        public async Task<RoomDetailsResult> GetDetailsAsync(int id, string userId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .Include(chatRoom => chatRoom.Messages)
                    .ThenInclude(message => message.Owner)
                .Include(chatRoom => chatRoom.Members)
                    .ThenInclude(member => member.ChatUser)
                .FirstOrDefaultAsync(chatRoom => chatRoom.Id == id);

            if (room == null)
            {
                return new RoomDetailsResult { Status = RoomOperationStatus.NotFound };
            }

            ChatRoomUser currentMember = room.Members.FirstOrDefault(member => member.ChatUserId == userId);
            if (currentMember == null)
            {
                return new RoomDetailsResult { Status = RoomOperationStatus.Forbidden };
            }

            return new RoomDetailsResult
            {
                Status = RoomOperationStatus.Success,
                Details = new RoomDetails
                {
                    Id = room.Id,
                    CurrentUser = currentMember.ChatUser.UserName,
                    OwnerId = room.OwnerId,
                    Messages = room.Messages.Select(message => new MessageDetails
                    {
                        Content = message.Content,
                        Owner = message.Owner.UserName
                    }).ToList(),
                    Members = room.Members.Select(member => member.ChatUser.UserName).ToList()
                }
            };
        }

        public async Task<int> CreateAsync(string name, string ownerId)
        {
            Data.ChatRoom room = new Data.ChatRoom
            {
                Name = name,
                OwnerId = ownerId
            };
            room.Members.Add(new ChatRoomUser { ChatUserId = ownerId });

            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();
            return room.Id;
        }

        public async Task<RoomResult> GetOwnedRoomAsync(int id, string userId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(chatRoom => chatRoom.Id == id);

            if (room == null)
            {
                return new RoomResult { Status = RoomOperationStatus.NotFound };
            }

            if (room.OwnerId != userId)
            {
                return new RoomResult { Status = RoomOperationStatus.Forbidden };
            }

            return new RoomResult
            {
                Status = RoomOperationStatus.Success,
                Id = room.Id,
                Name = room.Name,
                OwnerId = room.OwnerId
            };
        }

        public async Task<RoomOperationStatus> DeleteAsync(int id, string userId)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(chatRoom => chatRoom.Id == id);

            RoomOperationStatus status = this.CheckOwner(room, userId);
            if (status != RoomOperationStatus.Success)
            {
                return status;
            }

            this.dbContext.ChatRooms.Remove(room);
            await this.dbContext.SaveChangesAsync();
            return RoomOperationStatus.Success;
        }

        public async Task<RoomOperationStatus> UpdateAsync(int id, string userId, string name)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .FirstOrDefaultAsync(chatRoom => chatRoom.Id == id);

            RoomOperationStatus status = this.CheckOwner(room, userId);
            if (status != RoomOperationStatus.Success)
            {
                return status;
            }

            room.Name = name;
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
