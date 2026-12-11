using System.Threading.Tasks;

using ChatRoom.Services.Models;

namespace ChatRoom.Services.Contracts
{
    public interface IUserService
    {
        Task<MembershipUsersResult> GetUsersAsync(int roomId, string userId, bool members);

        Task<RoomOperationStatus> AddUserToRoomAsync(int roomId, string ownerId, string userId);

        Task<RoomOperationStatus> RemoveUserFromRoomAsync(int roomId, string ownerId, string userId);
    }
}
