using System.Collections.Generic;
using System.Threading.Tasks;

using ChatRoom.Services.Models;

namespace ChatRoom.Services.Contracts
{
    public interface IRoomService
    {
        Task<List<RoomSummary>> GetUserRoomsAsync(string userId);

        Task<RoomDetailsResult> GetDetailsAsync(int id, string userId);

        Task<int> CreateAsync(string name, string ownerId);

        Task<RoomResult> GetOwnedRoomAsync(int id, string userId);

        Task<RoomOperationStatus> DeleteAsync(int id, string userId);

        Task<RoomOperationStatus> UpdateAsync(int id, string userId, string name);
    }
}
